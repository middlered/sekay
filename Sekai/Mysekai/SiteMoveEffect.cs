// Sekai.Mysekai.SiteMoveEffect
namespace Sekai.Mysekai;

class SiteMoveEffect
{
    public SiteMoveEffect()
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

}
