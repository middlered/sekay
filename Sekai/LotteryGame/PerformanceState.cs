// Sekai.LotteryGame.PerformanceState
namespace Sekai.LotteryGame;

class PerformanceState
{
    public PerformanceState(ScreenLayerLotteryGame owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B5;
        UnityEngine.Animator.SetTrigger(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public void OnUpdate()
    {
        if (x0 == 0) goto B6;
        _ = ScreenLayerLotteryGame.PerformanceAnimator;
        if (x0 == 0) goto B6;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.shortNameHash;
        // cmp w0, w8
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B6;
        ScreenLayerLotteryGame.ChangeState(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
