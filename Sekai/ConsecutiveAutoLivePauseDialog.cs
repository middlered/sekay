// Sekai.ConsecutiveAutoLivePauseDialog
namespace Sekai;

class ConsecutiveAutoLivePauseDialog
{
    public ConsecutiveAutoLivePauseDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    protected override void OnCloseExternal()
    {
        TailJumpIndirect(x2);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B15;
        TailJumpIndirect(x3);

    B16:
        TailCall(Sekai.DialogBase.Close);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        AutoLiveUtility.GetCurrentConsecutiveAutoLiveRemainCount(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B15;
        CallIndirect(x9);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

}
