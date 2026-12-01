// Sekai.LivePerformance.ActivationTrackBindSetup
namespace Sekai.LivePerformance;

class ActivationTrackBindSetup
{
    public ActivationTrackBindSetup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindTimeline(StreamingLivePerformanceController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B18;
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.LivePerformance.ActivationTrackBindSetup.SetupRuntime);
    }

    private void SetupRuntime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        if (x20 == 0) goto B16;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B40;
        // cmp w11, w10
        if (ArmCondition.LO) goto B40;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B41;

    B40:
        return;

    B41:
        TailCall(Sekai.LivePerformance.ActivationTrackBindSetup.BindTimeline);

    B16:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.LivePerformance.ActivationTrackBindSetup.SetupRuntime);
    }

}
