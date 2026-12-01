// Sekai.MCTimeline.CharacterSpawnClip
namespace Sekai.MCTimeline;

class CharacterSpawnClip
{
    public CharacterSpawnClip()
    {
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public Vector3 GetPosition()
    {
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B2;
        return Result();

    B2:
        if (x0 == 0) goto B4;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);
        return Result();

    B4:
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

    public string get_EffectKey()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public string get_TargetPosition()
    {
        return Result();
    }

    public bool get_UseCharacterFade()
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

    public void set_EffectKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_TargetPosition(string value)
    {
        TailCall(Unresolved);
    }

    public void set_UseCharacterFade(bool value)
    {
        return;
    }

}
