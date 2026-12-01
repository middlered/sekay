// Sekai.Core.Streaming.MirrorCloneTrack
namespace Sekai.Core.Streaming;

class MirrorCloneTrack
{
    public MirrorCloneTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B7;
        Core.Streaming.MirrorCloneMixerBehaviour.Initialize(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private CharacterModel GetCharacterModelFromGameObject(GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        goto B10;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (x20 == 0) goto B51;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B9:

    B10:

    B11:
        Core.Streaming.MirrorCloneTrack.WarnSetupOnce(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B14:
        if (x20 == 0) goto B51;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B35;
        // cmp x9, x8
        if (w8 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;
        if (x21 == 0) goto B51;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B12;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        goto B50;

    B27:
        if (x20 == 0) goto B29;
        // cmp w11, w10
        if (ArmCondition.HS) goto B37;

    B29:
        if (w8 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B34;
        // cmp w11, w10
        if (ArmCondition.HS) goto B39;

    B34:
        goto B40;

    B35:
        if (w8 != 0) goto B21;
        goto B20;

    B37:
        // cmp x9, x8
        if (w8 != 0) goto B31;
        goto B30;

    B39:
        // cmp x9, x8

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;
        if (x21 == 0) goto B51;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B47:
        if (x20 == 0) goto B51;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        System.String.Concat(/* … */);

    B50:
        goto B11;

    B51:
        UnresolvedCall();
    }

    private void WarnSetupOnce(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (w9 == 0) goto B12;
        TailCall(UnityEngine.Debug.LogWarning);

    B12:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

}
