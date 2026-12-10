using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Raises <see cref="Pressed"/> when a pointer is held still on the target, and
    /// <see cref="Released"/> when it lifts (GDD: long-press explainers). Moving the finger,
    /// e.g. to scroll the list, cancels the press.
    /// </summary>
    public sealed class LongPressGesture
    {
        private const long HoldMilliseconds = 400;
        private const float MoveTolerance = 8f;

        private readonly VisualElement _target;
        private IVisualElementScheduledItem _pending;
        private Vector2 _start;
        private bool _isHeld;

        public LongPressGesture(VisualElement target)
        {
            _target = target;
            _target.RegisterCallback<PointerDownEvent>(OnDown);
            _target.RegisterCallback<PointerMoveEvent>(OnMove);
            _target.RegisterCallback<PointerUpEvent>(OnEnd);
            _target.RegisterCallback<PointerLeaveEvent>(OnEnd);
            _target.RegisterCallback<PointerCancelEvent>(OnEnd);
        }

        public event Action<VisualElement> Pressed;

        public event Action Released;

        private void OnDown(PointerDownEvent evt)
        {
            Cancel();
            _start = evt.position;
            _pending = _target.schedule.Execute(Fire).StartingIn(HoldMilliseconds);
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (_pending != null && ((Vector2)evt.position - _start).sqrMagnitude > MoveTolerance * MoveTolerance)
            {
                Cancel();
            }
        }

        private void OnEnd(EventBase evt)
        {
            Cancel();
        }

        private void Fire()
        {
            _pending = null;
            _isHeld = true;
            Pressed?.Invoke(_target);
        }

        private void Cancel()
        {
            _pending?.Pause();
            _pending = null;

            if (_isHeld)
            {
                _isHeld = false;
                Released?.Invoke();
            }
        }
    }
}
