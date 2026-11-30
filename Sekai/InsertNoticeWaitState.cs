// Sekai.InsertNoticeWaitState
namespace Sekai;

class InsertNoticeWaitState
{
    public InsertNoticeWaitState(ScreenLayerInsertNoti owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;

    B4:
        if (x0 == 0) goto B11;
        // cmp w20, w9
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        InsertNoticeRoot.Refresh(/* … */);
        if (x8 != 0) goto B4;
        goto B11;

    B9:
        if (x0 == 0) goto B11;
        InsertNoticeRoot.Refresh(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        return;
    }

    public override void OnUpdate()
    {
        return;
    }

}
