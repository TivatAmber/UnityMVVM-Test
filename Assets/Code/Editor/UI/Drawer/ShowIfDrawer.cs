using System.Reflection;
using Code.Editor.UI.Attribute;
using UnityEditor;
using UnityEngine;

namespace Code.Editor.UI.Drawer
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (ShouldShow(property))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!ShouldShow(property))
            {
                return -EditorGUIUtility.standardVerticalSpacing;
            }
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        private bool ShouldShow(SerializedProperty property)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;
            object targetObject = property.serializedObject.targetObject;
        
            FieldInfo conditionField = targetObject.GetType().GetField(
                showIf.ConditionFieldName, 
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (conditionField != null)
            {
                object fieldValue = conditionField.GetValue(targetObject);
                return fieldValue != null && fieldValue.Equals(showIf.ConditionValue);
            }

            PropertyInfo conditionProperty = targetObject.GetType().GetProperty(
                showIf.ConditionFieldName, 
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (conditionProperty != null)
            {
                object propValue = conditionProperty.GetValue(targetObject);
                return propValue != null && propValue.Equals(showIf.ConditionValue);
            }

            Debug.LogWarning($"ShowIfAttribute 找不到条件: {showIf.ConditionFieldName}");
            return true;
        }
    }
}