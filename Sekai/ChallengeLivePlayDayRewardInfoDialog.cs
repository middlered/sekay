// Sekai.ChallengeLivePlayDayRewardInfoDialog
namespace Sekai;

class ChallengeLivePlayDayRewardInfoDialog
{
    public ChallengeLivePlayDayRewardInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(UserChallengeLivePlayDay challengeLivePlayStatus, MasterChallengeLivePlayDayReward[] playDayRewards)
    {
        // Generated implementations: 3, 288 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B44;
        UnresolvedCall();
        if (x23 == 0) goto B12;
        if (x8 != 0) goto B13;
        goto B44;

    B12:
        if (x8 == 0) goto B44;

    B13:
        goto B15;

    B42:
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        if (x8 == 0) goto B44;

    B15:
        // cmp x26, x8
        if (ArmCondition.GE) goto B35;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B44;
        UnresolvedCall();
        if (x8 == 0) goto B44;
        // cmp x26, x9
        if (ArmCondition.HS) goto B40;
        if (x9 == 0) goto B44;
        if (x9 == 0) goto B44;
        // cmp x26, x8
        if (ArmCondition.GE) goto B32;
        if (x24 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        // cmp x26, x9
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        PlayDayRewardPanelCell.Setup(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B29;
        PlayDayRewardPanelCell.SetReceive(/* … */);

    B29:
        if (x8 == 0) goto B44;
        // cmp w8, #2
        if (ArmCondition.LT) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        PlayDayRewardPanelCell.SetOnClickRewardInfoButton(/* … */);
        goto B14;

    B32:
        if (x24 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B42;

    B44:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B44;
        CallIndirect(x9);
        return;

    B40:
        UnresolvedCall();
    }

}
