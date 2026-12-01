// Sekai.Mysekai.OnShotEffect
namespace Sekai.Mysekai;

class OnShotEffect
{
    public OnShotEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Emit(EffectModel model)
    {
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Transform.set_position(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.Play);

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B9;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B9;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

}
