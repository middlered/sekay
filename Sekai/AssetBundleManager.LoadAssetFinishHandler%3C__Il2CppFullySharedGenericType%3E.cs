// Sekai.AssetBundleManager.LoadAssetFinishHandler<__Il2CppFullySharedGenericType>
namespace Sekai;

class AssetBundleManager.LoadAssetFinishHandler<__Il2CppFullySharedGenericType>
{
    public LoadAssetFinishHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #1
        if (ArmCondition.NE) goto B6;
        goto B16;

    B3:
        if (w22 == 0) goto B18;
        if (x21 == 0) goto B17;
        goto B16;

    B6:
        goto B16;

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B12;
        if (w0 == 0) goto B14;
        goto B16;

    B15:

    B16:
        return Result();

    B12:
        if (w0 == 0) goto B19;
        goto B16;

    B14:
        goto B16;

    B19:
        goto B16;

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(T asset, AsyncCallback callback, object object)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 31)) == 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public virtual void EndInvoke(IAsyncResult result)
    {
        TailCall(Unresolved);
    }

    public virtual void Invoke(T asset)
    {
        TailJumpIndirect(x3);
    }

}
