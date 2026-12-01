// Sekai.Mysekai.MysekaiAreaToneView
namespace Sekai.Mysekai;

class MysekaiAreaToneView
{
    public MysekaiAreaToneView()
    {
        TailCall(Sekai.Mysekai.HarvestBaseView..ctor);
    }

    public void BoostOrEnhanceStaminaDamageEffect()
    {
        return;
    }

    public override UniTask ChangeAfterObject()
    {
        // Async MoveNext: 1156 bytes, 66 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetHarvestActionTime x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.StartFade x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 1168 bytes total.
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
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.Mysekai.HarvestBaseView.Dispose);
    }

    public override void ForceChangeAfterObject()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B5:
        UnresolvedCall();
    }

    public void OnCollisionEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        Mysekai.MysekaiBGMManager.StartFade(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
    }

    public void OnCollisionExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x19 == 0) goto B5;
        Mysekai.MysekaiBGMManager.StartFade(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B5:
        UnresolvedCall();
    }

    public override UniTask OnPlayerActionStart(float animationSpeed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlayEnvironmentSE(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public void PlayDamageEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B5:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.HarvestBaseView.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 != 0) goto B17;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B6;

    B17:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        System.String.Concat(/* … */);
        UnresolvedCall();

    B5:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate);

    B6:
        UnresolvedCall();
    }

}
