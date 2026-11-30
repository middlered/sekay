// Sekai.ChallengeLivePlayDayReward
namespace Sekai;

class ChallengeLivePlayDayReward
{
    public ChallengeLivePlayDayReward()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnClickInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ChallengeLivePlayDayRewardInfoDialog.Setup);

    B9:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 2, 68 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        UserDataManager.GetChallengeLivePlayDay(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetCurrentMasterChallengeLivePlayDayRewardPeriod(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x23 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        if (x8 != 0) goto B17;
        goto B39;

    B14:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B16:
        if (x8 == 0) goto B39;

    B17:
        if (x21 == 0) goto B34;
        goto B32;

    B19:
        // cmp w9, w8
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ChallengeLivePlayDayRewardCell.Setup(/* … */);
        if (x8 != 0) goto B32;
        goto B39;

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B39;
        // cmp x28, x9
        if (ArmCondition.HS) goto B38;
        // cmp x28, x8
        if (ArmCondition.GE) goto B29;
        if (x22 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x28, x8
        if (ArmCondition.HS) goto B38;
        if (x23 != 0) goto B19;
        goto B39;

    B29:
        if (x22 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B39;

    B32:
        // cmp x28, x8
        if (ArmCondition.LT) goto B21;
        goto B35;

    B34:
        // cmp w8, #1
        if (ArmCondition.GE) goto B36;

    B35:
        return;

    B36:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

}
