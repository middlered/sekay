// Sekai.LivePerformance.WindVolumeOneSelfClip
namespace Sekai.LivePerformance;

class WindVolumeOneSelfClip
{
    public WindVolumeOneSelfClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Playables.Playable.Create);
    }

    public List<WindVolumeOneSelfClip.WindVolumeOneSelfClipParams> GetCloneWindVolumeParamsList()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B28;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B9:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B15;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetTimelineClip(TimelineClip timelineClip)
    {
        TailCall(Unresolved);
    }

    public Transform get_CharacterTransform()
    {
        return Result();
    }

    public TimelineClip get_TimelineClip()
    {
        return Result();
    }

    public WindVolumeOneSelfTrack get_WindVolumeOneSelfTrack()
    {
        return Result();
    }

    public List<WindVolumeOneSelfClip.WindVolumeOneSelfClipParams> get_WindVolumeParamsList()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_CharacterTransform(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_TimelineClip(TimelineClip value)
    {
        TailCall(Unresolved);
    }

    public void set_WindVolumeOneSelfTrack(WindVolumeOneSelfTrack value)
    {
        TailCall(Unresolved);
    }

    public void set_WindVolumeParamsList(List<WindVolumeOneSelfClip.WindVolumeOneSelfClipParams> value)
    {
        TailCall(Unresolved);
    }

}
