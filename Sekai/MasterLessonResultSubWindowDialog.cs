// Sekai.MasterLessonResultSubWindowDialog
namespace Sekai;

class MasterLessonResultSubWindowDialog
{
    public MasterLessonResultSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PracticeResultDialogBase<object>..ctor);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PracticeResultDialogBase<object>..ctor);
    }

    protected override void CloseProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x20 == 0) goto B13;
        AssetManager.Dispose(/* … */);

    B12:
        TailCall(Sekai.SubWindowDialog.CloseProcess);

    B13:
        UnresolvedCall();
    }

    protected override void InitializeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        PracticeResultDialogBase<object>.InitializeView(/* … */);
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        UIPartsMasterLevel.Setup(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void SetupEffectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        PracticeResultDialogBase<object>.SetupEffectView(/* … */);
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UIPartsMasterLevel.Setup(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupRankUpView()
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UIPartsMasterLevel.Setup(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override string get_EffectCueName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
