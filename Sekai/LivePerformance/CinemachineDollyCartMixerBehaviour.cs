// Sekai.LivePerformance.CinemachineDollyCartMixerBehaviour
namespace Sekai.LivePerformance;

class CinemachineDollyCartMixerBehaviour
{
    public CinemachineDollyCartMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public float EaseInOutSine(float value)
    {
        UnresolvedCall();
        return Result();
    }

    public float NormalizeToRange(float value, float begin, float end)
    {
        return Result();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B43;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B34;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B7:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B15;
        if (x23 == 0) goto B43;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);

    B13:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.GE) goto B19;
        goto B22;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B33;

    B18:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B22;

    B19:

    B20:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x24 == 0) goto B43;
        UnresolvedCall();
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w23, w0
        if (ArmCondition.LT) goto B20;

    B22:
        System.Linq.Enumerable.Max(/* … */);
        if (x23 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x8 == 0) goto B43;
        // cmp w0, w9
        if (ArmCondition.HS) goto B44;
        if (x23 == 0) goto B43;
        if (x8 == 0) goto B28;
        // cmp w12, w11
        if (ArmCondition.HS) goto B35;

    B28:
        if (w8 == 0) goto B36;

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B37;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:

    B33:
        UnityEngine.Debug.LogError(/* … */);

    B34:
        return;

    B35:
        // cmp x10, x9
        if (w8 != 0) goto B29;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B30;

    B37:
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d8, d9
        if (ArmCondition.HI) goto B34;
        if (x22 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();

    B41:
        if (x19 == 0) goto B43;
        UnresolvedCall();
        goto B34;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public void SetCinemachineDollyCartTrack(CinemachineDollyCartTrack cinemachineDollyCartTrack)
    {
        TailCall(Unresolved);
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

}
