using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Threading;
using DG.Tweening;
using UnityEngine.UI;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    [SerializeField] private ParticleSystem _particleSystem;
    private WeaponSelectManager _weaponSelectView;
    private WeaponDataManager _weaponDataManager;
    private BeginCountManager _beginCountManager;
    private TimerSystem _timerSystem;
    private HouseSwitch _houseSwitch;
    private RankManager _rankManager;
    private SuccesCounter _succesCounter;
    private StatusView _statusView;
    private Cameracontroller _cameraController;
    private WoodPool _woodPool;
    private CutTrailController _cutTrailController;
    private AngleManager _angleManager;
    private ResultManager _resultManager;
    private WeaponType _weaponType;
    private float _maxTime = 60f;
    private CancellationTokenSource _cancellationTokenSource;

    private LineRenderer _lineRenderer;
    private WoodObj _woodObj;

    private Vector3 _cutLine;
    private Vector3 _woodLine;
    private WoodType _woodType;
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        _weaponSelectView = WeaponSelectManager.Instance;
        _weaponDataManager = WeaponDataManager.Instance;
        _beginCountManager = BeginCountManager.Instance;
        _timerSystem = TimerSystem.Instance;
        _houseSwitch = HouseSwitch.Instance;
        _rankManager = RankManager.Instance;
        _succesCounter = SuccesCounter.Instance;
        _statusView = StatusView.Instance;
        _cameraController = Cameracontroller.Instance;
        _woodPool = WoodPool.Instance;
        _cutTrailController = CutTrailController.Instance;
        _angleManager = AngleManager.Instance;
        _resultManager = ResultManager.Instance;
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.positionCount = 0;
        GameFlow().Forget();

        _cancellationTokenSource = new CancellationTokenSource();
        _timerSystem.OnTimerEnd.Subscribe(x =>
        {
            _cancellationTokenSource?.Cancel();
        }).AddTo(this);

        _cutTrailController.TrailSubject.Subscribe(x => 
        {
            _cutLine = x;
        }).AddTo(this);
    }
    public async UniTask GameFlow()
    {
        //武器選択
        _weaponSelectView.Init();
        _beginCountManager.Hide();
        _houseSwitch.Init();
        _resultManager.Hide();
        _resultManager.gameObject.SetActive(false);

        await _weaponSelectView.View();
        var obj = await _weaponSelectView.WaitForSelect();
        _weaponType = obj.WeaponType;
        await _weaponSelectView.OnSelect(obj);
        await UniTask.WaitForSeconds(1);
        await _weaponSelectView.Hide();
        _weaponSelectView.gameObject.SetActive(false);
        //カメラ回転
        await _cameraController.RotateAsync(90);
        //開始カウントダウン
        _beginCountManager.Show();
        await _beginCountManager.CountAsync(3);
        _beginCountManager.Hide();
        //タイマー表示
        _timerSystem.SetStartTime(_maxTime);
        _timerSystem.StartTimer();
        var weaponData = _weaponDataManager.GetWeaponData(_weaponType);
        await _statusView.Show(weaponData.Sprite);
        _cutTrailController.SetActive(true);
        _cutTrailController.SetLimit(weaponData.LengthThreshold);
        //時間切れまで繰り返し-----
        try
        {
            while (!_cancellationTokenSource.IsCancellationRequested)
            {
                _woodType = (WoodType)(Random.Range(0, 4));
                _woodObj = _woodPool.GetWoodObj(_woodType);
                _woodObj.Init();
                _woodObj.transform.position = new Vector3(-3.5f, 0, -29.6f);
                //木材表示
                await _woodObj.transform.DOMoveX(0, 0.5f).ToUniTask(cancellationToken:_cancellationTokenSource.Token);
                List<Vector3> targetLine = new List<Vector3>()
                {
                    _woodObj.StartPos.position,
                    _woodObj.EndPos.position,
                };
                _lineRenderer.positionCount = targetLine.Count;
                _lineRenderer.SetPositions(targetLine.ToArray());
                _cutLine = Vector3.zero;
                _woodLine = _woodObj.EndPos.position - _woodObj.StartPos.position;
                await UniTask.WaitUntil(() => _angleManager.IsWithinAngle
                (
                   new Vector2(_woodLine.x, _woodLine.z),
                   new Vector2(_cutLine.x, _cutLine.z),
                    weaponData.AngleThreshold,
                    weaponData.LengthThreshold),
                cancellationToken: _cancellationTokenSource.Token);
                //木材カット待機
                //ライン初期化
                _lineRenderer.positionCount = 0;
                //カット時のエフェクト表示
                _particleSystem.Play();
                await UniTask.WaitForSeconds(0.5f, cancellationToken: _cancellationTokenSource.Token);
                //カット後の表示
                _woodObj.CutWood();
                await UniTask.WaitForSeconds(1.5f, cancellationToken: _cancellationTokenSource.Token);
                //カウント加算
                _succesCounter.AddSuccesCount();
                await _woodObj.transform.DOMoveX(3.5f, 0.5f).ToUniTask(cancellationToken: _cancellationTokenSource.Token);
                _woodPool.ReleaseWoodObj(_woodObj, _woodType);
            }
        }
        catch
        {
            _woodPool.ReleaseWoodObj(_woodObj, _woodType);
        }
        _cutTrailController.SetActive(false);
        await _statusView.Hide();
        //家を切り替える
        var rank = _rankManager.GetRank(_succesCounter.SuccesCount.Value);
        _houseSwitch.ShowHouseObj(rank);
        //カメラを正面へ向ける
        await _cameraController.RotateAsync(0);
        await UniTask.WaitForSeconds(1f);
        //ランク表示
        //リプレイボタン表示
       _resultManager.gameObject.SetActive(true);
        await _resultManager.Show(rank);
    }
}
