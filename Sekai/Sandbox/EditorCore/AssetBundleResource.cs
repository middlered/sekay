// Sekai.Sandbox.EditorCore.AssetBundleResource
namespace Sekai.Sandbox.EditorCore;

class AssetBundleResource
{
    public AssetBundleResource()
    {
        TailCall(System.Object..ctor);
    }

    public void CloseStream()
    {
        if (x0 == 0) goto B2;
        System.IO.Stream.Dispose(/* … */);

    B2:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(CP.LogUtility.LogException);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Unload(bool unloadLoadedAsset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B8;
        UnityEngine.AssetBundle.Unload(/* … */);

    B7:
        TailCall(Sekai.Sandbox.EditorCore.AssetBundleResource.CloseStream);

    B8:
        UnresolvedCall();
        goto B17;
        goto B11;
        goto B11;

    B11:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogException(/* … */);
        TailCall(Sekai.Sandbox.EditorCore.AssetBundleResource.CloseStream);

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

}
