// Sekai.ChallengeLivePlayDayRewardResultDialog
namespace Sekai;

class ChallengeLivePlayDayRewardResultDialog
{
    public ChallengeLivePlayDayRewardResultDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    public void OnClickCancel()
    {
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        if (x8 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        if (x8 == 0) goto B17;
        PlayDayRewardPanelCell.SkipAnimation(/* … */);

    B17:
        if (x8 == 0) goto B9;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B9:

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public UniTask PlayAnimation()
    {
        // Async MoveNext: 2268 bytes, 155 blocks, 64 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Sekai.PlayDayRewardPanelCell.Play x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Generated implementations: 2, 2280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(ChallengeLivePlayDayRewardStatus status, int challengeLivePlayDays)
    {
        // Generated implementations: 2, 60 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UserDataManager.GetChallengeLivePlayDay(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetCurrentMasterChallengeLivePlayDayRewardPeriod(/* … */);
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B13;
        if (x23 != 0) goto B17;
        goto B14;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        goto B38;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B52;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        goto B38;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B50;
        if (x8 == 0) goto B39;
        goto B94;

    B20:
        if (x8 == 0) goto B39;

    B94:
        // cmp x26, x8
        if (ArmCondition.GE) goto B37;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B40;
        // cmp x26, x9
        if (ArmCondition.HS) goto B41;
        // cmp x26, x8
        if (ArmCondition.GE) goto B101;
        if (x24 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B45;
        if (x22 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        PlayDayRewardPanelCell.Setup(/* … */);
        PlayDayRewardPanelCell.HideRewardInfoButton(/* … */);
        // cmp w8, w9
        if (ArmCondition.GT) goto B100;
        PlayDayRewardPanelCell.SetReceive(/* … */);

    B100:
        // cmp w28, w8
        PlayDayRewardPanelCell.SetNext(/* … */);
        // cmp w21, #2
        if (ArmCondition.NE) goto B20;
        // cmp w8, w9
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        goto B20;

    B101:
        if (x24 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B20;

    B37:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();

    B38:
        return;

    B39:
        UnresolvedCall();
        goto B104;

    B40:
        UnresolvedCall();
        goto B104;

    B41:
        UnresolvedCall();
        goto B104;

    B42:
        UnresolvedCall();
        goto B104;

    B43:
        UnresolvedCall();
        goto B104;

    B44:
        UnresolvedCall();
        goto B104;

    B45:
        UnresolvedCall();
        goto B104;

    B46:
        UnresolvedCall();
        goto B104;

    B47:
        UnresolvedCall();
        goto B104;

    B48:
        UnresolvedCall();
        goto B104;

    B49:
        UnresolvedCall();
        goto B104;

    B50:
        UnresolvedCall();
        goto B104;

    B51:
        UnresolvedCall();
        goto B104;

    B52:
        UnresolvedCall();
        goto B104;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Console.WriteLine(/* … */);
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();

    B104:
        UnresolvedCall();

    B105:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MasterChallengeLivePlayDayReward[] get_ChallengeLivePlayDayRewards()
    {
        return Result();
    }

    public bool get_IsAnimationFinish()
    {
        return Result();
    }

    public int get_StampNeedCount()
    {
        return Result();
    }

    private void set_ChallengeLivePlayDayRewards(MasterChallengeLivePlayDayReward[] value)
    {
        TailCall(Unresolved);
    }

    public void set_IsAnimationFinish(bool value)
    {
        return;
    }

    private void set_StampNeedCount(int value)
    {
        return;
    }

}
