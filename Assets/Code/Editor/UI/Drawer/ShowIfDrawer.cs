using Code.Editor.UI;
using Editor.UI.Attribute;
using UnityEditor;
using UnityEngine;

namespace Editor.UI.Drawer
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
            object parentObject = ToolFunc.GetParentObject(property);

            if (parentObject == null)
                return true;

            object conditionValue = ToolFunc.GetMemberValue(
                parentObject,
                showIf.ConditionFieldName
            );

            if (conditionValue == null)
                return showIf.ConditionValue == null;

            return conditionValue.Equals(showIf.ConditionValue);
        }
    }
}