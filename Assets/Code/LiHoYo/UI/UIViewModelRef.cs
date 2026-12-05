using System.Collections.Generic;
using Code.LiHoYo.UI.Data;
using Code.LiHoYo.UI.Data.EnumDefine;
using UnityEngine;

namespace Code.LiHoYo.UI
{
    public class UIViewModelRef : MonoBehaviour
    {
        [SerializeField] public UIControllerTypeEnum uiControllerTypeEnum;
        [SerializeField] public List<UIComponentItem> componentItems;
    }
}
