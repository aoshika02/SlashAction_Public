using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ResultManager : SingletonMonoBehaviour<ResultManager>
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshProUGUI _rankText;

    public async UniTask Show(RankType rankType, float duration = 0.5f)
    {
        _rankText.text = rankType.ToString();
        await _canvasGroup.DOFade(1, duration);
    }
    public void Hide() 
    {
        _canvasGroup.alpha = 0;
    }
}
