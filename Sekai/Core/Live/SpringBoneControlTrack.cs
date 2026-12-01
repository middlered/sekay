// Sekai.Core.Live.SpringBoneControlTrack
namespace Sekai.Core.Live;

class SpringBoneControlTrack
{
    public SpringBoneControlTrack()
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

    B2:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x22 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Core.Live.CharacterTrackAsset<__Il2CppFullySharedGenericType>.GetCharacterModel(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        goto B18;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B21:
        if (x22 == 0) goto B19;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;

    B14:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B19;
        Core.Live.SpringBoneControlMixerBehaviour.Initialize(/* … */);

    B18:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B24:
        if (x0 != 0) goto B14;

    B25:
        if (w8 != 0) goto B16;
        goto B15;

    B19:
        UnresolvedCall();
    }

}
