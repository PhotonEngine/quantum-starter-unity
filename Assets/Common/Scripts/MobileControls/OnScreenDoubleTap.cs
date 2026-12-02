using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace Starter
{
    /// <summary>
    /// On-screen control which turns a double tap into a short button press. It is used for jumping
    /// by double tapping the look area on mobile platforms and is placed next to <see cref="OnScreenLook"/>
    /// - both receive pointer events, so it is still possible to look around while double tapping.
    /// </summary>
    public sealed class OnScreenDoubleTap : OnScreenControl, IPointerDownHandler
    {
        [InputControl(layout = "Button")]
        [SerializeField]
        private string _controlPath;
        [SerializeField]
        private float _maxTapInterval = 0.3f;
        [SerializeField]
        private float _maxTapDistance = 50f;
        // The press has to survive at least one input poll, a press released within a single frame would be lost
        [SerializeField]
        private float _pressDuration = 0.1f;

        private float _lastTapTime;
        private Vector2 _lastTapPosition;
        private float _releaseTime;

        protected override string controlPathInternal
        {
            get => _controlPath;
            set => _controlPath = value;
        }

        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (Time.unscaledTime - _lastTapTime <= _maxTapInterval &&
                Vector2.Distance(eventData.position, _lastTapPosition) <= _maxTapDistance)
            {
                SendValueToControl(1f);
                _releaseTime = Time.unscaledTime + _pressDuration;

                // Start a new sequence so a third tap does not trigger another press
                _lastTapTime = default;
                return;
            }

            _lastTapTime = Time.unscaledTime;
            _lastTapPosition = eventData.position;
        }

        private void Update()
        {
            if (_releaseTime != default && Time.unscaledTime >= _releaseTime)
            {
                Release();
            }
        }

        protected override void OnDisable()
        {
            // Nothing releases the control when the on-screen controls are hidden mid-press
            Release();

            _lastTapTime = default;

            base.OnDisable();
        }

        private void Release()
        {
            if (_releaseTime == default)
                return;

            SendValueToControl(0f);
            _releaseTime = default;
        }
    }
}
