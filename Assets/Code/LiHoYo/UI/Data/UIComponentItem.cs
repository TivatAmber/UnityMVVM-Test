using System;
using Code.LiHoYo.UI.Data.EnumDefine;
using Editor.UI.Attribute;
using UnityEngine;

namespace Code.LiHoYo.UI.Data
{
    [Serializable]
    public class UIComponentItem
    {
        public string exposeName;
        public GameObject targetGameObject;
        public UIComponentEnum componentType;

        [ShowIf("componentType", UIComponentEnum.Custom)]
        public string customTypeName;
    }
}