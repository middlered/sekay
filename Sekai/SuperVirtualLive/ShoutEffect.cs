// Sekai.SuperVirtualLive.ShoutEffect
namespace Sekai.SuperVirtualLive;

class ShoutEffect
{
    public ShoutEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if (x8 == 0) goto B9;
        goto B3;

    B2:
        if (x8 == 0) goto B9;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        if (x20 == 0) goto B9;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B2;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B2;
        UnityEngine.ParticleSystem.Stop(/* … */);
        goto B2;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.ParticleSystem.Play(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.set_layer(/* … */);
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B11;

    B5:
        // cmp w21, w9
        if (ArmCondition.GE) goto B16;
        if (x20 == 0) goto B10;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = UnityEngine.ParticleSystem.particleCount;
        // cmp w0, #0
        if (ArmCondition.GT) goto B11;
        if (x8 != 0) goto B5;

    B10:
        UnresolvedCall();

    B11:
        return;

    B16:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B18;
        TailCall(UnityEngine.Object.Destroy);

    B18:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

}
