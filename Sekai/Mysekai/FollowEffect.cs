// Sekai.Mysekai.FollowEffect
namespace Sekai.Mysekai;

class FollowEffect
{
    public FollowEffect()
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
        goto B29;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B8:
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B32;
        if (x22 == 0) goto B32;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B32;
        if ((w9 & (1UL << 0)) == 0) goto B16;
        if (x0 != 0) goto B17;
        goto B32;

    B16:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;

    B17:
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B32;
        if ((w9 & (1UL << 0)) == 0) goto B21;
        if (x0 != 0) goto B22;
        goto B32;

    B21:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;

    B22:
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B32;
        if ((w9 & (1UL << 0)) == 0) goto B26;
        if (x0 != 0) goto B27;
        goto B32;

    B26:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;

    B27:
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x22 == 0) goto B32;
        UnityEngine.Transform.set_rotation(/* … */);

    B29:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        TailCall(UnityEngine.ParticleSystem.Play);

    B32:
        UnresolvedCall();
    }

    public void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B13;
        if (w8 == 0) goto B14;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B5:
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B29;
        if (x20 == 0) goto B29;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B29;
        if ((w9 & (1UL << 0)) == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B17;
        goto B29;

    B13:
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B15:
        return;

    B16:
        if (x0 == 0) goto B29;

    B17:
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B29;
        if ((w9 & (1UL << 0)) == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B22;
        goto B29;

    B21:
        if (x0 == 0) goto B29;

    B22:
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B29;
        if ((w9 & (1UL << 0)) == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B27;
        goto B29;

    B26:
        if (x0 == 0) goto B29;

    B27:
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B29;
        TailCall(UnityEngine.Transform.set_rotation);

    B29:
        UnresolvedCall();
    }

}
