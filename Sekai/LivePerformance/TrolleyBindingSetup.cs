// Sekai.LivePerformance.TrolleyBindingSetup
namespace Sekai.LivePerformance;

class TrolleyBindingSetup
{
    static TrolleyBindingSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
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

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TrolleyBindingSetup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CinemachineDollyCartTrackSetup(CinemachineDollyCartTrack cinemachineDollyCartTrack)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B103;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B103;

    B6:
        if (x20 == 0) goto B73;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B106;

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B106;

    B11:
        if (x0 == 0) goto B66;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B106:
        LivePerformance.CinemachineDollyCartTrack.SetDollyCart(/* … */);

    B14:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B73;
        if (x9 == 0) goto B108;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B108:
        UnresolvedCall();
        goto B109;

    B20:

    B109:
        CallIndirect(x9);
        goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B68;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B94;
        if (x20 == 0) goto B69;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (x0 == 0) goto B70;
        if (x8 == 0) goto B41;
        // cmp w12, w11
        if (ArmCondition.HS) goto B43;

    B41:
        if (w8 != 0) goto B45;
        goto B44;

    B43:
        // cmp x10, x9
        if (w8 != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x20 == 0) goto B71;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Object.name;
        goto B50;

    B49:

    B50:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Object.name;
        goto B54;

    B53:

    B54:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        UnresolvedCall();
        goto B23;

    B56:
        if (x0 == 0) goto B58;
        _ = UnityEngine.Object.name;
        goto B59;

    B58:

    B59:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        UnresolvedCall();
        goto B23;

    B61:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Object.name;
        goto B64;

    B63:

    B64:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        UnresolvedCall();
        goto B23;

    B66:
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B106;
        goto B14;

    B68:
        UnresolvedCall();
        goto B72;

    B69:
        UnresolvedCall();
        goto B72;

    B70:
        UnresolvedCall();
        goto B72;

    B71:
        UnresolvedCall();

    B72:

    B73:
        UnresolvedCall();
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();

    B94:
        if (x19 == 0) goto B102;
        if (x9 == 0) goto B99;

    B97:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B100;
        if (ArmCondition.NE) goto B97;

    B99:
        UnresolvedCall();
        goto B101;

    B100:

    B101:
        CallIndirect(x8);

    B102:
        if (x0 != 0) goto B112;

    B103:
        return;

    B112:
        UnresolvedCall();

    B113:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.LivePerformance.TrolleyBindingSetup.SetupRuntime);
    }

    private void OnDestroy()
    {
        return;
    }

    private void OnDisable()
    {
        return;
    }

    private void ParentFollowTrackSetup(ParentFollowerTrack parentFollowerTrack)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B57;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B6:
        if (x20 == 0) goto B64;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B64;
        if (x9 == 0) goto B86;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B10;

    B86:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B15;
        goto B58;

    B88:
        CallIndirect(x9);
        if (x0 == 0) goto B58;

    B15:
        goto B17;

    B16:
        if (x20 == 0) goto B58;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B59;
        if (x20 == 0) goto B61;
        if (x8 == 0) goto B37;
        // cmp w12, w10
        if (ArmCondition.HS) goto B38;
        // cmp w12, w10
        if (ArmCondition.LO) goto B39;

    B36:
        // cmp x10, x9
        goto B40;

    B37:
        goto B40;

    B38:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B36;

    B39:

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B62;
        UnresolvedCall();
        goto B16;

    B48:
        if (x20 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x19 != 0) goto B65;

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        UnresolvedCall();
        goto B63;

    B60:
        UnresolvedCall();
        goto B63;

    B61:
        UnresolvedCall();
        goto B63;

    B62:
        UnresolvedCall();

    B63:

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B49;
        goto B56;

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupRuntime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = LivePerformance.TrolleyBindingSetup.StreamingLiveController;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B66;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = LivePerformance.TrolleyBindingSetup.StreamingLiveController;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;

    B6:
        if (x20 == 0) goto B67;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B66;
        // cmp w11, w10
        if (ArmCondition.LO) goto B66;
        // cmp x9, x8
        if (ArmCondition.NE) goto B66;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        LivePerformance.TrolleyBindingSetup.ParentFollowTrackSetup(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        LivePerformance.TrolleyBindingSetup.ParentFollowTrackSetup(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        LivePerformance.TrolleyBindingSetup.ParentFollowTrackSetup(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        LivePerformance.TrolleyBindingSetup.ParentFollowTrackSetup(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        LivePerformance.TrolleyBindingSetup.ParentFollowTrackSetup(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        LivePerformance.TrolleyBindingSetup.CinemachineDollyCartTrackSetup(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        LivePerformance.TrolleyBindingSetup.CinemachineDollyCartTrackSetup(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Core.Streaming.StreamingLivePerformanceController.GetTimelineTrack<object>(/* … */);
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);

    B66:
        return;

    B67:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.LivePerformance.TrolleyBindingSetup.SetupRuntime);
    }

    private StreamingLiveController get_StreamingLiveController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
