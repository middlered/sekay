// Sekai.Mysekai.SiteEnvironmentEffector
namespace Sekai.Mysekai;

class SiteEnvironmentEffector
{
    public SiteEnvironmentEffector()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask DestroyOnTime()
    {
        // Async MoveNext: 1628 bytes, 107 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.ParticleSystem.get_isPlaying x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1640 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsActiveParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B13;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        if (x19 == 0) goto B14;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public void Play()
    {
        if (x19 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.ParticleSystem.Play(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B7;

    B10:
        UnresolvedCall();
    }

    public void Setup(SiteEnvironmentEffector.RotationType rotationType = (SiteEnvironmentEffector.RotationType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B7;

    B10:
        UnresolvedCall();
    }

    public void Stop(bool immediate = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B7:
        if (w20 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(UnityEngine.Object.Destroy);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Inverse(/* … */);
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.Transform.set_localRotation);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
