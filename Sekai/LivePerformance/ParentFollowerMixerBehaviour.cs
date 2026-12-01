// Sekai.LivePerformance.ParentFollowerMixerBehaviour
namespace Sekai.LivePerformance;

class ParentFollowerMixerBehaviour
{
    public ParentFollowerMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.LivePerformance.ParentFollowerMixerBehaviour.RemoveParentFollower);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B57;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B6:
        if (x8 == 0) goto B63;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B9:
        if (x0 == 0) goto B63;
        LivePerformance.ParentFollowerTrack.UpdateCharacterBinding(/* … */);
        if (w8 != 0) goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B14:
        if (w8 == 0) goto B11;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B16:
        if (x19 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B22;
        if (w9 == 0) goto B70;

    B68:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        goto B57;

    B22:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w9 != 0) goto B68;

    B70:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B25:
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x23 == 0) goto B63;
        UnresolvedCall();
        if (w0 == 0) goto B31;
        // cmp w2, #1
        if (ArmCondition.LT) goto B32;
        System.Array.Clear(/* … */);
        goto B32;

    B71:
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        goto B83;

    B31:

    B32:
        if (x8 == 0) goto B63;

    B34:
        // cmp w23, w8
        if (ArmCondition.GE) goto B58;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B63;
        // cmp w23, w9
        if (ArmCondition.HS) goto B64;
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B40;
        // cmp w12, w11
        if (ArmCondition.HS) goto B48;

    B40:
        if (w8 != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B77;
        UnresolvedCall();
        CallConstructor<StreamingLive.ParentFollowInfo>(/* … */);
        if (x24 == 0) goto B63;
        if (x26 == 0) goto B63;
        UnresolvedCall();
        if (x25 == 0) goto B63;
        UnresolvedCall();
        if (x8 != 0) goto B34;
        goto B63;

    B48:
        // cmp x10, x9
        if (w8 != 0) goto B42;
        goto B41;

    B58:
        if (x0 == 0) goto B63;
        StreamingLive.ParentFollower.SetFollowInfos(/* … */);
        if (x8 == 0) goto B63;
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B62;
        goto B57;

    B77:
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:

    B83:

    B56:
        UnityEngine.Transform.set_rotation(/* … */);

    B57:
        return;

    B62:
        UnresolvedCall();
        UnityEngine.Transform.set_position(/* … */);
        UnresolvedCall();
        goto B56;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
    }

    private void RemoveParentFollower()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x19 == 0) goto B17;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Destroy(/* … */);

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Transform.set_localRotation(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

    public ParentFollowerTrack get_ParentFollowerTrack()
    {
        return Result();
    }

    public void set_ParentFollowerTrack(ParentFollowerTrack value)
    {
        TailCall(Unresolved);
    }

}
