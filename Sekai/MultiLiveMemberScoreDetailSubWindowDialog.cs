// Sekai.MultiLiveMemberScoreDetailSubWindowDialog
namespace Sekai;

class MultiLiveMemberScoreDetailSubWindowDialog
{
    public MultiLiveMemberScoreDetailSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B4:
        return;
    }

    private UniTask CloseProcessAsync()
    {
        // Async MoveNext: 1500 bytes, 84 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayMemorialAnimations()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveMemberScoreDetailDialogPlayerCell.PlayMemorialAnimation(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void Setup(MultiLivePartyInfo partyInfo, List<UserMultiLiveClearScoreResponse> scores)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B129;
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

    B129:
        if (x8 == 0) goto B50;
        if (x26 == 0) goto B51;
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
        // cmp w10, w9
        if (ArmCondition.HS) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        _ = UserMultiLiveClearScoreResponse.ClearType;
        if (x9 == 0) goto B47;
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

    private UniTask StopMemorialAnimationsAsync()
    {
        // Async MoveNext: 1680 bytes, 94 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1692 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
