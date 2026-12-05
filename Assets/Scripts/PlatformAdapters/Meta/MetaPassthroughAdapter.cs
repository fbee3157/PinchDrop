using System;
using UnityEngine;
using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Meta
{
    /// <summary>
    /// Meta OpenXR passthrough bridge. The AR Camera Manager reference is resolved reflectively so
    /// this project does not take a compile-time AR Foundation package reference.
    /// </summary>
    public class MetaPassthroughAdapter : IPassthroughAdapter
    {
        private Camera _camera;
        private bool _enabled;

        public bool Supported => true;

        public void BindCamera(Camera camera)
        {
            _camera = camera;
        }

        public void SetEnabled(bool enabled)
        {
            _enabled = enabled;
            Tick();
        }

        public void Tick()
        {
            if (_camera == null)
                return;

            Color background = _camera.backgroundColor;
            if (_enabled)
            {
                _camera.clearFlags = CameraClearFlags.SolidColor;
                background.a = 0f;
            }
            else
            {
                _camera.clearFlags = CameraClearFlags.SolidColor;
                background.a = 1f;
            }
            _camera.backgroundColor = background;

            Type managerType = Type.GetType("UnityEngine.XR.ARFoundation.ARCameraManager, Unity.XR.ARFoundation");
            if (managerType == null)
                return;

            var manager = _camera.GetComponent(managerType);
            if (manager == null)
                return;

            var enabledProperty = managerType.GetProperty("enabled");
            enabledProperty?.SetValue(manager, _enabled);
        }
    }
}
