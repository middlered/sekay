// Sekai.Mysekai.FootEffect
namespace Sekai.Mysekai;

class FootEffect
{
    public FootEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Emit(EffectModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B13;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B16;
        if (x22 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);

    B13:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.ParticleSystem.Play);

    B16:
        UnresolvedCall();
    }

    public void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B10;
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Transform.set_position);

    B10:
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
