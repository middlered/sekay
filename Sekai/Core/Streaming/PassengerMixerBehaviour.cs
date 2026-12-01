// Sekai.Core.Streaming.PassengerMixerBehaviour
namespace Sekai.Core.Streaming;

class PassengerMixerBehaviour
{
    public PassengerMixerBehaviour()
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

    private void DeactivateFollower()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        return;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        if (x19 == 0) goto B17;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B17;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Transform.set_localRotation(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public override void OnGraphStop(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        TailCall(Sekai.Core.Streaming.PassengerMixerBehaviour.DeactivateFollower);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.Core.Streaming.PassengerMixerBehaviour.RemoveRideableFollower);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B72;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B72;

    B6:
        if (x8 == 0) goto B73;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B11:
        if (x19 == 0) goto B73;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B73;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B14:
        if (x0 == 0) goto B73;
        Core.Streaming.PassengerTrack.UpdateCharacterBinding(/* … */);
        if (x8 == 0) goto B73;

    B17:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B72;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B72;

    B21:
        if (x19 == 0) goto B73;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B26:
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x23 == 0) goto B73;
        UnresolvedCall();
        if (w0 == 0) goto B38;
        // cmp w2, #1
        if (ArmCondition.LT) goto B39;
        System.Array.Clear(/* … */);
        goto B39;

    B32:
        if (x8 == 0) goto B73;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        goto B71;

    B38:

    B39:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B61;
        goto B42;

    B41:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x23, w0, sxtw
        if (ArmCondition.GE) goto B62;

    B42:
        if (x8 == 0) goto B73;
        // cmp x23, x8
        if (ArmCondition.GE) goto B62;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B41;
        if (x8 == 0) goto B73;
        // cmp x23, x9
        if (ArmCondition.HS) goto B74;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B50;
        // cmp w12, w11
        if (ArmCondition.HS) goto B59;

    B50:
        if (w8 != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        Core.Streaming.PassengerMixerBehaviour.ResolveParentTransform(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if (x24 == 0) goto B73;
        if (x25 == 0) goto B73;
        UnresolvedCall();
        goto B41;

    B59:
        // cmp x10, x9
        if (w8 != 0) goto B52;
        goto B51;

    B61:

    B62:
        if (x0 == 0) goto B73;
        Core.Streaming.RideableFollower.SetFollowInfos(/* … */);
        if (x8 == 0) goto B73;
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B66;
        goto B72;

    B66:
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:

    B71:
        UnityEngine.Transform.set_localRotation(/* … */);

    B72:
        return;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
    }

    private void RemoveRideableFollower()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        return;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        if (x19 == 0) goto B18;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Destroy(/* … */);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Transform.set_localRotation(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private Transform ResolveParentTransform(PassengerClip passengerClip, Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B28;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.Streaming.RideableObjectRegistry.Get(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B20;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B10:
        if (x22 == 0) goto B28;
        if (x24 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B14:
        if (x27 == 0) goto B28;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B26;
        // cmp x25, x8
        if (ArmCondition.LT) goto B14;

    B17:
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B20:
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetResolver(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B24;
        UnityEngine.ExposedReference<object>.Resolve(/* … */);
        goto B25;

    B24:

    B25:
        return Result();

    B26:
        if (w8 != 0) goto B19;
        goto B18;

    B28:
        UnresolvedCall();
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

    public void SetPassengerTrack(PassengerTrack track)
    {
        TailCall(Unresolved);
    }

}
