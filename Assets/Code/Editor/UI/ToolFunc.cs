using System.Collections;
using System.Reflection;
using UnityEditor;

namespace Code.Editor.UI
{
    public static class ToolFunc
    {
        /// <summary>
        /// 解析 Unity 路径获取对应字段
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public static object GetParentObject(SerializedProperty property)
        {
            object current = property.serializedObject.targetObject;

            string path = property.propertyPath.Replace(".Array.data[", "[");
            string[] elements = path.Split('.');

            for (int i = 0; i < elements.Length - 1; i++)
            {
                string element = elements[i];
                int bracketIndex = element.IndexOf('[');

                if (bracketIndex >= 0)
                {
                    string memberName = element.Substring(0, bracketIndex);
                    int indexEnd = element.IndexOf(']', bracketIndex);
                    int index = int.Parse(
                        element.Substring(bracketIndex + 1, indexEnd - bracketIndex - 1)
                    );

                    current = GetMemberValue(current, memberName);

                    if (current is IList list)
                        current = list[index];
                    else
                        return null;
                }
                else
                {
                    current = GetMemberValue(current, element);
                }

                if (current == null)
                    return null;
            }

            return current;
        }

        public static object GetMemberValue(object source, string name)
        {
            if (source == null)
                return null;

            const BindingFlags flags =
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly;

            for (System.Type type = source.GetType(); type != null; type = type.BaseType)
            {
                FieldInfo field = type.GetField(name, flags);
                if (field != null)
                    return field.GetValue(source);

                PropertyInfo property = type.GetProperty(name, flags);
                if (property != null)
                    return property.GetValue(source);
            }

            return null;
        }
    }
}