// Sekai.LoadingView
namespace Sekai;

class LoadingView
{
    public LoadingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetDescription(string text)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterTip tip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        MasterTip.GetViewType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B9;
        if (w0 != 0) goto B12;
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B9:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailJumpIndirect(x3);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MasterTip.GetViewType(/* … */);
        if (w0 == 0) goto B5;

    B4:
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B7:
        UnresolvedCall();
    }

}
