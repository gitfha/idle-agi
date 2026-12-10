using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Raises <see cref="Pressed"/> when a pointer is held still on the target, and
    /// <see cref="Released"/> when it lifts (GDD: long-press explainers). Moving the finger,
    /// e.g. to scroll the list, cancels the press.
    /// <para>
    /// Only the press itself is detected on the target. Movement and release are watched on the
    /// panel root during the trickle-down phase, so they are seen even when another element
    /// (such as the ScrollView, for touch scrolling) captures the pointer.
    /// </para>
    /// </summary>
    public sealed class LongPressGesture
    {
        private const long HoldMilliseconds = 400;
        private const float MoveTolerance = 8f;
        private const int NoPointer = -1;

        private readonly VisualElement _target;
        private VisualElement _panelRoot;
        private IVisualElementScheduledItem _pending;
        private Vector2 _start;
        private int _pointerId = NoPointer;
        private bool _isHeld;

        public LongPressGesture(VisualElement target)
        {
            _target = target;
            _target.RegisterCallback<PointerDownEvent>(OnDown);
        }

        public event Action<VisualElement> Pressed;

        public event Action Released;

        private void OnDown(PointerDownEvent evt)
        {
            if (_pointerId != NoPointer || _target.panel == null)
            {
                return;
            }

            _pointerId = evt.pointerId;
            _start = evt.position;
            _pending = _target.schedule.Execute(Fire).StartingIn(HoldMilliseconds);

            _panelRoot = _target.panel.visualTree;
            _panelRoot.RegisterCallback<PointerMoveEvent>(OnMove, TrickleDown.TrickleDown);
            _panelRoot.RegisterCallback<PointerUpEvent>(OnUp, TrickleDown.TrickleDown);
            _panelRoot.RegisterCallback<PointerCancelEvent>(OnCancel, TrickleDown.TrickleDown);
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (evt.pointerId == _pointerId && _pending != null
                && ((Vector2)evt.position - _start).sqrMagnitude > MoveTolerance * MoveTolerance)
            {
                End();
            }
        }

        private void OnUp(PointerUpEvent evt)
        {
            if (evt.pointerId == _pointerId)
            {
                End();
            }
        }

        private void OnCancel(PointerCancelEvent evt)
        {
            if (evt.pointerId == _pointerId)
            {
                End();
            }
        }

        private void Fire()
        {
            _pending = null;
            _isHeld = true;
            Pressed?.Invoke(_target);
        }

        private void End()
        {
            _pending?.Pause();
            _pending = null;
            _pointerId = NoPointer;

            if (_panelRoot != null)
            {
                _panelRoot.UnregisterCallback<PointerMoveEvent>(OnMove, TrickleDown.TrickleDown);
                _panelRoot.UnregisterCallback<PointerUpEvent>(OnUp, TrickleDown.TrickleDown);
                _panelRoot.UnregisterCallback<PointerCancelEvent>(OnCancel, TrickleDown.TrickleDown);
                _panelRoot = null;
            }

            if (_isHeld)
            {
                _isHeld = false;
                Released?.Invoke();
            }
        }
    }
}
