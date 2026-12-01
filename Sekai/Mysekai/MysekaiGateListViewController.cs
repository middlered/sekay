// Sekai.Mysekai.MysekaiGateListViewController
namespace Sekai.Mysekai;

class MysekaiGateListViewController
{
    public MysekaiGateListViewController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlaySkinReleaseEffectAsync(int mysekaiGateSkinId, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1100 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(MysekaiGateInvitationListCell.ViewData[] invitationListCellViewDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B4:
        UnresolvedCall();
    }

    public void Setup(MysekaiGateShuffleListCell.ViewData[] shuffleListCellViewDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B4:
        UnresolvedCall();
    }

    public void Setup(MysekaiGateSkinListCell.ViewData[] skinListCellViewDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B4:
        UnresolvedCall();
    }

    public void Setup(MysekaiGateUnitListCell.ViewData[] unitListCellViewDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B4:
        UnresolvedCall();
    }

    public void SwitchListView(MysekaiGateViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        goto B13;

    B68:
        UnresolvedCall();

    B69:
        CallIndirect(x9);

    B13:
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x21 == 0) goto B54;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B70;

    B27:

    B70:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        if (x9 == 0) goto B68;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;
        goto B68;

    B34:
        goto B69;

    B35:
        if (x22 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x21 != 0) goto B57;
        if (w20 == 0) goto B77;
        // cmp w20, #1
        if (ArmCondition.NE) goto B79;
        goto B45;

    B77:

    B45:
        UnresolvedCall();
        if (x19 == 0) goto B78;
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        return;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B36;
        goto B43;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerable<IMysekaiGateListView> get_GateListViews()
    {
        // Generated implementations: 8, 536 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        return Result();
    }

}
