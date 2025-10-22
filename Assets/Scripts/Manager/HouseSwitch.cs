using System;
using System.Collections.Generic;
using UnityEngine;

public class HouseSwitch : SingletonMonoBehaviour<HouseSwitch>
{
    [SerializeField] private HouseInfo[] houseInfos;
    private Dictionary<RankType, GameObject> _rankToHouse = new Dictionary<RankType, GameObject>();
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        foreach (var houseInfo in houseInfos)
        {
            if (_rankToHouse.TryAdd(houseInfo.RankType, houseInfo.HouseObj) == false)
            {
                Debug.Log($"{houseInfo.RankType}が重複しています");
            }
        }
    }
    public void Init()
    {
        foreach (var houseInfo in houseInfos)
        {
            houseInfo.HouseObj.SetActive(false);
        }
    }
    public void ShowHouseObj(RankType rankType)
    {
        if (_rankToHouse.TryGetValue(rankType, out GameObject obj) == false)
        {
            Debug.Log($"{rankType}がありません");
            return;
        }
        obj.SetActive(true);
    }
}
[Serializable]
public class HouseInfo
{
    public RankType RankType;
    public GameObject HouseObj;
}
