// Sekai.Mysekai.ManagedEffect
namespace Sekai.Mysekai;

class ManagedEffect
{
    protected ManagedEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Finish()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Pause()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.Pause);

    B5:
        UnresolvedCall();
    }

    protected void Play(EffectModel model)
    {
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.ParticleSystem.Play);

    B3:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x0 == 0) goto B5;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public EffectType get_EffectType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsActive()
    {
        return Result();
    }

    public EffectModel get_Model()
    {
        return Result();
    }

    protected void set_IsActive(bool value)
    {
        return;
    }

    protected void set_Model(EffectModel value)
    {
        TailCall(Unresolved);
    }

}
