using System.Linq;
using UnityEngine;

public class WeaponDataManager : SingletonMonoBehaviour<WeaponDataManager>
{
    [SerializeField] private WeaponDatas _weaponDatas;
    [SerializeField] private WeaponToFindKeys _weaponToFindKeys;

    public WeaponData GetWeaponData(WeaponType weaponType) 
    {
        var data= _weaponDatas.WeaponDataSet.FirstOrDefault(x=>x.WeaponType == weaponType);
        if (data == null)
        {

            Debug.Log($"{typeof(WeaponData)}がありません key->{weaponType}");
            return null;
        }
        return data;
    }
    public string GetWeaponFindKey(WeaponType weaponType)
    {
        var data = _weaponToFindKeys. KeyDatas.FirstOrDefault(x => x.WeaponType == weaponType);
        if (data == null)
        {

            Debug.Log($"{typeof(WeaponToFindKeyData)}がありません key->{weaponType}");
            return null;
        }
        return data.FindKey;
    }
}
