// Sekai.Live2D.Live2DLoaderBase
namespace Sekai.Live2D;

class Live2DLoaderBase
{
    public Live2DLoaderBase(string keyCode)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    protected void Unload<T>(T target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Resources.UnloadAsset);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public string get_KeyCode()
    {
        return Result();
    }

    public AssetBundleLoader get_Loader()
    {
        return Result();
    }

    public Live2DLoaderStatus get_Status()
    {
        return Result();
    }

    protected void set_KeyCode(string value)
    {
        TailCall(Unresolved);
    }

    protected void set_Status(Live2DLoaderStatus value)
    {
        return;
    }

}
