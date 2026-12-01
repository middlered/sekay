// Sekai.LotteryGame.ControlableState
namespace Sekai.LotteryGame;

class ControlableState
{
    public ControlableState(ScreenLayerLotteryGame owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B8;
        UnityEngine.Animator.SetBool(/* … */);
        if (x0 == 0) goto B8;
        _ = ScreenLayerLotteryGame.BoxController;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener);

    B8:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x0 == 0) goto B4;
        _ = ScreenLayerLotteryGame.BoxController;
        if (x0 == 0) goto B4;
        if (x0 == 0) goto B4;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B18;
        _ = ScreenLayerLotteryGame.BoxController;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B18;
        _ = ScreenLayerLotteryGame.BoxController;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B18;
        _ = ScreenLayerLotteryGame.BoxController;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localPosition;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B17;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenLayerLotteryGame.ChangeState);

    B15:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B17;
        _ = UnityEngine.Time.deltaTime;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnUpdateControl(ControlObject.ControlType controlType, PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        // cmp w21, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w21, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B19;
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Animator.SetBool);

    B11:
        if (x0 == 0) goto B19;
        _ = ScreenLayerLotteryGame.BoxController;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B19;
        UnityEngine.Transform.set_localPosition(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B3;
        _ = LotteryGame.LotteryGameUtility.PlayShakeSESpeed;
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B38;

    B37:
        // fcmp s8, s0
        if (ArmCondition.HI) goto B3;
        goto B21;

    B10:
        return;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B38:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.HI) goto B3;

    B21:
        CP.NativePlugin.Haptic.Light(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);
        _ = LotteryGame.LotteryGameUtility.PlayShakeSEIntervalTimeSec;
        return;

    B19:
        UnresolvedCall();
    }

}
