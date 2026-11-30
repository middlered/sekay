// Sekai.Core.Streaming.MobWaitState
namespace Sekai.Core.Streaming;

class MobWaitState
{
    static MobWaitState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MobWaitState()
    {
        TailCall(System.Object..ctor);
    }

    private void ChangeMotion(MobAvatar mobAvatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        UnityEngine.Random.Range(/* … */);
        if (w0 == 0) goto B7;
        TailCall(Sekai.Core.Streaming.MobAvatar.Play);

    B7:
        Core.Streaming.MobAvatar.Play(/* … */);
        if (x8 == 0) goto B10;
        UnityEngine.Random.Range(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Execute(MobAvatar mobAvatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B61;
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x9 == 0) goto B61;
        if (x10 == 0) goto B11;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B56;

    B10:
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);

    B11:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B56;

    B12:
        if (x8 == 0) goto B61;
        // cmp w9, w10
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.forward;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B39;
        // fcmp s0, s11
        // fcmp s0, s2
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        // fcmp s0, s11
        if (ArmCondition.LE) goto B39;
        if (x20 == 0) goto B61;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B34;
        UnresolvedCall();
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B34;
        // fcmp s0, s1
        UnityEngine.Quaternion.SlerpUnclamped(/* … */);

    B34:
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localEulerAngles;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x19 == 0) goto B61;
        TailCall(UnityEngine.Transform.set_localEulerAngles);

    B39:
        if (w8 == 0) goto B57;
        if (w8 == 0) goto B58;

    B41:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B44;
        if (w8 != 0) goto B48;
        goto B47;

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        _ = UnityEngine.Time.deltaTime;
        if (x21 == 0) goto B61;
        // fcmp s9, s2
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B61;
        // cmp w9, w10
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        if (w8 == 0) goto B59;
        if (w8 == 0) goto B60;

    B54:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B56;
        TailCall(Sekai.Core.Streaming.MobAvatar.Play);

    B56:
        return;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B58:
        UnresolvedCall();
        goto B41;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B60:
        UnresolvedCall();
        goto B54;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
    }

    public void Init(MobAvatar mobAvatar)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.LookAt(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localEulerAngles;
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Random.Range(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        TailCall(Sekai.Core.Streaming.MobAvatar.Play);

    B14:
        UnresolvedCall();
    }

    public void Uninit(MobAvatar mobAvatar)
    {
        return;
    }

}
