// Sekai.MCTimeline.PenlightColorBehaviour
namespace Sekai.MCTimeline;

class PenlightColorBehaviour
{
    public PenlightColorBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if (x0 == 0) goto B3;
        if (w1 == 0) goto B4;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherPenlightRandomColor);

    B3:
        return;

    B4:
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherPenlightColor);
    }

    public AvatarManager get_AvatarManager()
    {
        return Result();
    }

    public int get_ColorID()
    {
        return Result();
    }

    public float get_End()
    {
        return Result();
    }

    public float get_Noise()
    {
        return Result();
    }

    public float get_Start()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    public void set_AvatarManager(AvatarManager value)
    {
        TailCall(Unresolved);
    }

    public void set_ColorID(int value)
    {
        return;
    }

    public void set_End(float value)
    {
        return;
    }

    public void set_Noise(float value)
    {
        return;
    }

    public void set_Start(float value)
    {
        return;
    }

    public void set_UnitType(UnitType value)
    {
        return;
    }

}
