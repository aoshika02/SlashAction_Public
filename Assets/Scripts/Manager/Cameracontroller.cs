using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class Cameracontroller : SingletonMonoBehaviour<Cameracontroller>
{
    private Camera _camera;
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        _camera = GetComponent<Camera>();
    }
    public async UniTask RotateAsync(float angle, float duration = 1f) 
    {
       await transform.DORotate(new Vector3(angle, 0, 0), duration).ToUniTask();
    }
    public Camera GetCamera() { return _camera; }
}
