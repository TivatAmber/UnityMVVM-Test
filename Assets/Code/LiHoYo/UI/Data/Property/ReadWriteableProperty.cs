using System;
using Code.LiHoYo.UI.Interface;

namespace Code.LiHoYo.UI.Data.Property
{
    public class ReadWriteableProperty<T>: Property<T>, IReadWriteableProperty<T>
    {
        public new T Value
        {
            get => value;
            set
            {
                if (this.value.Equals(value)) return;
                this.value = value;
                Notify(value);
            }
        }
    }
}