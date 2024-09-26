namespace ZusiKlassenLib.Common
{
    public interface IZusiObjectParent
    {
        IZusiObjectParent Parent { get; }

        T FindParent<T>() where T : IZusiObjectParent;
    }
}
