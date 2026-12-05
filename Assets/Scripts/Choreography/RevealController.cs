using System.Collections.Generic;
using UnityEngine;
using PinchDrop.Core;
using PinchDrop.PlatformAdapters.Manual;
using PinchDrop.Rendering;
using PinchDrop.XR;

namespace PinchDrop.Choreography
{
    /// <summary>
    /// MonoBehaviour bridge between XR adapters and the pure <see cref="ChoreographyController"/>.
    /// Replaces upstream StageRenderer.swift gesture/reveal orchestration.
    /// </summary>
    [RequireComponent(typeof(AppBootstrap))]
    public class RevealController : MonoBehaviour
    {
        [SerializeField] private AppBootstrap bootstrap;
        [SerializeField] private SplatRendererBridge splatRenderer;

        private ChoreographyController _choreography;
        private PhotoColorSampler _sampler;
        private readonly List<Glow> _glows = new List<Glow>();
        private List<Vector3> _seedPoints = new List<Vector3>();

        public IReadOnlyList<Glow> Glows => _glows;
        public Reveal? ActiveReveal => _choreography?.Reveal;

        private void Awake()
        {
            bootstrap = bootstrap ?? GetComponent<AppBootstrap>();
        }

        public void Prepare(Texture2D photo, IReadOnlyList<Vector3> seedPoints)
        {
            _sampler = new PhotoColorSampler(photo);
            _choreography = new ChoreographyController(_sampler);
            _seedPoints = new List<Vector3>(seedPoints);
        }

        private void Update()
        {
            if (_choreography == null) return;

            var hand = ToPinchSample(bootstrap.HandAdapter);
            bool manualImage = bootstrap.ImageAdapter is ManualForwardImageTrackingAdapter;
            PhonePose? phone = bootstrap.ImageAdapter.IsTracked
                ? PhonePose.FromPose(bootstrap.ImageAdapter.TrackedPose, Camera.main != null ? Camera.main.transform.position : Vector3.zero,
                    bootstrap.ImageAdapter.TrackedWidth, bootstrap.ImageAdapter.AnchorId, manualImage)
                : null;

            _glows.Clear();
            var result = _choreography.Step(hand, phone,
                Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity,
                Camera.main != null ? Camera.main.transform.position : Vector3.zero,
                _seedPoints, Time.timeAsDouble);
            _glows.AddRange(result);

            if (_choreography.Reveal.HasValue)
            {
                var reveal = _choreography.Reveal.Value;
                bootstrap.SetState(RuntimeState.Revealed);
                if (splatRenderer != null)
                {
                    splatRenderer.Place(reveal.Model(Time.timeAsDouble));
                    splatRenderer.SetRevealProgress(reveal.Progress(Time.timeAsDouble));
                }
            }
            else if (_choreography.IsTransferring)
                bootstrap.SetState(RuntimeState.Transferring);
            else if (_choreography.HasReceived)
                bootstrap.SetState(RuntimeState.Received);
        }

        private static PinchSample? ToPinchSample(IHandTrackingAdapter hand)
        {
            if (hand == null || !hand.IsTracked) return null;
            return new PinchSample
            {
                Center = hand.PalmCenter,
                Tip = hand.PalmCenter,
                Gap = hand.PinchGap,
                Palm = new PalmPose { Center = hand.PalmCenter, Normal = hand.PalmNormal }
            };
        }

        public void ResetExperience()
        {
            _choreography?.Reset();
            _glows.Clear();
        }
    }
}
