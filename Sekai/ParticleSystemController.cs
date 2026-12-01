// Sekai.ParticleSystemController
namespace Sekai;

class ParticleSystemController
{
    public ParticleSystemController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.ParticleSystem.Clear(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 == 0) goto B12;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B13;
        if (x0 == 0) goto B12;
        UnityEngine.ParticleSystem.Clear(/* … */);
        if (x8 == 0) goto B12;
        // cmp w21, w9
        if (ArmCondition.HS) goto B14;
        if (x0 == 0) goto B12;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B6;

    B12:
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Play()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B3;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B3:
        if (x8 == 0) goto B14;

    B5:
        // cmp w20, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B14;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B5;
        goto B14;

    B9:
        if (x8 == 0) goto B14;

    B10:

    B11:
        // cmp w20, w9
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B14;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (x8 != 0) goto B11;

    B14:
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.ParticleSystem.Play(/* … */);

    B17:
        return;
    }

    public void Stop()
    {
        if (x0 == 0) goto B2;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B2:
        if (x8 == 0) goto B7;

    B4:
        // cmp w20, w9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B17;

    B3:
        // cmp x21, x9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B17;
        _ = UnityEngine.ParticleSystem.particleCount;
        if (x8 != 0) goto B3;
        goto B17;

    B7:
        if (x0 == 0) goto B17;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B19;
        // cmp w20, #0
        if (ArmCondition.GT) goto B19;
        if (x0 == 0) goto B12;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B12:
        if (x8 == 0) goto B17;

    B14:
        // cmp x20, x9
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B17;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B14;

    B17:
        UnresolvedCall();

    B18:

    B19:
        return;
    }

    public bool get_IsPlaying()
    {
        if (x8 == 0) goto B8;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B8;
        _ = UnityEngine.ParticleSystem.particleCount;
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.ParticleSystem.isPlaying;
        // cmp w20, #0
        return Result();
    }

}
