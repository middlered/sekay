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
        if (w8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        if (x8 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B7;
        PlayDayRewardPanelCell.SkipAnimation(/* … */);

    B7:
        if (x0 == 0) goto B9;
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
        // Async MoveNext: 2368 bytes, 161 blocks, 70 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Sekai.PlayDayRewardPanelCell.Play x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Generated implementations: 2, 2380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(ChallengeLivePlayDayRewardStatus status, int challengeLivePlayDays)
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
        goto B21;

    B20:
        if (x8 == 0) goto B39;

    B21:
        // cmp x27, x8
        if (ArmCondition.GE) goto B37;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B40;
        // cmp x27, x9
        if (ArmCondition.HS) goto B41;
        // cmp x27, x8
        if (ArmCondition.GE) goto B34;
        if (x25 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x27, x8
        if (ArmCondition.HS) goto B44;
        if (x24 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        PlayDayRewardPanelCell.Setup(/* … */);
        PlayDayRewardPanelCell.HideRewardInfoButton(/* … */);
        // cmp w8, w9
        if (ArmCondition.GT) goto B31;
        PlayDayRewardPanelCell.SetReceive(/* … */);

    B31:
        // cmp w28, w8
        PlayDayRewardPanelCell.SetNext(/* … */);
        // cmp w22, #2
        if (ArmCondition.NE) goto B20;
        // cmp w8, w9
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        goto B20;

    B34:
        if (x25 == 0) goto B46;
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
        goto B91;

    B40:
        UnresolvedCall();
        goto B91;

    B41:
        UnresolvedCall();
        goto B91;

    B42:
        UnresolvedCall();
        goto B91;

    B43:
        UnresolvedCall();
        goto B91;

    B44:
        UnresolvedCall();
        goto B91;

    B45:
        UnresolvedCall();
        goto B91;

    B46:
        UnresolvedCall();
        goto B91;

    B47:
        UnresolvedCall();
        goto B91;

    B48:
        UnresolvedCall();
        goto B91;

    B49:
        UnresolvedCall();
        goto B91;

    B50:
        UnresolvedCall();
        goto B91;

    B51:
        UnresolvedCall();
        goto B91;

    B52:
        UnresolvedCall();
        goto B91;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B92;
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

    B91:
        UnresolvedCall();

    B92:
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
