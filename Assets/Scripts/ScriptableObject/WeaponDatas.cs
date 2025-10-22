using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDatas", menuName = "ScriptableObjects/WeaponDatas", order = 0)]
public class WeaponDatas : ScriptableObject
{
   public List<WeaponData> WeaponDataSet;
}
[Serializable]
public class WeaponData
{ 
    public WeaponType WeaponType;
    public float AngleThreshold;
    public float LengthThreshold;
    public Sprite Sprite;
}
