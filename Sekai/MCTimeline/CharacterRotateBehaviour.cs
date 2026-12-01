// Sekai.MCTimeline.CharacterRotateBehaviour
namespace Sekai.MCTimeline;

class CharacterRotateBehaviour
{
    public CharacterRotateBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private string GetRotationKey(float start, float end)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        // fcmp s1, s2
        // fcmp s0, #0.0
        return Result();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        TailCall(Sekai.MCTimeline.CharacterRotateBehaviour.RotateCharacter);
    }

    public void RotateCharacter()
    {
        // Generated implementations: 2, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        Core.VirtualLive.MCTimelineUtil.GetRotation(/* … */);
        if (x0 == 0) goto B11;
        Core.VirtualLive.PerformerModel.Rotation(/* … */);
        if (x0 == 0) goto B11;
        Core.VirtualLive.PerformerModel.SetLayerWeight(/* … */);
        if (x0 == 0) goto B11;
        Core.VirtualLive.PerformerModel.SetSpeed(/* … */);
        if (x21 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.eulerAngles;
        MCTimeline.CharacterRotateBehaviour.GetRotationKey(/* … */);
        Core.VirtualLive.PerformerModel.ChangeFootMotion(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B11:
        UnresolvedCall();
    }

    public VirtualLivePerformerBundleBuildData get_BuiledData()
    {
        return Result();
    }

    public PerformerModel get_Character()
    {
        return Result();
    }

    public string get_Direction()
    {
        return Result();
    }

    public Vector3 get_DirectionPos()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public void set_BuiledData(VirtualLivePerformerBundleBuildData value)
    {
        TailCall(Unresolved);
    }

    public void set_Character(PerformerModel value)
    {
        TailCall(Unresolved);
    }

    public void set_Direction(string value)
    {
        TailCall(Unresolved);
    }

    public void set_DirectionPos(Vector3 value)
    {
        return;
    }

    public void set_Duration(float value)
    {
        return;
    }

    public void set_Offset(float value)
    {
        return;
    }

}
