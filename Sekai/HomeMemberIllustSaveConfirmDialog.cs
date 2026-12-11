// Sekai.HomeMemberIllustSaveConfirmDialog
namespace Sekai;

class HomeMemberIllustSaveConfirmDialog
{
    public HomeMemberIllustSaveConfirmDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    private void InvokeCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CommonMultiButtonDialog.GetButton(/* … */);
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B16;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B8:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        if (w8 != 0) goto B4;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B17:
        if (x19 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.Events.UnityEvent.Invoke);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnCloseExternal()
    {
        TailCall(Sekai.HomeMemberIllustSaveConfirmDialog.InvokeCancel);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        TailCall(Sekai.HomeMemberIllustSaveConfirmDialog.InvokeCancel);
    }

    public void SetupSlotPreview(SlotEditData[] slots)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x8, #0
        // ccmp x19, #0, #4, ne
        if (ArmCondition.NE) goto B4;

    B3:
        return;

    B4:
        goto B6;

    B5:
        if (x8 == 0) goto B18;

    B6:
        // cmp x24, x9
        if (ArmCondition.GE) goto B3;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        // cmp x24, x8
        if (ArmCondition.GE) goto B13;
        goto B14;

    B13:

    B14:
        if (x8 == 0) goto B18;
        // cmp x24, x9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B18;
        HomeMemberIllustSlotView.Refresh(/* … */);
        goto B5;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

}
