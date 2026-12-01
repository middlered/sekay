// Sekai.LivePerformance.CharacterMonitorMixerBehaviour
namespace Sekai.LivePerformance;

class CharacterMonitorMixerBehaviour
{
    public CharacterMonitorMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private bool CheckDisableDelayedFollow(List<int> clipIndexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B30;
        if (x9 == 0) goto B21;
        // cmp w8, w10
        if (ArmCondition.GE) goto B30;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        // cmp w12, w11
        if (ArmCondition.LO) goto B30;
        // cmp x10, x9
        if (ArmCondition.NE) goto B30;
        goto B32;

    B18:

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckHeadTracking(List<int> clipIndexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B30;
        if (x9 == 0) goto B21;
        // cmp w8, w10
        if (ArmCondition.GE) goto B30;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        // cmp w12, w11
        if (ArmCondition.LO) goto B30;
        // cmp x10, x9
        if (ArmCondition.NE) goto B30;
        goto B32;

    B18:

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B90;
        // cmp w0, #1
        if (ArmCondition.LT) goto B90;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Timeline.Common.PlayableUtil.GetCurrentClipIndexes(/* … */);
        if (x0 == 0) goto B20;
        if (w22 == 0) goto B20;
        LivePerformance.CharacterMonitorMixerBehaviour.CheckDisableDelayedFollow(/* … */);
        if (x21 == 0) goto B71;
        LivePerformance.CharacterMonitorMixerBehaviour.CheckHeadTracking(/* … */);
        if (x21 == 0) goto B71;
        // cmp w22, #1
        if (ArmCondition.LE) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B71;
        // cmp w8, w9
        if (ArmCondition.HS) goto B72;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B71;
        // cmp w8, w9
        if (ArmCondition.HS) goto B72;
        if (x23 == 0) goto B71;
        if (x22 == 0) goto B71;
        if (x9 == 0) goto B18;
        // cmp w12, w11
        if (ArmCondition.HS) goto B37;

    B18:
        if (x9 != 0) goto B38;
        goto B39;

    B20:
        if (x0 == 0) goto B71;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B71;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B71;
        LivePerformance.CharacterMonitorTrack.SetActiveTargetMesh(/* … */);
        goto B90;

    B82:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B71;
        // cmp w8, w9
        if (ArmCondition.HS) goto B72;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        // cmp w12, w11
        if (ArmCondition.LO) goto B71;
        // cmp x10, x9
        if (ArmCondition.NE) goto B71;
        if (x9 == 0) goto B71;
        if (x22 == 0) goto B50;

    B32:
        if (x0 == 0) goto B71;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B71;
        // cmp x20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B53;
        if (x0 == 0) goto B71;
        LivePerformance.CharacterMonitorTrack.SetActiveTargetMesh(/* … */);
        goto B68;

    B37:
        // cmp x10, x8
        if (x9 == 0) goto B39;

    B38:
        // cmp w12, w11
        if (ArmCondition.HS) goto B58;

    B39:
        if (w8 != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B90;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B90;
        _ = UnityEngine.Timeline.TimelineClip.end;
        if (x20 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x21 == 0) goto B71;
        if (x9 == 0) goto B71;
        // fcmp s0, s2
        // fcmp s0, #0.0
        if (x22 != 0) goto B32;

    B50:
        if (x0 == 0) goto B71;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B71;
        UnityEngine.GameObject.SetActive(/* … */);

    B53:
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B62;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B58:
        // cmp x10, x8
        if (w8 != 0) goto B41;
        goto B40;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B61:
        if (w8 == 0) goto B56;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B71;
        LivePerformance.CharacterMonitorTrack.SetActiveTargetMesh(/* … */);

    B68:
        if (x0 == 0) goto B71;
        LivePerformance.CharacterMonitorCamera.UpdateCamera(/* … */);
        if (x0 == 0) goto B71;
        LivePerformance.CharacterMonitorTrack.SetMeshIntensity(/* … */);

    B90:
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
    }

    public void Setup(CharacterMonitorTrack characterMonitorTrack, CharacterMonitorCamera characterMotionCamera)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
