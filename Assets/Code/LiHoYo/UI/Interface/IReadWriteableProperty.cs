namespace Code.LiHoYo.UI.Interface
{
    /// <summary>
    /// 读写接口
    /// </summary>
    public interface IReadWriteableProperty<T>: IProperty<T>
    {
        new T Value { get; set; }
    }
}