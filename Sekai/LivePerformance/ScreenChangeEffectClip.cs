// Sekai.LivePerformance.ScreenChangeEffectClip
namespace Sekai.LivePerformance;

class ScreenChangeEffectClip
{
    public ScreenChangeEffectClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    public void SetClipDisplayName(GameObject effectPrefab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (x19 == 0) goto B10;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public ScreenChangeEffectInstanceData get_EffectInstanceData()
    {
        return Result();
    }

    public bool get_IsEnabledPresetSeed()
    {
        return Result();
    }

    public bool get_IsMatchedDuration()
    {
        return Result();
    }

    public GameObject get_ParticlePrefab()
    {
        return Result();
    }

    public Vector3 get_PositionOffset()
    {
        return Result();
    }

    public Vector3 get_RotationOffset()
    {
        return Result();
    }

    public ScreenChangeEffectTrack get_ScreenChangeEffectTrack()
    {
        return Result();
    }

    public TimelineClip get_TimelineClip()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_EffectInstanceData(ScreenChangeEffectInstanceData value)
    {
        TailCall(Unresolved);
    }

    public void set_ScreenChangeEffectTrack(ScreenChangeEffectTrack value)
    {
        TailCall(Unresolved);
    }

    public void set_TimelineClip(TimelineClip value)
    {
        TailCall(Unresolved);
    }

}
