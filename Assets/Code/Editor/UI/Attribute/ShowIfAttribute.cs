using System;
using UnityEngine;

namespace Code.Editor.UI.Attribute
{
    [AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
    public class ShowIfAttribute : PropertyAttribute
    {
        public string ConditionFieldName { get; private set; }
        public object ConditionValue { get; private set; }

        public ShowIfAttribute(string conditionFieldName)
        {
            ConditionFieldName = conditionFieldName;
            ConditionValue = true; // 默认值为 true
        }
        
        public ShowIfAttribute(string conditionFieldName, object conditionValue)
        {
            ConditionFieldName = conditionFieldName;
            ConditionValue = conditionValue;
        }
    }
}