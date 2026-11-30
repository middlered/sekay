// Sekai.Mysekai.HarvestObjectEffect
namespace Sekai.Mysekai;

class HarvestObjectEffect
{
    public HarvestObjectEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Emit(EffectModel model)
    {
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x21 == 0) goto B6;
        UnityEngine.Transform.set_rotation(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.ParticleSystem.Play);

    B6:
        UnresolvedCall();
    }

}
