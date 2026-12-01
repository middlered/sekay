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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Core.Model.MotionController.IsEyeballControlFace(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Core.Model.MotionController.EnableEyeballControl(/* … */);
        goto B19;

    B16:
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Core.Model.MotionController.DisableEyeballControl(/* … */);

    B19:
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
