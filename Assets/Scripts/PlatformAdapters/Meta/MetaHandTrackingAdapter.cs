using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SubsystemsImplementation;
using UnityEngine.XR.Hands;
using PinchDrop.Choreography;
using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Meta
{
    /// <summary>
    /// Quest hand adapter backed by Unity XR Hands. Thumb-index distance supplies <see cref="PinchGap"/>;
    /// the palm pose is built from wrist, knuckle and fingertip joints following upstream StageRenderer.
    /// The XR Origin transform converts subsystem-local joint poses to world space.
    /// </summary>
    public class MetaHandTrackingAdapter : IHandTrackingAdapter
    {
        private readonly List<XRHandSubsystem> _subsystems = new List<XRHandSubsystem>();
        private XRHandSubsystem _subsystem;
        private Transform _origin;
        private bool _wasPinched;

        public bool IsTracked { get; private set; }
        public Vector3 PalmCenter { get; private set; }
        public Vector3 PalmNormal { get; private set; } = Vector3.up;
        public float? PinchGap { get; private set; }

        public event Action OnPinch;
        public event Action OnRelease;

        public void BindOrigin(Transform origin) => _origin = origin;

        public void Tick()
        {
            RefreshSubsystem();
            IsTracked = false;
            PinchGap = null;

            if (_subsystem == null || !_subsystem.running)
                return;

            XRHand hand = ChooseHand(_subsystem.rightHand, _subsystem.leftHand);
            if (!hand.isTracked)
                return;

            IsTracked = true;
            bool hasThumb = TryGetJoint(hand, XRHandJointID.ThumbTip, out Pose thumbPose);
            bool hasIndex = TryGetJoint(hand, XRHandJointID.IndexTip, out Pose indexPose);
            bool hasPalm = TryBuildPalm(hand, out Vector3 palmCenterLocal, out Vector3 palmNormalLocal);

            Vector3 rootPosition = hand.rootPose.position;
            PalmCenter = _origin != null ? _origin.TransformPoint(hasPalm ? palmCenterLocal : rootPosition) : rootPosition;
            PalmNormal = hasPalm
                ? (_origin != null ? _origin.TransformDirection(palmNormalLocal) : palmNormalLocal)
                : Vector3.up;

            if (!hasThumb || !hasIndex)
                return;

            float gap = Vector3.Distance(thumbPose.position, indexPose.position);
            PinchGap = gap;

            if (gap <= ChoreographyConfig.PinchIn && !_wasPinched)
            {
                _wasPinched = true;
                OnPinch?.Invoke();
            }
            else if (gap >= ChoreographyConfig.PinchOut && _wasPinched)
            {
                _wasPinched = false;
                OnRelease?.Invoke();
            }
        }

        private bool TryBuildPalm(XRHand hand, out Vector3 centerLocal, out Vector3 normalLocal)
        {
            centerLocal = Vector3.zero;
            normalLocal = Vector3.up;

            if (!TryGetJoint(hand, XRHandJointID.Wrist, out Pose wristPose)) return false;
            if (!TryGetJoint(hand, XRHandJointID.MiddleProximal, out Pose middlePose)) return false;
            if (!TryGetJoint(hand, XRHandJointID.IndexProximal, out Pose indexPose)) return false;
            if (!TryGetJoint(hand, XRHandJointID.LittleProximal, out Pose littlePose)) return false;

            Vector3 along = middlePose.position - wristPose.position;
            Vector3 radialToUlnar = indexPose.position - littlePose.position;
            Vector3 normal = Vector3.Cross(radialToUlnar, along);
            if (normal.sqrMagnitude < 1e-8f) return false;

            normal.Normalize();
            centerLocal = wristPose.position + along * 0.57f + normal * 0.021f;
            normalLocal = normal;
            return true;
        }

        private void RefreshSubsystem()
        {
            if (_subsystem != null && _subsystem.running)
                return;

            _subsystems.Clear();
            SubsystemManager.GetSubsystems(_subsystems);
            foreach (var candidate in _subsystems)
            {
                if (candidate.running)
                {
                    _subsystem = candidate;
                    return;
                }
            }

            _subsystem = null;
        }

        private static XRHand ChooseHand(XRHand right, XRHand left)
        {
            if (right.isTracked) return right;
            return left;
        }

        private static bool TryGetJoint(XRHand hand, XRHandJointID jointId, out Pose pose)
        {
            XRHandJoint joint = hand.GetJoint(jointId);
            return joint.TryGetPose(out pose);
        }
    }
}
