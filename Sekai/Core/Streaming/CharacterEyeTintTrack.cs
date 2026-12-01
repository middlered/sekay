// Sekai.Core.Streaming.CharacterEyeTintTrack
namespace Sekai.Core.Streaming;

class CharacterEyeTintTrack
{
    public CharacterEyeTintTrack()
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
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private CharacterModel GetCharacterModelFromGameObject(GameObject gameObject)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B21;

    B8:
        if (x20 == 0) goto B46;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B21;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B15:
        if (x20 == 0) goto B46;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B18:
        _ = UnityEngine.Object.name;

    B19:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnityEngine.Debug.LogError(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B24:
        if (x20 == 0) goto B42;
        // cmp x9, x8
        if (w8 != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;
        if (x19 == 0) goto B46;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B22;
        _ = UnityEngine.Object.name;
        goto B19;

    B33:
        if (x20 == 0) goto B35;
        // cmp w11, w10
        if (ArmCondition.HS) goto B44;

    B35:
        if (w8 != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        if (x20 == 0) goto B46;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B21;
        goto B20;

    B42:
        if (w8 != 0) goto B27;
        goto B26;

    B44:
        // cmp x9, x8
        if (w8 != 0) goto B37;
        goto B36;

    B46:
        UnresolvedCall();
    }

}
