using Hanafuda.Entity;
using System.Drawing.Printing;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(CardInfomation))]
public class CardInfoDarwer : PropertyDrawer
{
    private static readonly float Margin = EditorGUIUtility.standardVerticalSpacing;
    private static readonly float CardHeight = EditorGUIUtility.singleLineHeight * 4;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        using (new EditorGUI.PropertyScope(position, label, property))
        {
            // 通常のプロパティを描画
            position.height = EditorGUIUtility.singleLineHeight;

            var img = property.FindPropertyRelative("_image");
            var month = property.FindPropertyRelative("_month");
            var type = property.FindPropertyRelative("_type");
            var id = property.FindPropertyRelative("_id");

            position.y += EditorGUIUtility.singleLineHeight;
            var imgRect = position;            

            position.width *= 0.8f;
            label.text = "画像";
            EditorGUI.PropertyField(position, img, label);

            position.y += EditorGUIUtility.singleLineHeight;
            label.text = "月";
            EditorGUI.PropertyField(position, month, label);

            position.y += EditorGUIUtility.singleLineHeight;
            label.text = "種類";
            EditorGUI.PropertyField(position, type, label);

            position.y += EditorGUIUtility.singleLineHeight;
            label.text = "ID";
            EditorGUI.PropertyField(position, id, label);

            position.y += EditorGUIUtility.singleLineHeight * 2;
            var boxRect = new Rect { x = position.x, y = position.y, width = position.width / 0.8f, height = 2 };
            EditorGUI.DrawRect(boxRect, new Color(.2f, .2f, .2f, 1f));

            // プレビュー用テクスチャの取得
            var texture = AssetPreview.GetAssetPreview(img.objectReferenceValue);
            if (texture == null) return;

            var width = CardHeight * texture.width / texture.height;

            // 右寄せにして画像を表示

            // テクスチャを表示する位置を計算
            var imageRect = new Rect
            {
                x = imgRect.xMax - width - Margin,
                y = imgRect.y,
                width = width,
                height = CardHeight
            };

            // 画像を表示
            GUI.DrawTexture(imageRect, texture);
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return CardHeight * 1.5f + Margin * 2;
    }
}
