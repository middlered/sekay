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
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailCall(Sekai.CommonMultiButtonDialog.OnCloseExternal);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        return;
    }

    public void SetOnCloseExternal(Action action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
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
