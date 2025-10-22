using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class BeginCountManager : SingletonMonoBehaviour<BeginCountManager>
{
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private CanvasGroup _rootCanvasGroup;
    [SerializeField] private CanvasGroup _bgCanvasGroup;
    private float _waitTime = 1;
    public void Show() 
    {
        _rootCanvasGroup.alpha = 1;
    }
    public async UniTask CountAsync(int start)
    {
        int count = start;
        while (count > 0) 
        {
            _countText.text = count.ToString();
            await UniTask.WaitForSeconds(_waitTime);

            count--;
        }
        _rectTransform.localScale = Vector3.one;
        _bgCanvasGroup.alpha = 0;
        _countText.text = "START!";
        await UniTask.WaitForSeconds(_waitTime);
    }
    public void Hide() 
    {
        _rootCanvasGroup.alpha = 0;
    }
}
