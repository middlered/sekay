// Sekai.Mysekai.MysekaiAreaToolBoxView
namespace Sekai.Mysekai;

class MysekaiAreaToolBoxView
{
    static MysekaiAreaToolBoxView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        return Result();
    }

    public MysekaiAreaToolBoxView()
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
        return;
    }

    public override UniTask ChangeAfterObject()
    {
        // Async MoveNext: 1744 bytes, 112 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 1756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 1160 bytes, 64 blocks, 22 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Animator.SetBool x1
        // Async call: UnityEngine.Animator.set_speed x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 1172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayDamageEffect()
    {
        return;
    }

    public void PlaySE()
    {
        return;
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
        Mysekai.HarvestBaseView.Setup(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.ParticleSystem.Play);

    B2:
        UnresolvedCall();
    }

}
