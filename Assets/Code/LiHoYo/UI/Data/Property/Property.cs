using System;
using Code.LiHoYo.UI.Interface;

namespace Code.LiHoYo.UI.Data.Property
{
    public class Property<T> : IProperty<T>
    {
        protected T value;
        public T Value => value;
        public event Action<T> OnValueChanged;
        
        public void ForceNotify()
        {
            Notify(Value);
        }

        protected void Notify(T newValue)
        {
            OnValueChanged?.Invoke(newValue);
        }
    }
}