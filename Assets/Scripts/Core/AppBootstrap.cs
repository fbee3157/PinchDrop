using System;
using UnityEngine;
using PinchDrop.XR;

namespace PinchDrop.Core
{
    /// <summary>Root MonoBehaviour. Owns scene library, runtime state and XR adapter wiring.</summary>
    public class AppBootstrap : MonoBehaviour
    {
        [Header("Runtime")]
        [SerializeField] private RuntimeState state = RuntimeState.Idle;

        public SceneLibrary Library { get; private set; }
        public RuntimeState State => state;

        public IHandTrackingAdapter HandAdapter { get; private set; }
        public IImageTrackingAdapter ImageAdapter { get; private set; }
        public IPassthroughAdapter PassthroughAdapter { get; private set; }

        public event Action<RuntimeState> StateChanged;

        private void Awake()
        {
            Library = new SceneLibrary();
            Library.Load();
            PlatformProbe.Probe(out var hand, out var image, out var passthrough);
            HandAdapter = hand;
            ImageAdapter = image;
            PassthroughAdapter = passthrough;
        }

        private void Update()
        {
            HandAdapter?.Tick();
            ImageAdapter?.Tick();
        }

        public void SetState(RuntimeState next)
        {
            if (state == next) return;
            state = next;
            StateChanged?.Invoke(state);
        }

        public void ResetExperience()
        {
            ImageAdapter?.Clear();
            SetState(RuntimeState.Idle);
        }
    }
}
