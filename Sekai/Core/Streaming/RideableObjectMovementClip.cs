// Sekai.Core.Streaming.RideableObjectMovementClip
namespace Sekai.Core.Streaming;

class RideableObjectMovementClip
{
    public RideableObjectMovementClip()
    {
        UnityEngine.AnimationCurve.EaseInOut(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Playables.Playable.Create);
    }

    public float EvaluateDistance(CinemachinePathBase path, float normalizedTime)
    {
        if (x1 == 0) goto B20;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w21 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        goto B16;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1

    B16:
        Cinemachine.CinemachinePathBase.FromPathNativeUnits(/* … */);
        // cmp w21, w8
        if (ArmCondition.EQ) goto B19;
        Cinemachine.CinemachinePathBase.FromPathNativeUnits(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnityEngine.AnimationCurve.Linear(/* … */);
        TailCall(Unresolved);
    }

    private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public AnimationCurve get_EasingCurve()
    {
        return Result();
    }

    public int get_FromWaypointIndex()
    {
        return Result();
    }

    public string get_PathId()
    {
        return Result();
    }

    public int get_ToWaypointIndex()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
