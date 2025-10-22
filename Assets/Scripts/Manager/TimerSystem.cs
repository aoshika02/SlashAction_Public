using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UniRx;
using UnityEngine;

public class TimerSystem : SingletonMonoBehaviour<TimerSystem>
{
    private bool _isCounting = false;
    public IReadOnlyReactiveProperty<float> TimeValue => _time;
    private ReactiveProperty<float> _time = new ReactiveProperty<float>();
    public IObservable<Unit> OnTimerEnd => _onTimerEnd;
    private Subject<Unit> _onTimerEnd = new Subject<Unit>();

    private CancellationTokenSource _cancellationTokenSource;
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
    }
    // 開始時間セット
    public void SetStartTime(float startTime)
    {
        _time.Value = startTime;
    }
    // タイマー開始
    public void StartTimer()
    {
        if (_isCounting) return;
        _isCounting = true;
        TimerAsync().Forget();
    }
    // タイマー非同期処理
    private async UniTask TimerAsync()
    {
        try
        {
            _cancellationTokenSource = new CancellationTokenSource();
            while (_isCounting)
            {
                await UniTask.Yield(_cancellationTokenSource.Token);
                _time.Value -= Time.deltaTime;
                if (_time.Value < 0) break;
            }
        }
        finally
        {
            _onTimerEnd.OnNext(Unit.Default);
            _isCounting = false; 
        }
    }
    // 時間取得
    public float GetTime()
    {
        return _time.Value;
    }
    // タイマー停止
    public void StopTimer()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
    }
    private void OnDestroy()
    {
        StopTimer();
    }
}
