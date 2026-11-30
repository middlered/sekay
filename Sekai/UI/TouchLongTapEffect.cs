// Sekai.UI.TouchLongTapEffect
namespace Sekai.UI;

class TouchLongTapEffect
{
    public TouchLongTapEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool CountLongTap()
    {
        _ = UnityEngine.Time.deltaTime;
        CP.MathUtility.ClampMax(/* … */);
        // fcmp s0, s1
        return Result();
    }

    public void EndEffect()
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x19 == 0) goto B6;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_loop(/* … */);
        _ = UnityEngine.ParticleSystem.emission;
        UnityEngine.ParticleSystem.EmissionModule.set_enabled(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void StartEffect()
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B4:
        if (x19 == 0) goto B8;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_loop(/* … */);
        _ = UnityEngine.ParticleSystem.emission;
        UnityEngine.ParticleSystem.EmissionModule.set_enabled(/* … */);
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B3;
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void StopEffect()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
