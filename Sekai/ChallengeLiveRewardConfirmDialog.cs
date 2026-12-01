// Sekai.ChallengeLiveRewardConfirmDialog
namespace Sekai;

class ChallengeLiveRewardConfirmDialog
{
    public ChallengeLiveRewardConfirmDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.DialogBase..ctor);
    }

    private void CreateListReachedBonus(bool isForce)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        if ((w20 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B81;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.GE) goto B66;

    B5:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B76;
        MasterDataManager.GetMasterChallengeLiveHighScoreRewards(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B78;
        UserDataManager.GetChallengeLiveSoloHighScoreRewards(/* … */);
        if (x0 == 0) goto B12;
        // cmp w9, #0
        if (w8 != 0) goto B14;
        goto B13;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (w8 == 0) goto B17;
        if (x23 != 0) goto B133;
        goto B18;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B133;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B133:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B79;
        if (x9 == 0) goto B134;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B134:
        UnresolvedCall();
        goto B135;

    B27:

    B135:
        CallIndirect(x9);

    B29:
        if (x22 == 0) goto B67;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B69;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x22 == 0) goto B70;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B71;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if ((w27 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B50:
        if (x8 == 0) goto B73;
        if (x24 == 0) goto B72;
        UIPartsRewardListCell.CreateCell(/* … */);
        if (x0 == 0) goto B74;
        UnresolvedCall();
        goto B29;

    B54:
        if (x21 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x20 != 0) goto B80;
        // cmp w22, #0xb
        if (ArmCondition.EQ) goto B137;
        if (w22 != 0) goto B66;

    B137:
        CommonPhaseRewardDetailDialog.SetFocusCell(/* … */);

    B66:
        return;

    B67:
        UnresolvedCall();
        goto B131;

    B68:
        UnresolvedCall();
        goto B131;

    B69:
        UnresolvedCall();
        goto B131;

    B70:
        UnresolvedCall();
        goto B131;

    B71:
        UnresolvedCall();
        goto B131;

    B72:
        UnresolvedCall();
        goto B131;

    B73:
        UnresolvedCall();
        goto B131;

    B74:
        UnresolvedCall();
        goto B131;

    B75:
        UnresolvedCall();
        goto B131;

    B76:
        UnresolvedCall();
        goto B131;

    B77:
        UnresolvedCall();
        goto B131;

    B78:
        UnresolvedCall();
        goto B131;

    B79:
        UnresolvedCall();
        goto B131;

    B80:
        UnresolvedCall();
        goto B131;

    B81:
        UnresolvedCall();
        goto B131;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:
        goto B125;
        goto B116;
        goto B116;
        goto B116;
        goto B119;
        goto B116;
        goto B119;
        goto B119;
        goto B119;
        goto B116;
        goto B119;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B119;

    B116:
        goto B120;
        goto B119;
        goto B119;

    B119:

    B120:
        // cmp w20, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B55;
        goto B62;

    B124:
        UnresolvedCall();

    B125:
        // cmp w20, #1
        if (ArmCondition.NE) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B129;
        UnresolvedCall();

    B129:
        CP.LogUtility.LogException(/* … */);
        goto B66;

    B130:
        UnresolvedCall();
        UnresolvedCall();

    B131:
        UnresolvedCall();

    B132:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        TailCall(Sekai.ChallengeLiveRewardConfirmDialog.CreateListReachedBonus);
    }

    public void Setup(int charaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        ChallengeLiveRewardConfirmDialog.CreateListReachedBonus(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
        goto B16;
        goto B10;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogException);

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

}
