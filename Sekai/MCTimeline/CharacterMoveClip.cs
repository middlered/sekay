// Sekai.MCTimeline.CharacterMoveClip
namespace Sekai.MCTimeline;

class CharacterMoveClip
{
    public CharacterMoveClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.MCTimeline.MCTimelineCharacterBaseClip..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;
        goto B9;

    B7:
        if (x0 == 0) goto B14;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);

    B9:
        Core.VirtualLive.MCTimelineUtil.GetRotation(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;
        goto B13;

    B11:
        if (x0 == 0) goto B14;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        MCTimeline.CharacterMoveClip.GetMoveKey(/* … */);
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private T GetCharacterTrack<T>()
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B46;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (x22 != 0) goto B21;
        goto B12;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w8 == 0) goto B41;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        if (w8 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x21 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        // cmp w8, w9
        if (ArmCondition.NE) goto B24;
        goto B58;

    B38:

    B58:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B53;

    B59:
        return Result();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetMoveDuration(float length, CharacterMoveClip.Speed speed)
    {
        if (w0 == 0) goto B2;
        // cmp w0, #2

    B2:
        return Result();
    }

    public string GetMoveKey()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        // cmp w9, #1
        if (ArmCondition.NE) goto B20;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B14;
        return Result();

    B20:
        // cmp w8, #3
        if (ArmCondition.HS) goto B9;
        return Result();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B17;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        UnityEngine.Debug.LogError(/* … */);
        return Result();
    }

    public Vector3 GetPosition(CharacterMoveClip clip)
    {
        if (x1 == 0) goto B5;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;
        return Result();

    B3:
        if (x0 == 0) goto B5;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void SetDuration()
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

    B2:
        MCTimeline.CharacterMoveClip.GetCharacterTrack<object>(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B29;
        if (x20 == 0) goto B57;
        goto B8;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B7:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w21, w0
        if (ArmCondition.GE) goto B29;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B57;
        if (w8 == 0) goto B12;
        if (x26 != 0) goto B13;
        goto B6;

    B12:
        UnresolvedCall();
        if (x26 == 0) goto B6;

    B13:
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (w21 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B29;
        // cmp w12, w11
        if (ArmCondition.LO) goto B29;
        // cmp x10, x9
        if (w8 != 0) goto B30;
        goto B48;

    B21:
        MCTimeline.CharacterMoveClip.GetCharacterTrack<object>(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B29;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B57;
        if (x20 == 0) goto B57;
        // cmp w11, w10
        if (ArmCondition.LO) goto B57;
        // cmp x9, x8
        if (ArmCondition.NE) goto B57;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B45;
        goto B47;

    B29:
        if (w8 == 0) goto B48;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;

    B31:
        if (x20 == 0) goto B57;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x19 == 0) goto B57;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B55;
        goto B38;

    B36:
        if (x0 == 0) goto B57;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B55;

    B38:
        if (x0 == 0) goto B57;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B56;

    B45:
        if (x0 == 0) goto B57;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);

    B47:
        if (w8 != 0) goto B30;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B49:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B38;

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B40:
        UnresolvedCall();

    B56:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        // cmp w8, #2
        // cmp w8, #0
        if (x0 == 0) goto B57;
        // cmp w8, #0
        UnityEngine.Timeline.TimelineClip.set_duration(/* … */);
        return;

    B57:
        UnresolvedCall();
    }

    public string get_Direction()
    {
        return Result();
    }

    public Vector3 get_DirectionPos()
    {
        return Result();
    }

    public bool get_IsKeepRotate()
    {
        return Result();
    }

    public string get_MoveKey()
    {
        TailCall(Sekai.MCTimeline.CharacterMoveClip.GetMoveKey);
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public CharacterMoveClip.Speed get_SpeedType()
    {
        return Result();
    }

    public string get_TargetPosition()
    {
        return Result();
    }

    public void set_Direction(string value)
    {
        TailCall(Unresolved);
    }

    public void set_DirectionPos(Vector3 value)
    {
        return;
    }

    public void set_IsKeepRotate(bool value)
    {
        return;
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_SpeedType(CharacterMoveClip.Speed value)
    {
        return;
    }

    public void set_TargetPosition(string value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
