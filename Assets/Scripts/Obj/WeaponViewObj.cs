using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Collections.Generic;

public class WeaponViewObj : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private Image _image;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private CanvasGroup _selectCanvasGroup;
    [SerializeField] private WeaponType _weaponType;
    private WeaponDataManager _weaponDataManager;
    public WeaponType WeaponType=>_weaponType;
    private void Start()
    {
        _canvasGroup.alpha = 0;
        InputManager.Instance.OnTapped.Skip(1).Subscribe(x =>
        {
            Debug.Log(x);
            if (x != gameObject) return;
            WeaponSelectManager.Instance.SetWeaponViewObj(this);
        }).AddTo(this);
    }
    public void Init()
    {
        _weaponDataManager = WeaponDataManager.Instance;
        var key = _weaponDataManager.GetWeaponFindKey(_weaponType);
        var texts = TextDataLoader.GetText(key);
        _nameText.text = texts.name;
        _descriptionText.text = texts.description;
        _image.sprite = _weaponDataManager.GetWeaponData(_weaponType).Sprite;
        _selectCanvasGroup.alpha = 0;
    }
    public async UniTask Show(float duration = 0.5f)
    {
        await _canvasGroup.DOFade(1, duration).ToUniTask();
    }
    public async UniTask Hide(float duration = 0.5f)
    {
        List<UniTask> tasks = new List<UniTask>();
        tasks.Add(_canvasGroup.DOFade(0, duration).ToUniTask());
        tasks.Add(_selectCanvasGroup.DOFade(0, duration).ToUniTask());
        await UniTask.WhenAll(tasks);
    }
    public void Select() 
    {
        _selectCanvasGroup.alpha = 1;
    }
}
