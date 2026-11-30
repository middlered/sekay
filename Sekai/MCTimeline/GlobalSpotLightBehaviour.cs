// Sekai.MCTimeline.GlobalSpotLightBehaviour
namespace Sekai.MCTimeline;

class GlobalSpotLightBehaviour
{
    public GlobalSpotLightBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B16;

    B13:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B14:
        UnresolvedCall();

    B15:

    B16:
        CallIndirect(x8);
        return;
    }

    public Vector3 get_CenterPosition()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public float get_FadeEndRadius()
    {
        return Result();
    }

    public float get_FadeStartRadius()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public IStageManager get_StageManager()
    {
        return Result();
    }

    public void set_CenterPosition(Vector3 value)
    {
        return;
    }

    public void set_Duration(float value)
    {
        return;
    }

    public void set_FadeEndRadius(float value)
    {
        return;
    }

    public void set_FadeStartRadius(float value)
    {
        return;
    }

    public void set_Offset(float value)
    {
        return;
    }

    public void set_StageManager(IStageManager value)
    {
        TailCall(Unresolved);
    }

}
