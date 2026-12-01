// Sekai.Mysekai.MysekaiAreaTreasureBoxView
namespace Sekai.Mysekai;

class MysekaiAreaTreasureBoxView
{
    static MysekaiAreaTreasureBoxView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        return Result();
    }

    public MysekaiAreaTreasureBoxView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BoostOrEnhanceStaminaDamageEffect()
    {
        return;
    }

    public override UniTask ChangeAfterObject()
    {
        // Async MoveNext: 976 bytes, 55 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Dispose()
    {
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B7;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B7:
        return;
    }

    public override void ForceChangeAfterObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B8;

    B6:
        UnityEngine.Animator.SetBool(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void OnCollisionEnter()
    {
        return;
    }

    public void OnCollisionExit()
    {
        return;
    }

    public override UniTask OnPlayerActionStart(float animationSpeed)
    {
        // Async MoveNext: 496 bytes, 26 blocks, 11 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: UnityEngine.Animator.set_speed x1
        // Generated implementations: 2, 508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayDamageEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (w9 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Animator.SetBool);

    B11:
        UnresolvedCall();
    }

    public void PlaySE()
    {
        return;
    }

    public UniTask PostStartAction()
    {
        // Async MoveNext: 1044 bytes, 61 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: DG.Tweening.ShortcutExtensions.DORotate x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.Transform.get_eulerAngles x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public float get_Angle()
    {
        return Result();
    }

    public void set_Angle(float value)
    {
        return;
    }

}
