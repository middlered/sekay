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
        if (w0 == 0) goto B14;
        TailCall(Sekai.Core.Streaming.MobAvatar.Play);

    B14:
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
        if ((w8 & (1UL << 0)) == 0) goto B91;
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x8 == 0) goto B61;
        if (x9 == 0) goto B92;
        goto B93;

    B91:
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);

    B92:

    B93:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B56;
        if (x8 == 0) goto B61;
        // cmp w9, w10
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        // fcmp s0, s2
        if (ArmCondition.MI) goto B76;
        // fcmp s0, s11
        // fcmp s0, s2
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        // fcmp s0, s11
        if (ArmCondition.LE) goto B76;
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
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x19 == 0) goto B61;
        TailCall(UnityEngine.Transform.set_localEulerAngles);

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B80;
        if (w8 != 0) goto B95;
        goto B47;

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B95;

    B47:
        UnresolvedCall();

    B95:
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
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B56;
        TailCall(Sekai.Core.Streaming.MobAvatar.Play);

    B56:
        return;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
    }

    public void Init(MobAvatar mobAvatar)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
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
