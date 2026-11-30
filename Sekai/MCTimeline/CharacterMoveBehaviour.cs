// Sekai.MCTimeline.CharacterMoveBehaviour
namespace Sekai.MCTimeline;

class CharacterMoveBehaviour
{
    public CharacterMoveBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void MoveCharacter()
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Core.VirtualLive.PerformerModel.Rotation(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B8:
        // cmp w8, #2
        // cmp w8, #0
        if (x0 == 0) goto B13;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);
        if (x0 == 0) goto B13;
        Core.VirtualLive.PerformerModel.Move(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        goto B8;

    B13:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        TailCall(Sekai.MCTimeline.CharacterMoveBehaviour.MoveCharacter);
    }

    public PerformerModel get_Character()
    {
        return Result();
    }

    public string get_FacialKey()
    {
        return Result();
    }

    public bool get_IsKeepRotate()
    {
        return Result();
    }

    public string get_MotionKey()
    {
        return Result();
    }

    public string get_MoveKey()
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

    public float get_RotationY()
    {
        return Result();
    }

    public CharacterMoveClip.Speed get_Speed()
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

    public void set_IsKeepRotate(bool value)
    {
        return;
    }

    public void set_MotionKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_MoveKey(string value)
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

    public void set_RotationY(float value)
    {
        return;
    }

    public void set_Speed(CharacterMoveClip.Speed value)
    {
        return;
    }

}
