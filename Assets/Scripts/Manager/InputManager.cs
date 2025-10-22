using System.Collections.Generic;
using UniRx;
using UnityEngine.EventSystems;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System;

public class InputManager : SingletonMonoBehaviour<InputManager>
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private List<Canvas> _hitCanvases;
    public IObservable<GameObject> OnTapped => _onTapped;
    private readonly Subject<GameObject> _onTapped = new Subject<GameObject>();
    public IObservable<Vector2> ClickPos => _clickPos;
    private readonly Subject<Vector2> _clickPos = new Subject<Vector2>();
    public IObservable<Vector2> ReleasePos => _releasePos;
    private readonly Subject<Vector2> _releasePos = new Subject<Vector2>();
    private PlayerAction _playerAction;
    private List<GraphicRaycaster> _raycasters = new List<GraphicRaycaster>();
    private PointerEventData _pointerEventData;
    private EventSystem _eventSystem;

    protected override void Awake()
    {
        if (CheckInstance() == false) return;

        _playerAction = new PlayerAction();
        _playerAction.Player.Enable();

        if (_playerAction == null) return;

        _playerAction.Player.Tap.started += OnTapStarted;
        _playerAction.Player.Tap.canceled += OnTapCanceled;

        foreach (var canvas in _hitCanvases)
        {
            _raycasters.Add(canvas.GetComponent<GraphicRaycaster>());
        }
        _eventSystem = EventSystem.current;
    }
    private void OnTapStarted(InputAction.CallbackContext context)
    {
        TapEvent(_onTapped, context);
    }
    private void OnTapCanceled(InputAction.CallbackContext context)
    {
        var tmpScreenPos = GetScreenPos();
        if (tmpScreenPos == null) return;

        _releasePos.OnNext(tmpScreenPos.Value);
    }
    private Vector3? GetScreenPos()
    {
        var tmpScreenPos = GetDeviceValue();

        if (tmpScreenPos == null) return null;
        Vector3 screenPos = tmpScreenPos.Value;
        screenPos.z = _mainCamera.nearClipPlane;
        return screenPos;
    }
    private void TapEvent(Subject<GameObject> subject, InputAction.CallbackContext context)
    {
        //if (_mainCamera == null)
        //    return;
        var tmpScreenPos = GetScreenPos();
        if (tmpScreenPos == null) return;

        _clickPos.OnNext(tmpScreenPos.Value);

        List<GameObject> uiHits = RaycastUI(tmpScreenPos.Value);
        if (uiHits != null && uiHits.Count > 0)
        {
            subject.OnNext(uiHits[0]);
        }
    }
    private Vector3? GetDeviceValue()
    {
        //マウスが接続ならマウス座標を返す
        if (Mouse.current != null)
        {
            return Mouse.current.position.ReadValue();
        }
        //指の座標を返す
        if (Touchscreen.current != null)
        {
            if (Touchscreen.current.touches.Count == 1)
            {
                return Touchscreen.current.primaryTouch.position.ReadValue();
            }
        }
        //例外
        return null;
    }
    private List<GameObject> RaycastUI(Vector2 screenPosition)
    {
        if (_eventSystem == null) return new List<GameObject>();

        _pointerEventData = new PointerEventData(_eventSystem)
        {
            position = screenPosition
        };

        List<GameObject> results = new List<GameObject>();
        foreach (var cast in _raycasters)
        {
            var tmpResults = new List<RaycastResult>();
            cast.Raycast(_pointerEventData, tmpResults);
            results.AddRange(tmpResults.Select(r => r.gameObject));
        }
        return results;
    }
    private void OnDestroy()
    {
        if (_playerAction == null) return;

        _playerAction.Player.Tap.started -= OnTapStarted;
        _playerAction.Player.Tap.canceled -= OnTapCanceled;

        _playerAction.Disable();

    }
}
