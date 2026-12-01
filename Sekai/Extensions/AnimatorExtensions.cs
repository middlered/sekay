// Sekai.Extensions.AnimatorExtensions
namespace Sekai.Extensions;

class AnimatorExtensions
{
    public static UniTask CrossFadeInFixedTimeAsync(Animator self, string stateName, float fixedTransitionDuration, CancellationToken ctx)
    {
        // Async MoveNext: 812 bytes, 39 blocks, 14 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.AnimatorExtensions.WaitUntilEndStateAsync x1
        // Async call: UnityEngine.Animator.CrossFadeInFixedTime x1
        // Generated implementations: 2, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static AnimationClip GetAnimationClip(Animator self, string clipName)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x19 == 0) goto B6;
        _ = UnityEngine.Animator.runtimeAnimatorController;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RuntimeAnimatorController.animationClips;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static float GetAnimationClipLength(Animator self, string clipName)
    {
        Extensions.AnimatorExtensions.GetAnimationClip(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.AnimationClip.get_length);

    B2:
        UnresolvedCall();
    }

    public static void InitializeState(Animator self, string stateName, int layer = 0)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Animator.Play);

    B2:
        UnresolvedCall();
    }

    public static UniTask PlayAsync(Animator self, string stateName, CancellationToken ctx, bool skipAnimationOnCancel = false)
    {
        // Async MoveNext: 1192 bytes, 70 blocks, 29 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlaySkip x1
        // Async call: Sekai.Extensions.AnimatorExtensions.WaitUntilEndStateAsync x1
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask PlayFromStartAsync(Animator self, string stateName, int layer = -1, CancellationToken ctx)
    {
        // Async MoveNext: 916 bytes, 48 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.AnimatorExtensions.WaitUntilEndStateAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Animator.Play x2
        // Generated implementations: 2, 928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void PlaySkip(Animator self, string stateName, int layer = 0)
    {
        if (x0 == 0) goto B2;
        UnityEngine.Animator.Play(/* … */);
        UnityEngine.Animator.ForceStateNormalizedTime(/* … */);
        TailCall(UnityEngine.Animator.Update);

    B2:
        UnresolvedCall();
    }

    public static void Skip(Animator self, string stateName, int layer = 0)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Animator.Play);

    B2:
        UnresolvedCall();
    }

    private static UniTask WaitUntilEndStateAsync(Animator self, string stateName, CancellationToken ctx)
    {
        // Async MoveNext: 2020 bytes, 128 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Animator.Update x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 4, 2504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
