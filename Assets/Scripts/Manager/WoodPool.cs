using System;
using System.Collections.Generic;
using UnityEngine;

public class WoodPool : SingletonMonoBehaviour<WoodPool>
{
    [SerializeField] private WoodPollData[] _woodPollDatas;
    private Dictionary<WoodType, GenericObjectPool<WoodObj>> _woodPoolDic = new Dictionary<WoodType, GenericObjectPool<WoodObj>>();
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        foreach (var woodPollData in _woodPollDatas)
        {
            if (_woodPoolDic.TryAdd(
                woodPollData.WoodType,
                new GenericObjectPool<WoodObj>(woodPollData.WoodPrefab, transform)
                ) == false)
            {
                Debug.Log($"{woodPollData.WoodType}が重複しています");
            }
        }
    }
    public WoodObj GetWoodObj(WoodType type)
    {
        if (_woodPoolDic.TryGetValue(type, out var pool) == false)
        {
            Debug.Log($"{type}に該当する{typeof(Dictionary<WoodType, GenericObjectPool<WoodObj>>)}がありません");
            return null;
        }
        return pool.Get();
    }
    public void ReleaseWoodObj(WoodObj woodObj, WoodType type)
    {
        if (_woodPoolDic.TryGetValue(type, out var pool) == false)
        {
            Debug.Log($"{type}に該当する{typeof(Dictionary<WoodType, GenericObjectPool<WoodObj>>)}がありません");
            return;
        }
        pool.Release(woodObj);
    }
}
[Serializable]
public class WoodPollData
{
    public WoodType WoodType;
    public GameObject WoodPrefab;
}