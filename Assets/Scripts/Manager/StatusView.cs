using UnityEngine;
using UniRx;
using TMPro;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;

public class StatusView : SingletonMonoBehaviour<StatusView>
{
    [SerializeField] private CanvasGroup _statusViewGroup;
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private Image _weaponImage;
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        SuccesCounter.Instance.SuccesCount.Skip(1).Subscribe(x =>
        {
            _countText.text = $"{x:00}";
        }).AddTo(this);
        TimerSystem.Instance.TimeValue.Subscribe(x =>
        {
            int sec = Mathf.FloorToInt(x % 60);
            int min = Mathf.FloorToInt(x / 60);
            _timerText.text = $"{min:00} : {sec:00}";
        }).AddTo(this);
        _statusViewGroup.alpha = 0;
        _statusViewGroup.gameObject.SetActive(false);
    }
    public async UniTask Show(Sprite sprite, float duration = 0.5f)
    {
        _weaponImage.sprite = sprite;
        _statusViewGroup.gameObject.SetActive(true);
        await _statusViewGroup.DOFade(1, duration).ToUniTask();
    }
    public async UniTask Hide(float duration = 0.5f)
    {
        await _statusViewGroup.DOFade(0, duration).ToUniTask();
        _statusViewGroup.gameObject.SetActive(false);
    }
}
