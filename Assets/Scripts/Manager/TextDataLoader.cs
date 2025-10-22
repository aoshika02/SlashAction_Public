using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TextDataLoader : SingletonMonoBehaviour<TextDataLoader>
{
    [SerializeField] private TextAsset _textAsset;
    private static List<TextDataBase> _textData = new List<TextDataBase>();
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        _textData = JsonConverter.FromJson<TextDataBase>(_textAsset.text);
    }
    public static (string name,string description) GetText(string key)
    {
        var text = _textData.FirstOrDefault(x => x.FindKey == key);
        if (text == null)
        {
            Debug.LogError($"Keyが存在しません log : {key} is null");
            return (null,null);
        }
        return (text.Name,text.Description);
    }
}
[Serializable]
public class TextDataBase
{
    public string Type;
    public string SubType;
    public string TextEventType;
    public string Index;
    public string FindKey;
    public string Name;
    public string Description;
    public string Memo;
}
/// <summary>
/// Jsonからstringへ変換するクラス
/// </summary>
public static class JsonConverter
{
    public static List<T> FromJson<T>(string json)
    {
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
        return wrapper.TextDataBases;
    }

    [Serializable]
    private class Wrapper<T>
    {
        public List<T> TextDataBases = new List<T>();
    }
}
