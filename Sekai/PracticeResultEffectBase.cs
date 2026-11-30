// Sekai.PracticeResultEffectBase
namespace Sekai;

class PracticeResultEffectBase
{
    protected PracticeResultEffectBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B2:
        return;
    }

    protected virtual void OnEffectEvent()
    {
        PracticeResultEffectBase.SetActiveParticle(/* … */);
        if (x0 == 0) goto B4;
        Coffee.UIExtensions.UIParticle.Play(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public virtual UniTask Play()
    {
        // Async MoveNext: 1136 bytes, 67 blocks, 30 conditional branches.
        // Generated implementations: 2, 1148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected UniTask PlayAnimator()
    {
        // Async MoveNext: 1492 bytes, 84 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Animator.Play x2
        // Generated implementations: 3, 1600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetActiveParticle(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Setup(Action onEffect, Action onCompleted)
    {
        PracticeResultEffectBase.SetActiveParticle(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public virtual void Skip()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B2:
        return;
    }

}
