// Sekai.MusicVideoPoseDialog
namespace Sekai;

class MusicVideoPoseDialog
{
    public MusicVideoPoseDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    protected override void OnCloseExternal()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        TailCall(Sekai.CommonMultiButtonDialog.OnCloseExternal);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        return;
    }

    public void SetOnCloseExternal(Action action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B7;
        // cmp x9, x1
        if (ArmCondition.NE) goto B7;
        TailCall(Unresolved);

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

}
