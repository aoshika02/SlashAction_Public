using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WeaponSelectManager : SingletonMonoBehaviour<WeaponSelectManager>
{
    [SerializeField] private WeaponViewObj[] _weaponViewObjs;
    [SerializeField] private CanvasGroup _canvasGroup;
    private WeaponViewObj _selectObj;
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
    }
    public void Init()
    {
        foreach (var weaponViewObj in _weaponViewObjs)
        {
            weaponViewObj.Init();
        }
    }
    public async UniTask View()
    {
        List<UniTask> tasks = _weaponViewObjs.Select(x => x.Show()).ToList();
        await UniTask.WhenAll(tasks);
    }
    public async UniTask Hide()
    {
        List<UniTask> tasks = _weaponViewObjs.Select(x => x.Hide()).ToList();
        await UniTask.WhenAll(tasks);
    }
    public async UniTask OnSelect(WeaponViewObj viewObj)
    {
        viewObj.Select();
        List<UniTask> tasks = _weaponViewObjs.Where(wvo => wvo != null && wvo != viewObj).Select(x => x.Hide()).ToList();
        await UniTask.WhenAll(tasks);
    }
    public async UniTask<WeaponViewObj> WaitForSelect()
    {
        _selectObj = null;
        await UniTask.WaitUntil(() => _selectObj != null);
        return _selectObj;
    }
    public void SetWeaponViewObj(WeaponViewObj viewObj) => _selectObj = viewObj;
}

