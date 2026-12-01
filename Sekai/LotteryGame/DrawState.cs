// Sekai.LotteryGame.DrawState
namespace Sekai.LotteryGame;

class DrawState
{
    public DrawState(ScreenLayerLotteryGame owner, MasterOmikuji masterData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private IEnumerator FinishProcess()
    {
        // Generated implementations: 7, 1224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<LotteryGame.DrawState.<FinishProcess>d__11>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = ScreenLayerLotteryGame.DrawController;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = ScreenLayerLotteryGame.DrawController;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B16;
        _ = ScreenLayerLotteryGame.ResultView;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x0 != 0) goto B13;
        goto B16;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B13:
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B16;
        UnityEngine.Animator.SetBool(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x0 == 0) goto B4;
        _ = ScreenLayerLotteryGame.DrawController;
        if (x0 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B4:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private IEnumerator RevertPositionProcess()
    {
        // Generated implementations: 6, 488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<LotteryGame.DrawState.<RevertPositionProcess>d__10>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void UpdateControlEvent(ControlObject.ControlType type, PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.LO) goto B12;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w21, #1
        if (ArmCondition.NE) goto B30;
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B58;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        if (x0 == 0) goto B58;
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B58;
        UnityEngine.Animator.SetBool(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B12:
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B60;
        if (x20 == 0) goto B58;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B63;

    B21:
        if (x21 == 0) goto B58;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B58;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B48;
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B62;

    B30:
        return;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B58;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B58;
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B58;
        TailCall(UnityEngine.Animator.SetBool);

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:

    B63:
        UnresolvedCall();
        CallConstructor<LotteryGame.DrawState.<FinishProcess>d__11>(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        if (x20 == 0) goto B58;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B38:
        if (x1 == 0) goto B41;
        if (x0 == 0) goto B58;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<LotteryGame.DrawState.<RevertPositionProcess>d__10>(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x0 == 0) goto B58;
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B58;
        UnityEngine.Animator.SetBool(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        TailCall(Sekai.SoundManager.PlaySE);

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x0 == 0) goto B58;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B58;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B58:
        UnresolvedCall();
    }

}
