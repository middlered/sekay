// Sekai.MCTimeline.LightClip
namespace Sekai.MCTimeline;

class LightClip
{
    public LightClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public LightClip.TargetType get_SelectedTargetType()
    {
        return Result();
    }

    public void set_CharacterId(int value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

    public void set_SelectedTargetType(LightClip.TargetType value)
    {
        return;
    }

}
