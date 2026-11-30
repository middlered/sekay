// Sekai.MCTimeline.CharacterMotionBehaviour
namespace Sekai.MCTimeline;

class CharacterMotionBehaviour
{
    public CharacterMotionBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void MotionCharacter()
    {
        if (x0 == 0) goto B3;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.PerformerModel.ChangeFacial);

    B3:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if (x0 == 0) goto B3;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.PerformerModel.ChangeFacial);

    B3:
        UnresolvedCall();
    }

    public PerformerModel get_Character()
    {
        return Result();
    }

    public string get_FacialKey()
    {
        return Result();
    }

    public string get_MotionKey()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public void set_Character(PerformerModel value)
    {
        TailCall(Unresolved);
    }

    public void set_FacialKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_MotionKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Offset(float value)
    {
        return;
    }

}
