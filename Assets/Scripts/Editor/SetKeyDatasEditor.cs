#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SetKeyDatasEditor : EditorWindow
{
    private TextAsset _jsonTextAsset;
    private WeaponToFindKeys _weaponToFindKeys;
    private List<TextDataBase> _textDataBases = new List<TextDataBase>();

    [MenuItem("Tools/SetKeyDatasEditor", false, 1)]
    private static void ShowEditerWindow()
    {
        SetKeyDatasEditor window = GetWindow<SetKeyDatasEditor>();
        window.titleContent = new GUIContent("AutoMakeTextEventData");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        GUILayout.Label("▼ JSON ファイルをセット ▼", EditorStyles.boldLabel);
        _jsonTextAsset = (TextAsset)EditorGUILayout.ObjectField("Json", _jsonTextAsset, typeof(TextAsset), true);

        EditorGUILayout.Space(10);
        GUILayout.Label("▼ WeaponToFindKeys をセット ▼", EditorStyles.boldLabel);
        _weaponToFindKeys = (WeaponToFindKeys)EditorGUILayout.ObjectField("Target", _weaponToFindKeys, typeof(WeaponToFindKeys), true);

        string path = AssetDatabase.GetAssetPath(_jsonTextAsset);
        if (_jsonTextAsset != null && !path.EndsWith(".json"))
        {
            Debug.LogWarning("このフィールドには .json ファイルのみを割り当てられます");
            _jsonTextAsset = null;
        }

        bool isNull = (_jsonTextAsset == null || _weaponToFindKeys == null);
        if (!isNull && GUILayout.Button("データを初期化してセット"))
        {
            if (EditorUtility.DisplayDialog(
                "確認",
                "WeaponToFindKeys のデータを初期化して上書きします。よろしいですか？",
                "はい", "キャンセル"))
            {
                SetData();
            }
        }
    }

    private void SetData()
    {
        try
        {
            _textDataBases = JsonConverter.FromJson<TextDataBase>(_jsonTextAsset.text);

            if (_textDataBases == null)
            {
                Debug.LogWarning($"{nameof(_textDataBases)} が null です。JSON 構造を確認してください。");
                return;
            }

            List<WeaponToFindKeyData> keyDatas = new List<WeaponToFindKeyData>();

            foreach (var textData in _textDataBases)
            {
                if (!Enum.TryParse(textData.TextEventType, out WeaponType outType))
                {
                    Debug.LogWarning($"{typeof(WeaponType)} の変換に失敗しました。key -> {textData.TextEventType}");
                    continue;
                }

                keyDatas.Add(new WeaponToFindKeyData
                {
                    WeaponType = outType,
                    FindKey = textData.FindKey,
                });
            }

            if (keyDatas.Count == 0)
            {
                Debug.LogWarning("変換されたデータがありません。");
                return;
            }

            // 🔸 初期化して追加
            _weaponToFindKeys.KeyDatas.Clear();
            _weaponToFindKeys.KeyDatas.AddRange(keyDatas);

            EditorUtility.SetDirty(_weaponToFindKeys);
            AssetDatabase.SaveAssets();

            Debug.Log($"データの追加に成功しました。({keyDatas.Count} 件)");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"データの追加に失敗しました: {ex.Message}");
        }
    }
}
#endif
