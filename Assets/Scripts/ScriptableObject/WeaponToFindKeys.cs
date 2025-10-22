using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponToFindKeys", menuName = "ScriptableObjects/WeaponToFindKeys", order = 1)]
public class WeaponToFindKeys : ScriptableObject
{
    public List<WeaponToFindKeyData> KeyDatas = new List<WeaponToFindKeyData>();
}
[Serializable]
public class WeaponToFindKeyData
{
    public WeaponType WeaponType;
    public string FindKey;
}
