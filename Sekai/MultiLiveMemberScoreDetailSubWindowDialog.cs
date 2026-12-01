// Sekai.MultiLiveMemberScoreDetailSubWindowDialog
namespace Sekai;

class MultiLiveMemberScoreDetailSubWindowDialog
{
    public MultiLiveMemberScoreDetailSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(MultiLivePartyInfo partyInfo, List<UserMultiLiveClearScoreResponse> scores)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B112:
        if (x8 == 0) goto B50;
        if (x27 == 0) goto B51;
        if (x9 == 0) goto B52;
        // cmp w8, w9
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B54;
        if (x8 == 0) goto B41;
        goto B101;

    B100:
        if (x8 == 0) goto B41;

    B101:
        // cmp w9, w8
        if (ArmCondition.GE) goto B39;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        System.Int64.TryParse(/* … */);
        // cmp x24, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B103;
        if (x21 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B103;

    B102:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        // cmp x8, x24
        if (ArmCondition.EQ) goto B22;
        // cmp w26, w8
        if (ArmCondition.LT) goto B102;

    B103:
        UnresolvedCall();
        CallConstructor<UserMultiLiveClearScoreResponse>(/* … */);
        if (x8 == 0) goto B43;
        // cmp w1, w9
        if (ArmCondition.HS) goto B44;
        if (x0 == 0) goto B42;
        MultiLiveMemberScoreDetailDialogPlayerCell.Setup(/* … */);
        goto B100;

    B22:
        if (x8 == 0) goto B49;
        // cmp w24, w9
        if (ArmCondition.HS) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        _ = UserMultiLiveClearScoreResponse.ClearType;
        if (x25 == 0) goto B47;
        // cmp w0, #1
        MultiLiveMemberScoreDetailDialogPlayerCell.Setup(/* … */);
        goto B100;

    B27:
        UnresolvedCall();
        if (x8 == 0) goto B53;
        UnresolvedCall();
        if (x21 == 0) goto B55;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B59;

    B31:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B60;

    B35:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B58;
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);

    B39:
        return;

    B40:
        UnresolvedCall();
        goto B110;

    B41:
        UnresolvedCall();
        goto B110;

    B42:
        UnresolvedCall();
        goto B110;

    B43:
        UnresolvedCall();
        goto B110;

    B44:
        UnresolvedCall();
        goto B110;

    B45:
        UnresolvedCall();
        goto B110;

    B46:
        UnresolvedCall();
        goto B110;

    B47:
        UnresolvedCall();
        goto B110;

    B48:
        UnresolvedCall();
        goto B110;

    B49:
        UnresolvedCall();
        goto B110;

    B50:
        UnresolvedCall();
        goto B110;

    B51:
        UnresolvedCall();
        goto B110;

    B52:
        UnresolvedCall();
        goto B110;

    B53:
        UnresolvedCall();
        goto B110;

    B54:
        UnresolvedCall();
        goto B110;

    B55:
        UnresolvedCall();
        goto B110;

    B56:
        UnresolvedCall();
        goto B110;

    B57:
        UnresolvedCall();
        goto B110;

    B58:
        UnresolvedCall();
        goto B110;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        goto B110;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        goto B110;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        CP.LogUtility.LogException(/* … */);
        goto B39;

    B109:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
