// Sekai.MCTimeline.EffectBehaviour
namespace Sekai.MCTimeline;

class EffectBehaviour
{
    public EffectBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
    }

    public string get_EffectKey()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public IStageManager get_StageManager()
    {
        return Result();
    }

    public void set_EffectKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Offset(float value)
    {
        return;
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_StageManager(IStageManager value)
    {
        TailCall(Unresolved);
    }

}
