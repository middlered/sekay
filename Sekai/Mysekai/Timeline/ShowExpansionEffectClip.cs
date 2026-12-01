// Sekai.Mysekai.Timeline.ShowExpansionEffectClip
namespace Sekai.Mysekai.Timeline;

class ShowExpansionEffectClip
{
    public ShowExpansionEffectClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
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
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public Vector3 get_CenterPosition()
    {
        return Result();
    }

    public Color get_EdgeColor()
    {
        return Result();
    }

    public float get_EndRadius()
    {
        return Result();
    }

    public Color get_FadeColor()
    {
        return Result();
    }

    public float get_GradientRange()
    {
        // fcmp s0, #0.0
        return Result();
    }

    public float get_MaxRadius()
    {
        return Result();
    }

    public float get_MinRadius()
    {
        return Result();
    }

    public float get_StartRadius()
    {
        return Result();
    }

}
