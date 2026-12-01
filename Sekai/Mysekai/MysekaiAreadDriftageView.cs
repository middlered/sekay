// Sekai.Mysekai.MysekaiAreadDriftageView
namespace Sekai.Mysekai;

class MysekaiAreadDriftageView
{
    static MysekaiAreadDriftageView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        return Result();
    }

    public MysekaiAreadDriftageView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BoostOrEnhanceStaminaDamageEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B5;
        TailCall(Sekai.Mysekai.EffectManager.Emit);

    B5:
        UnresolvedCall();
    }

    public override UniTask ChangeAfterObject()
    {
        // Async MoveNext: 1064 bytes, 62 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void ForceChangeAfterObject()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Animator.set_speed(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B10;
        UnityEngine.Animator.SetBool(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void PlayDamageEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B5;
        TailCall(Sekai.Mysekai.EffectManager.Emit);

    B5:
        UnresolvedCall();
    }

    public void PlaySE()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B8:
        UnresolvedCall();
    }

    public UniTask PostStartAction()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public override void Setup(MysekaiUniqueID uid, bool isRareFixture, Action<ICollisionObject> onPlayerCollisionEnterFunction, Action<ICollisionObject> onPlayerCollisionExitFunction)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        Mysekai.HarvestBaseView.Setup(/* … */);
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.ParticleSystem.Play);

    B11:
        UnresolvedCall();
        Mysekai.HarvestBaseView.Setup(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
