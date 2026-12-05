namespace Code.LiHoYo.UI.Interface
{
    /// <summary>
    /// 读写接口
    /// </summary>
    public interface IReadWriteableProperty: IProperty
    {
        public void ForceNotify();
    }
}