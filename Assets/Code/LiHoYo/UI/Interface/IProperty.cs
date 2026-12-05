using System;

namespace Code.LiHoYo.UI.Interface
{
    /// <summary>
    /// 只读接口
    /// </summary>
    public interface IProperty<T>
    {
        T Value { get; }
        public void ForceNotify();
        public event Action<T> OnValueChanged;
    }
}