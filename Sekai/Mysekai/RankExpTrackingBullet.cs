// Sekai.Mysekai.RankExpTrackingBullet
namespace Sekai.Mysekai;

class RankExpTrackingBullet
{
    public RankExpTrackingBullet()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Emit(EffectModel model)
    {
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B20;
        goto B13;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:

    B13:
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Random.Range(/* … */);
        // tst w8, #1
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x21 == 0) goto B17;
        UnityEngine.Transform.set_rotation(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.ParticleSystem.Play);

    B17:
        UnresolvedCall();
    }

    private void Update()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        if (x8 == 0) goto B42;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B40;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B8:
        // fcmp s0, s1
        if (x0 == 0) goto B42;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B46;
        goto B22;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Time.deltaTime;
        UnityEngine.Vector3.RotateTowards(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x20 == 0) goto B42;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = UnityEngine.Time.deltaTime;
        if (x20 == 0) goto B42;
        UnityEngine.Transform.Translate(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LT) goto B40;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B35;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B40;

    B35:
        if (x0 == 0) goto B42;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        CallIndirect(x9);

    B39:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);

    B40:
        _ = UnityEngine.Time.deltaTime;

    B41:
        return;

    B42:
        UnresolvedCall();
    }

}
