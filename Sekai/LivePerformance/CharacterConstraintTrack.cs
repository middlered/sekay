// Sekai.LivePerformance.CharacterConstraintTrack
namespace Sekai.LivePerformance;

class CharacterConstraintTrack
{
    public CharacterConstraintTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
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
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B31;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        goto B26;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B15:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        LivePerformance.CharacterConstraintTrack.UpdateCharacterBinding(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Debug.Log(/* … */);

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B13;
        goto B12;

    B31:
        UnresolvedCall();
    }

    private Transform FindCharacter(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B14;
        goto B5;

    B4:
        if (x0 == 0) goto B14;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B13;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private Transform GetCharacterRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        if (x19 == 0) goto B8;
        TailCall(Sekai.Core.Streaming.StreamingLiveController.GetCharacterRoot);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void InActivePlayerParentConstraint()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B14:
        Utility.ConstraintUtility.RemoveParentConstraint(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.Transform.set_localRotation);

    B13:
        UnresolvedCall();
    }

    public bool UpdateCharacterBinding()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        LivePerformance.CharacterConstraintTrack.GetCharacterRoot(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B16:
        LivePerformance.CharacterConstraintTrack.FindCharacter(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B18:
        if (x21 == 0) goto B24;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B21:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B24;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        return Result();

    B24:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public Transform get_CharacterTransform()
    {
        return Result();
    }

}
