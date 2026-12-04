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
    /// the tracked Palm joint supplies palm center and normal. The XR Origin transform converts
    /// subsystem-local joint poses to world space.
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
            bool hasPalm = TryGetJoint(hand, XRHandJointID.Palm, out Pose palmPose);
            bool hasThumb = TryGetJoint(hand, XRHandJointID.ThumbTip, out Pose thumbPose);
            bool hasIndex = TryGetJoint(hand, XRHandJointID.IndexTip, out Pose indexPose);

            Vector3 rootPosition = hand.rootPose.position;
            PalmCenter = _origin != null ? _origin.TransformPoint(rootPosition) : rootPosition;
            PalmNormal = hasPalm
                ? (_origin != null ? _origin.TransformDirection(palmPose.rotation * Vector3.up) : palmPose.rotation * Vector3.up)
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
