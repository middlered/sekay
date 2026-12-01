// Sekai.PieceOfMemoryButton
namespace Sekai;

class PieceOfMemoryButton
{
    public PieceOfMemoryButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(AreaTimeType areaTImeType, Action onInToMemory, Action onToCurrentTime, bool enabledBalloon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        PieceOfMemoryButton.UpdateView(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B6:
        UnresolvedCall();
    }

    private void OnClickButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B11;
        if (x8 != 0) goto B7;

    B5:
        return;

    B6:
        if (x8 == 0) goto B5;

    B7:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 == 0) goto B13;
        UnityEngine.Debug.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Debug.LogError(/* … */);
        return;
    }

    private void OnPlayAnimationSE(string cueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySE);

    B4:
        UnresolvedCall();
    }

    private void OnPressButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B12;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Animator.Play);

    B6:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Animator.Play);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 == 0) goto B14;
        UnityEngine.Debug.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Debug.LogError(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void SetIdleAnimation(AreaTimeType targetAreaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B6;
        if (w20 != 0) goto B12;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Animator.Play);

    B6:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Animator.Play);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask StartToCurrentTimeAnimation(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1048 bytes, 61 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Animator.Play x1
        // Generated implementations: 3, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask StartToMemoryAnimation(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1048 bytes, 61 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Animator.Play x1
        // Generated implementations: 3, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask StartTouchAnimation(AreaTimeType targetAreaTimeType, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1860 bytes, 101 blocks, 44 conditional branches.
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 2, 1872 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateCollaboBalloonActive(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B5:
        UnresolvedCall();
    }

    private void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B12;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Animator.Play);

    B6:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Animator.Play);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 == 0) goto B14;
        UnityEngine.Debug.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Debug.LogError(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
