using System;
using UnityEngine;

public class RankManager : SingletonMonoBehaviour<RankManager>
{
    [SerializeField] private RankData[] _rankDatas;
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
    }
    public RankType GetRank(int succesCount)
    {
        for (int i = 0; i < _rankDatas.Length; i++)
        {
            if (_rankDatas[i].Thresholds > succesCount) continue;
            return _rankDatas[i].RankType;
        }
        return _rankDatas[_rankDatas.Length - 1].RankType;
    }
}
[Serializable]
public class RankData
{
    public int Thresholds;
    public RankType RankType;
}
