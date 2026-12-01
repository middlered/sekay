// Sekai.MCTimeline.FadeBehaviour
namespace Sekai.MCTimeline;

class FadeBehaviour
{
    public FadeBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp d3, d5
        if (ArmCondition.HI) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public BaseFrontView get_FrontView()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_Duration(float value)
    {
        return;
    }

    public void set_FrontView(BaseFrontView value)
    {
        TailCall(Unresolved);
    }

    public void set_Offset(float value)
    {
        return;
    }

}
