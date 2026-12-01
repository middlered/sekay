// Sekai.MCTimeline.CharacterLookAtBehaviour
namespace Sekai.MCTimeline;

class CharacterLookAtBehaviour
{
    public CharacterLookAtBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.PerformerLookAt.EndLookAt);

    B5:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Core.VirtualLive.PerformerLookAt.EndLookAt(/* … */);

    B23:
        // cmp w8, #1
        if (ArmCondition.GT) goto B28;
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Core.VirtualLive.PerformerLookAt.StartLookAtByAngle(/* … */);

    B11:
        return;

    B28:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #3
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.WeakReference<object>>(/* … */);
        if (x20 == 0) goto B21;
        TailCall(Sekai.Core.VirtualLive.PerformerLookAt.StartLookAtByGameObject);

    B8:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Core.VirtualLive.PerformerLookAt.StartLookAt(/* … */);
        return;

    B15:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(Sekai.Core.VirtualLive.PerformerLookAt.StartLookAtByPerformer);

    B21:
        UnresolvedCall();
    }

    public Vector2 get_Angle()
    {
        return Result();
    }

    public PerformerModel get_Character()
    {
        return Result();
    }

    public bool get_IsContinuousLookAt()
    {
        return Result();
    }

    public GameObject get_Player()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public float get_SpeedRate()
    {
        return Result();
    }

    public PerformerModel get_TargerCharacter()
    {
        return Result();
    }

    public CharacterLookAtClip.TargetType get_TargetType()
    {
        return Result();
    }

    public void set_Angle(Vector2 value)
    {
        return;
    }

    public void set_Character(PerformerModel value)
    {
        TailCall(Unresolved);
    }

    public void set_IsContinuousLookAt(bool value)
    {
        return;
    }

    public void set_Player(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_SpeedRate(float value)
    {
        return;
    }

    public void set_TargerCharacter(PerformerModel value)
    {
        TailCall(Unresolved);
    }

    public void set_TargetType(CharacterLookAtClip.TargetType value)
    {
        return;
    }

}
