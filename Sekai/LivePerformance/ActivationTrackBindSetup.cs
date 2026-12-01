// Sekai.LivePerformance.ActivationTrackBindSetup
namespace Sekai.LivePerformance;

class ActivationTrackBindSetup
{
    public ActivationTrackBindSetup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x19 == 0) goto B25;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.LO) goto B23;
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B24;
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline(/* … */);
        goto B11;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.LivePerformance.ActivationTrackBindSetup.SetupRuntime);
    }

}
