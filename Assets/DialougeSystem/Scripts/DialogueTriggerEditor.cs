using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(DialogueOptions))]
public class DialogueTriggerEditor : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        EditorGUI.BeginChangeCheck();
        
        // public string headerText;
        // public string bodyText;
        // public bool ignoreInput;
        // [Range(0.5f, 5f)]
        // public float waitTime;
        
        SerializedProperty headerText = property.FindPropertyRelative("headerText");
        SerializedProperty bodyText = property.FindPropertyRelative("bodyText");
        SerializedProperty ignoreInput = property.FindPropertyRelative("ignoreInput");  
        SerializedProperty waitTime = property.FindPropertyRelative("waitTime");

        float y = position.y;
        
        EditorGUI.LabelField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), label, EditorStyles.boldLabel);
        y  += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), headerText);
        y  += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), bodyText);
        y  += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), ignoreInput);
        y  += EditorGUIUtility.singleLineHeight;
        if (ignoreInput.boolValue)
        {
            EditorGUI.PropertyField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), waitTime);
        }

        EditorGUI.EndChangeCheck();
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        int lines = property.FindPropertyRelative("ignoreInput").boolValue ? 5 : 4;
        float h = EditorGUIUtility.singleLineHeight * lines;
        return h;
    }
}
