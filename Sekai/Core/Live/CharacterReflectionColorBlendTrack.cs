// Sekai.Core.Live.CharacterReflectionColorBlendTrack
namespace Sekai.Core.Live;

class CharacterReflectionColorBlendTrack
{
    public CharacterReflectionColorBlendTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterTrackAsset<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x22 == 0) goto B18;
        if (x9 == 0) goto B7;
        // cmp w13, w12
        if (ArmCondition.HS) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B18;
        Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>.Initialize(/* … */);
        if (w8 != 0) goto B17;

    B13:
        UnresolvedCall();
        goto B17;

    B14:
        // cmp x11, x10
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B16:
        if (w8 == 0) goto B13;

    B17:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B62;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B62;
        // cmp x9, x8
        if (ArmCondition.NE) goto B62;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.Transform.childCount;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w26, #1
        if (ArmCondition.LT) goto B58;
        if (x25 == 0) goto B23;
        if (x23 == 0) goto B36;
        goto B14;

    B11:

    B12:
        UnresolvedCall();

    B13:
        // cmp w26, w27
        if (ArmCondition.EQ) goto B58;

    B14:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B62;
        UnityEngine.Transform.GetChild(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B19:
        if (x28 == 0) goto B62;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B11;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        goto B12;

    B23:
        if (x23 == 0) goto B47;
        goto B27;

    B25:
        UnresolvedCall();

    B26:
        // cmp w26, w27
        if (ArmCondition.EQ) goto B58;

    B27:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B62;
        UnityEngine.Transform.GetChild(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;
        goto B32;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B32:
        if (x28 == 0) goto B62;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        goto B62;

    B36:
        goto B38;

    B37:
        // cmp w26, w27
        if (ArmCondition.EQ) goto B58;

    B38:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B62;
        UnityEngine.Transform.GetChild(/* … */);
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;
        goto B43;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B43:
        if (x28 == 0) goto B62;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B37;
        UnresolvedCall();
        goto B37;

    B47:
        goto B49;

    B48:
        // cmp w26, w27
        if (ArmCondition.EQ) goto B58;

    B49:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B62;
        UnityEngine.Transform.GetChild(/* … */);
        if (w8 == 0) goto B53;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;
        goto B54;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B54:
        if (x28 == 0) goto B62;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        goto B62;

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B62;
        Core.Live.CharacterReflectionColorBlendMixerBehaviour.Initialize(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B62:
        UnresolvedCall();
    }

    protected override void OnBeforeTrackSerialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;

    B4:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B8:
        UnityEngine.Object.set_name(/* … */);
        return;
    }

    private void OnValidate()
    {
        return;
    }

}
