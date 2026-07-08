using Hanafuda.Card;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CardInfoSO))]
public class CardInfoSOEditor : Editor
{
    private int _toolbarSelected;
    private int _gridSelectIndex;
    private static readonly string[] ToolbarItems = new string[] { "Month", "All" };
    private static readonly string[] GridItems = new string[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
    private List<int> _displayPropertyIndexes = new(5);

    private SerializedProperty _cardListProp;

    private void OnEnable()
    {
        _cardListProp = serializedObject.FindProperty("_cardInfo");
    }

    public override void OnInspectorGUI()
    {
        _toolbarSelected = GUILayout.Toolbar(_toolbarSelected, ToolbarItems);
        _gridSelectIndex = GUILayout.SelectionGrid(_gridSelectIndex, GridItems, 6);

        serializedObject.Update();

        switch (_toolbarSelected)
        {
            case 0:
                _displayPropertyIndexes.Clear();

                var arraySize = _cardListProp.arraySize;
                for (int i = 0; i < arraySize; i++)
                {
                    var prop = _cardListProp.GetArrayElementAtIndex(i);
                    var month = prop.FindPropertyRelative("_month");
                    var value = month.enumValueIndex;
                    if (value != _gridSelectIndex) continue;
                    EditorGUILayout.PropertyField(prop);
                    _displayPropertyIndexes.Add(i);
                }
                break;

            case 1:
                EditorGUILayout.PropertyField(_cardListProp);
                break;
        }

        if (GUILayout.Button("カードを追加する"))
        {
            var index = _cardListProp.arraySize;
            _cardListProp.InsertArrayElementAtIndex(index
                );
            var prop = _cardListProp.GetArrayElementAtIndex(index);
            var month = prop.FindPropertyRelative("_month");
            month.enumValueIndex = _gridSelectIndex;
            var id = prop.FindPropertyRelative("_id");
            var beforeProp = _cardListProp.GetArrayElementAtIndex(Math.Max(0, index -1));
            var beforeID = beforeProp.FindPropertyRelative("_id");
            id.intValue = beforeID.intValue + 1;
            if (id.intValue < (month.enumValueIndex + 1) * 100)
            {
                id.intValue = (month.enumValueIndex + 1) * 100 + 1;
            }
            _displayPropertyIndexes.Add(index);
        }

        if (GUILayout.Button("末尾のカードを削除する"))
        {
            var index = _displayPropertyIndexes.Max();
            _cardListProp.DeleteArrayElementAtIndex(index);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
