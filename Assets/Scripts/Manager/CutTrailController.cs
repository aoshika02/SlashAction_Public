using UnityEngine;
using UniRx;
using DG.Tweening;
using System;

public class CutTrailController : SingletonMonoBehaviour<CutTrailController>
{
    private Cameracontroller _cameracontroller;
    private TrailRenderer _trailrenderer;
    private float _distance = 2f;
    private float _speed = 0.5f;
    private bool _isActive = false;
    private float _limit;

    public IObservable<Vector3> TrailSubject => _trailSubject;
    private Subject<Vector3> _trailSubject = new Subject<Vector3>();

    void Start()
    {
        _cameracontroller = Cameracontroller.Instance;
        _trailrenderer = GetComponent<TrailRenderer>();
        _isActive = false;
        InputManager.Instance.ClickPos.Subscribe(x =>
        {
            if (_isActive == false) return;
            OnTapped(x);
        }).AddTo(this);
        InputManager.Instance.ReleasePos.Subscribe(x =>
        {
            if (_isActive == false) return;
            OnRelease(x);
        }).AddTo(this);
    }
    private void OnRelease(Vector2 pos)
    {
        var target = PosConverter(pos);
        var origin = transform.position;
        var dis = Vector3.Distance(origin, target);
        if (dis < _limit) return;
        _trailrenderer.emitting = true;
        transform.DOMove(target, dis * _speed).OnComplete(() =>
        {
            _trailSubject.OnNext(target - origin);
        });
    }
    private void OnTapped(Vector2 pos)
    {
        _trailrenderer.emitting = false;
        transform.position = PosConverter(pos);
    }
    private Vector3 PosConverter(Vector2 pos)
    {
        Vector3 screenPos = new Vector3(pos.x, pos.y, _distance);
        var worldPos = _cameracontroller.GetCamera().ScreenToWorldPoint(screenPos);
        return new Vector3(worldPos.x, 1, worldPos.z);
    }
    public void SetActive(bool isActive) { _isActive = isActive; }
    public void SetLimit(float limit) { _limit = limit; }
}
