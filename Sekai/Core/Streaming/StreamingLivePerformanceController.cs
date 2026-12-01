// Sekai.Core.Streaming.StreamingLivePerformanceController
namespace Sekai.Core.Streaming;

class StreamingLivePerformanceController
{
    public StreamingLivePerformanceController()
    {
        TailCall(System.Object..ctor);
    }

    public bool BindMotionTimeline(GameObject model, string key, PlayableDirector playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B63;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B63;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B82;

    B79:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B15:
        if (x22 == 0) goto B63;
        CallIndirect(x9);
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B81;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B81:
        UnresolvedCall();
        goto B83;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B79;

    B82:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B46:
        goto B86;

    B22:

    B83:
        CallIndirect(x9);

    B24:
        if (x22 == 0) goto B60;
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
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x22 == 0) goto B61;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x9);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B24;
        // cmp x9, x8
        goto B24;

    B49:
        if (x20 == 0) goto B57;

    B50:
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);

    B57:
        if (x19 != 0) goto B64;

    B86:
        return Result();

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B50;
        goto B57;

    B89:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool BindShortTimeline(GameObject model, string key)
    {
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.BindTimeline);
    }

    bool Sekai_Core_Streaming_StreamingLivePerformanceController__BindShortTimeline_object_ (Sekai_Core_Streaming_StreamingLivePerformanceController_o* __this, Il2CppObject* model, System_String_o* key, const MethodInfo_46F5178* method) // Native signature
    {
        if (x8 == 0) goto B11;
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>);

    B11:
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>);
    }

    public void BindShortTimelineCriTracks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>);
    }

    public bool BindTimeline(GameObject model, string key, PlayableDirector playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B59;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B59;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B12:
        if (x22 == 0) goto B59;
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B75;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B16;

    B75:
        UnresolvedCall();
        goto B76;

    B19:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B21:
        goto B55;

    B22:

    B76:
        CallIndirect(x9);

    B24:

    B25:
        if (x22 == 0) goto B56;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B57;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x9);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B24;

    B46:
        if (x20 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x19 != 0) goto B60;

    B55:
        return Result();

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    bool Sekai_Core_Streaming_StreamingLivePerformanceController__BindTimeline_object_ (Sekai_Core_Streaming_StreamingLivePerformanceController_o* __this, Il2CppObject* model, System_String_o* key, UnityEngine_Playables_PlayableDirector_o* playable, const MethodInfo_46F51CC* method) // Native signature
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B59;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B59;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B12:
        if (x22 == 0) goto B59;
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B75;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B16;

    B75:
        UnresolvedCall();
        goto B76;

    B19:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B21:
        goto B55;

    B22:

    B76:
        CallIndirect(x9);

    B24:

    B25:
        if (x22 == 0) goto B56;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B57;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x9);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B24;

    B46:
        if (x20 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x19 != 0) goto B60;

    B55:
        return Result();

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void BindTimelineInternal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>);
    }

    public void DestroyEffectTrackObjects(TimelineAsset timeline)
    {
        // Generated implementations: 1, 132 bytes total.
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
        if (x19 == 0) goto B63;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B78;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B17;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B22;
        goto B58;

    B80:
        CallIndirect(x9);
        if (x0 == 0) goto B58;

    B22:
        goto B24;

    B23:
        if (x19 == 0) goto B58;

    B24:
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
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x19 == 0) goto B60;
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
        if (x0 == 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;
        if (w8 != 0) goto B45;
        goto B44;

    B43:
        // cmp x9, x8
        if (w8 != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if (x19 == 0) goto B61;
        LivePerformance.EffectTrack.DestroyEffects(/* … */);
        goto B23;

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
        if (x19 != 0) goto B64;

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B49;
        goto B56;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DestroyScreenChangeEffectTrackObjects(TimelineAsset timeline)
    {
        // Generated implementations: 1, 132 bytes total.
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
        if (x19 == 0) goto B63;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B78;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B17;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B22;
        goto B58;

    B80:
        CallIndirect(x9);
        if (x0 == 0) goto B58;

    B22:
        goto B24;

    B23:
        if (x19 == 0) goto B58;

    B24:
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
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x19 == 0) goto B60;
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
        if (x0 == 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;
        if (w8 != 0) goto B45;
        goto B44;

    B43:
        // cmp x9, x8
        if (w8 != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if (x19 == 0) goto B61;
        LivePerformance.ScreenChangeEffectTrack.DestroyAllEffects(/* … */);
        goto B23;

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
        if (x19 != 0) goto B64;

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B49;
        goto B56;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private SekaiManaClip GetFirstSekaiManaClip(IEnumerable<TimelineClip> clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B39;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B11:
        goto B13;

    B12:
        if (x20 == 0) goto B36;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x20 == 0) goto B34;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B35;
        if (x24 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        // fcmp d8, d0
        if (ArmCondition.LE) goto B12;
        if (x20 != 0) goto B11;
        goto B37;

    B34:
        UnresolvedCall();
        goto B38;

    B35:
        UnresolvedCall();
        goto B38;

    B36:

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();

    B40:
        goto B37;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();

    B48:
        if (x20 == 0) goto B56;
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
        if (x0 != 0) goto B62;
        return Result();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public T GetTimelineTrack<T>(string key)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B83;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B62;

    B83:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;

    B7:
        if (x0 == 0) goto B66;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B89;

    B84:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;

    B85:
        if (x21 == 0) goto B66;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B87;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B90;
        if (ArmCondition.NE) goto B19;

    B87:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B24;
        goto B63;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B84;

    B89:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B85;

    B62:
        return Result();

    B90:
        CallIndirect(x9);
        if (x0 == 0) goto B63;

    B24:
        goto B26;

    B25:
        if (x21 == 0) goto B63;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if (x21 == 0) goto B64;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x21 == 0) goto B65;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x20 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        if (x20 != 0) goto B54;
        goto B61;

    B53:
        if (x20 == 0) goto B61;

    B54:
        if (x9 == 0) goto B92;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B56;

    B92:
        UnresolvedCall();
        goto B94;

    B93:

    B94:
        CallIndirect(x8);

    B61:
        if (x19 != 0) goto B67;
        return Result();

    B63:
        UnresolvedCall();
        goto B69;

    B64:
        UnresolvedCall();
        goto B69;

    B65:
        UnresolvedCall();
        goto B69;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B69:
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B54;
        goto B61;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsPlayState(PlayState state)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, w19
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsPlayingMCTimeline(PlayState state)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, w19
        return Result();

    B8:
        UnresolvedCall();
    }

    public TimelineAsset LoadShortTimeline(string performanceAssetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetStreamingLiveShortTimelineName(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.AssetBundleUtility.LoadAsset<object>);
    }

    public TimelineAsset LoadTimeline(string performanceAssetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Streaming.StreamingLivePerformanceController.UnBindMovieMaterial(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.DisposeImmediate(/* … */);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetStreamingLiveTimelineName(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public void McTimelinePause()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.Pause);

    B5:
        UnresolvedCall();
    }

    public void McTimelineResume()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.Resume);

    B5:
        UnresolvedCall();
    }

    public void McTimelineSeek(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B53;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B3;
        // cmp w11, w10
        if (ArmCondition.LO) goto B3;
        // cmp x9, x8
        if (ArmCondition.NE) goto B3;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B53;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B50;

    B19:
        CallIndirect(x9);
        if (x0 == 0) goto B50;

    B20:
        goto B22;

    B21:
        if (x20 == 0) goto B50;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B21;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        LivePerformance.SekaiManaTrack.RequestSeekReset(/* … */);
        goto B21;

    B40:
        if (x21 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x20 != 0) goto B54;

    B3:
        if (x0 == 0) goto B53;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        return;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B41;
        goto B48;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void McTimelineStop()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.Stop);

    B5:
        UnresolvedCall();
    }

    public void MuteTracks<T>(bool mute)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B54;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B7:
        if (x0 == 0) goto B59;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B54;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B54;

    B15:
        if (x21 == 0) goto B59;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B24;
        goto B55;

    B23:
        CallIndirect(x9);
        if (x0 == 0) goto B55;

    B24:
        goto B26;

    B25:
        if (x21 == 0) goto B55;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x21 == 0) goto B56;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x21 == 0) goto B57;
        goto B25;

    B45:
        if (x20 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x19 != 0) goto B60;

    B54:
        return;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B46;
        goto B53;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnStop(PlayableDirector director)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        return;
    }

    public void Pause()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void PauseShortTimeline()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.Pause);

    B5:
        UnresolvedCall();
    }

    public void Play(float startTime, Action<PlayableDirector> stopCallBack, Action pauseCallBack, Action resumeCallBack)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.Streaming.StreamingLivePerformanceController.BindTimelineInternal(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Playables.PlayableDirector.Evaluate);

    B4:
        UnresolvedCall();
    }

    public void PlayShortTimeline(StreamingLiveController controller, ResourceManager resourceManager, bool loop, Action<StreamingJumpTimeBehaviour.EventData> onJumpBegin, Action onJumpEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        UnityEngine.Playables.PlayableDirector.set_extrapolationMode(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;

    B7:
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B28:
        return;

    B10:
        // cmp x9, x8
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B29:
        if (x24 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        Core.Streaming.StreamingLivePerformanceController.SetupEffectClip(/* … */);
        _ = UnityEngine.Component.transform;
        Core.Streaming.StreamingLivePerformanceController.SetupMeshClip(/* … */);
        if (x20 == 0) goto B23;
        Core.Streaming.StreamingLivePerformanceController.SetupJumpTimeClip(/* … */);
        Core.Streaming.StreamingLivePerformanceController.SetupActionTimeClip(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B25;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B25:
        UnresolvedCall();
        goto B26;

    B20:

    B26:
        CallIndirect(x9);
        Core.Streaming.StreamingLivePerformanceController.SetupShoutTimeClip(/* … */);
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.Playables.PlayableDirector.Evaluate);

    B23:
        UnresolvedCall();
    }

    public void PrepareMovieTimeline(TimelineAsset timelineAsset, MovieMaterialManager movieMaterialManager)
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

    B2:
        if (x20 == 0) goto B68;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B133;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B135;
        if (ArmCondition.NE) goto B6;

    B133:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B140;
        goto B66;

    B135:
        CallIndirect(x9);
        if (x0 == 0) goto B66;

    B140:
        goto B13;

    B141:
        if (w8 == 0) goto B171;

    B142:
        CP.LogUtility.LogError(/* … */);

    B12:
        if (x20 == 0) goto B66;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if (x20 == 0) goto B67;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        Core.Streaming.StreamingLivePerformanceController.GetFirstSekaiManaClip(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = UnityEngine.Object.name;
        if (x19 == 0) goto B69;
        Core.Streaming.MovieMaterialManager.GetBindMovieMaterialPlayer(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B71;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Core.Streaming.MovieMaterialManager.GetPath(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B149;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B165;
        if ((w8 & (1UL << 0)) == 0) goto B166;
        goto B167;

    B149:
        if (x21 == 0) goto B77;
        if (x8 == 0) goto B72;
        if (x9 == 0) goto B73;
        if (w10 == 0) goto B78;
        if (x9 == 0) goto B74;
        if (x0 == 0) goto B75;
        if (w8 == 0) goto B76;
        UnresolvedCall();
        if (x25 == 0) goto B79;
        CriWare.CriMana.Player.Stop(/* … */);
        CriWare.CriMana.Player.SetFile(/* … */);
        CriWare.CriMana.Player.Loop(/* … */);
        CriWare.CriMana.Player.SetSeekPosition(/* … */);
        CriWare.CriMana.Player.PrepareForRendering(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Core.Streaming.MovieMaterialManager.GetPath(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B172;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B156;
        UnresolvedCall();

    B156:
        if ((w8 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();

    B158:
        if (w8 != 0) goto B160;
        UnresolvedCall();

    B160:
        if ((w8 & (1UL << 0)) != 0) goto B162;
        UnresolvedCall();

    B162:
        if (w8 != 0) goto B164;
        UnresolvedCall();

    B164:
        CP.LogUtility.LogError(/* … */);
        goto B12;

    B165:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B167;

    B166:
        UnresolvedCall();

    B167:
        if (w8 != 0) goto B169;
        UnresolvedCall();

    B169:
        if ((w8 & (1UL << 0)) != 0) goto B141;
        UnresolvedCall();
        goto B141;

    B171:
        UnresolvedCall();
        goto B142;

    B172:
        if (x8 == 0) goto B84;
        if (x9 == 0) goto B80;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B81;
        if (x9 == 0) goto B85;
        if (x0 == 0) goto B82;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B86;
        UnresolvedCall();
        if (x21 == 0) goto B83;
        CriWare.CriMana.Player.Stop(/* … */);
        CriWare.CriMana.Player.SetFile(/* … */);
        CriWare.CriMana.Player.Loop(/* … */);
        CriWare.CriMana.Player.SetSeekPosition(/* … */);
        CriWare.CriMana.Player.PrepareForRendering(/* … */);
        goto B12;

    B56:
        if (x20 == 0) goto B64;

    B57:
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);

    B64:
        if (x19 != 0) goto B70;
        return;

    B66:
        UnresolvedCall();
        goto B87;

    B67:
        UnresolvedCall();
        goto B87;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B87;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B87;

    B72:
        UnresolvedCall();
        goto B87;

    B73:
        UnresolvedCall();
        goto B87;

    B74:
        UnresolvedCall();
        goto B87;

    B75:
        UnresolvedCall();
        goto B87;

    B76:
        UnresolvedCall();
        goto B87;

    B77:
        UnresolvedCall();
        goto B87;

    B78:
        UnresolvedCall();
        goto B87;

    B79:
        UnresolvedCall();
        goto B87;

    B80:
        UnresolvedCall();
        goto B87;

    B81:
        UnresolvedCall();
        goto B87;

    B82:
        UnresolvedCall();
        goto B87;

    B83:
        UnresolvedCall();
        goto B87;

    B84:
        UnresolvedCall();
        goto B87;

    B85:
        UnresolvedCall();
        goto B87;

    B86:
        UnresolvedCall();

    B87:
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;

    B136:
        // cmp w1, #1
        if (ArmCondition.NE) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B57;
        goto B64;

    B138:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B5:
        Core.Streaming.StreamingLivePerformanceController.DestroyEffectTrackObjects(/* … */);
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.DestroyScreenChangeEffectTrackObjects);

    B6:
        // cmp x9, x8
        Core.Streaming.StreamingLivePerformanceController.DestroyEffectTrackObjects(/* … */);
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.DestroyScreenChangeEffectTrackObjects);

    B7:
        UnresolvedCall();
    }

    public void Resume()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Playables.PlayableDirector.Resume(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Seek(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B53;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B3;
        // cmp w11, w10
        if (ArmCondition.LO) goto B3;
        // cmp x9, x8
        if (ArmCondition.NE) goto B3;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B53;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B50;

    B19:
        CallIndirect(x9);
        if (x0 == 0) goto B50;

    B20:
        goto B22;

    B21:
        if (x20 == 0) goto B50;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B21;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        LivePerformance.SekaiManaTrack.RequestSeekReset(/* … */);
        goto B21;

    B40:
        if (x21 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x20 != 0) goto B54;

    B3:
        if (x0 == 0) goto B53;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        return;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B41;
        goto B48;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAtomResolver(IAtomResolver atomResolver, string key)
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
        if (x20 == 0) goto B59;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B56;

    B9:
        // cmp x9, x8
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B56;

    B11:
        if (x21 == 0) goto B59;
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B81;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B15;

    B81:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B57;

    B83:
        CallIndirect(x9);
        if (x0 == 0) goto B57;

    B20:
        goto B22;

    B21:
        if (x21 == 0) goto B57;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x21 == 0) goto B58;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x9);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B21;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x0 == 0) goto B60;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B61;
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        LivePerformance.SekaiAtomTrack.SetResolver(/* … */);
        goto B21;

    B47:
        if (x20 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x19 != 0) goto B63;

    B56:
        return;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B48;
        goto B55;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetManaResolver(IManaResolver manaResolver, PlayableDirector playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B68;

    B5:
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

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B68;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B64;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B15:
        if (x20 == 0) goto B68;
        CallIndirect(x9);
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B90;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B19;

    B90:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B24;
        goto B65;

    B92:
        CallIndirect(x9);
        if (x0 == 0) goto B65;

    B24:
        goto B26;

    B25:
        if (x20 == 0) goto B65;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x20 == 0) goto B67;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x9);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x0 == 0) goto B66;
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B70;
        // cmp w10, w9
        if (ArmCondition.LO) goto B69;
        // cmp x8, x1
        if (ArmCondition.NE) goto B69;
        LivePerformance.SekaiManaTrack.SetResolver(/* … */);
        goto B25;

    B55:
        if (x20 == 0) goto B63;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);

    B63:
        if (x19 != 0) goto B72;

    B64:
        return;

    B65:
        UnresolvedCall();
        goto B71;

    B66:
        UnresolvedCall();
        goto B71;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B56;
        goto B63;

    B95:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetManaResolverShort(IManaResolver manaResolver)
    {
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.SetManaResolver);
    }

    public void SetShortTimeline(TimelineAsset timelineAsset)
    {
        Core.Streaming.StreamingLivePerformanceController.UnBindMovieMaterial(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Playables.PlayableDirector.set_playableAsset);

    B2:
        UnresolvedCall();
    }

    public void SetUpManaMaterial(PlayableDirector playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x19 != 0) goto B8;
        goto B68;

    B5:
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

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x19 == 0) goto B68;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B64;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B15:
        if (x19 == 0) goto B68;
        CallIndirect(x9);
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B88;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B90;
        if (ArmCondition.NE) goto B19;

    B88:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B24;
        goto B65;

    B90:
        CallIndirect(x9);
        if (x0 == 0) goto B65;

    B24:
        goto B26;

    B25:
        if (x19 == 0) goto B65;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x19 == 0) goto B67;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x9);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x0 == 0) goto B66;
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B70;
        // cmp w10, w9
        if (ArmCondition.LO) goto B69;
        // cmp x8, x1
        if (ArmCondition.NE) goto B69;
        LivePerformance.SekaiManaTrack.SetUpManaMaterial(/* … */);
        goto B25;

    B55:
        if (x20 == 0) goto B63;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);

    B63:
        if (x19 != 0) goto B72;

    B64:
        return;

    B65:
        UnresolvedCall();
        goto B71;

    B66:
        UnresolvedCall();
        goto B71;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B56;
        goto B63;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(Transform parent, DirectorUpdateMode directorUpdateMode)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B49;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Transform.SetParent(/* … */);

    B50:
        if (w9 == 0) goto B56;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;

    B52:
        if (w9 == 0) goto B58;

    B53:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B33;

    B54:
        if (w9 == 0) goto B60;

    B55:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B38;

    B15:
        if (w8 == 0) goto B42;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B43;

    B17:
        if (w8 == 0) goto B47;

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B48;

    B19:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B49;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.Playables.PlayableDirector.set_extrapolationMode(/* … */);
        if (x0 == 0) goto B49;
        TailCall(UnityEngine.Playables.PlayableDirector.set_timeUpdateMode);

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B52;

    B26:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B49;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Transform.SetParent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B49;
        UnityEngine.Playables.PlayableDirector.add_stopped(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.Playables.PlayableDirector.set_timeUpdateMode(/* … */);
        if (w9 != 0) goto B53;

    B58:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B54;

    B33:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B49;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Transform.SetParent(/* … */);
        if (w9 != 0) goto B55;

    B60:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B38:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B49;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B16;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B43:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B49;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B18;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B48:
        return;

    B49:
        UnresolvedCall();
    }

    public void SetupActionTimeClip(TimelineAsset timeline)
    {
        // Generated implementations: 4, 284 bytes total.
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
        if (x19 == 0) goto B15;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B167;
        if (x1 == 0) goto B168;

    B164:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B165:
        if (x9 == 0) goto B166;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B166:
        UnresolvedCall();
        goto B170;

    B167:
        UnresolvedCall();
        if (x1 != 0) goto B164;

    B168:
        if (w9 != 0) goto B169;
        UnresolvedCall();

    B169:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B165;

    B15:
        UnresolvedCall();

    B16:

    B170:
        CallIndirect(x9);

    B18:
        if (x19 == 0) goto B128;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B151;
        if (x19 == 0) goto B130;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B129;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B38;
        if (x20 != 0) goto B172;
        goto B39;

    B38:
        UnresolvedCall();
        if (x20 != 0) goto B172;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B172:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B132;
        if (x9 == 0) goto B173;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B173:
        UnresolvedCall();
        goto B174;

    B48:

    B174:
        CallIndirect(x9);
        goto B51;

    B50:
        LivePerformance.ActionTimeBehaviour.Setup(/* … */);

    B51:
        if (x19 == 0) goto B109;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B96;
        if (x19 == 0) goto B110;
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);
        if (x0 == 0) goto B111;
        if (x8 == 0) goto B108;
        // cmp w12, w11
        if (ArmCondition.LO) goto B108;
        // cmp x10, x9
        if (ArmCondition.NE) goto B108;
        if (x19 == 0) goto B76;
        if (w8 == 0) goto B79;
        if (x20 == 0) goto B80;

    B73:
        if (w8 == 0) goto B83;

    B74:
        if (x21 != 0) goto B50;
        goto B84;

    B76:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B87;
        if ((w8 & (1UL << 0)) == 0) goto B88;
        goto B89;

    B79:
        UnresolvedCall();
        if (x20 != 0) goto B73;

    B80:
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B74;

    B83:
        UnresolvedCall();
        if (x21 != 0) goto B50;

    B84:
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B50;

    B87:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B89;

    B88:
        UnresolvedCall();

    B89:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        CP.LogUtility.LogError(/* … */);
        goto B51;

    B96:
        if (x19 == 0) goto B104;

    B97:
        if (x9 == 0) goto B101;

    B99:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B99;

    B101:
        UnresolvedCall();
        goto B103;

    B102:

    B103:
        CallIndirect(x8);

    B104:
        if (x0 != 0) goto B131;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B18;
        if (w20 == 0) goto B18;
        goto B151;

    B108:
        UnresolvedCall();
        goto B133;

    B109:
        UnresolvedCall();
        goto B133;

    B110:
        UnresolvedCall();
        goto B133;

    B111:
        UnresolvedCall();
        goto B133;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;

    B125:
        // cmp w19, #1
        if (ArmCondition.NE) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B97;
        goto B104;

    B128:
        UnresolvedCall();
        goto B133;

    B129:
        UnresolvedCall();
        goto B133;

    B130:
        UnresolvedCall();
        goto B133;

    B131:
        UnresolvedCall();
        goto B133;

    B132:
        UnresolvedCall();

    B133:

    B134:
        UnresolvedCall();
        goto B149;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;

    B148:

    B149:
        // cmp w19, #1
        if (ArmCondition.NE) goto B162;
        UnresolvedCall();
        UnresolvedCall();

    B151:
        if (x19 == 0) goto B159;
        if (x9 == 0) goto B156;

    B154:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B157;
        if (ArmCondition.NE) goto B154;

    B156:
        UnresolvedCall();
        goto B158;

    B157:

    B158:
        CallIndirect(x8);

    B159:
        if (x0 != 0) goto B161;
        return;

    B161:
        UnresolvedCall();

    B162:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupEffectClip(Transform stageParent, CharacterManager characterManager, TimelineAsset timeline)
    {
        // Generated implementations: 2, 276 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B15;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B163;
        if (x21 == 0) goto B164;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B161:
        if (x9 == 0) goto B162;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B162:
        UnresolvedCall();
        goto B167;

    B163:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B164:
        if (w9 != 0) goto B166;
        UnresolvedCall();

    B166:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B161;

    B15:
        UnresolvedCall();

    B16:

    B167:
        CallIndirect(x9);

    B18:
        if (x21 == 0) goto B124;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B148;
        if (x21 == 0) goto B126;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B125;
        _ = UnityEngine.Timeline.TrackAsset.mutedInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B38;
        if (x22 != 0) goto B168;
        goto B39;

    B38:
        UnresolvedCall();
        if (x22 != 0) goto B168;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B168:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B128;
        if (x9 == 0) goto B169;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B169:
        UnresolvedCall();
        goto B170;

    B48:

    B170:
        CallIndirect(x9);
        if (x0 != 0) goto B53;

    B50:
        UnresolvedCall();
        goto B129;

    B51:
        LivePerformance.EffectBehaviour.SetParent(/* … */);

    B52:
        if (x21 == 0) goto B50;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B90;
        if (x21 == 0) goto B104;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        if (x0 == 0) goto B103;
        if (x8 == 0) goto B102;
        // cmp w12, w11
        if (ArmCondition.LO) goto B102;
        // cmp x10, x9
        if (ArmCondition.NE) goto B102;
        if (x21 == 0) goto B78;
        if (x19 == 0) goto B105;
        Core.Streaming.CharacterManager.GetCharacter(/* … */);
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x22 == 0) goto B106;
        LivePerformance.EffectBehaviour.SetParent(/* … */);
        goto B52;

    B78:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B81;
        if ((w8 & (1UL << 0)) == 0) goto B82;
        goto B83;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B83;

    B82:
        UnresolvedCall();

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        CP.LogUtility.LogError(/* … */);
        goto B52;

    B90:
        if (x22 == 0) goto B98;

    B91:
        if (x9 == 0) goto B95;

    B93:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B93;

    B95:
        UnresolvedCall();
        goto B97;

    B96:

    B97:
        CallIndirect(x8);

    B98:
        if (x21 != 0) goto B127;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B18;
        if (w23 == 0) goto B18;
        goto B148;

    B102:
        UnresolvedCall();
        goto B129;

    B103:
        UnresolvedCall();
        goto B129;

    B104:
        UnresolvedCall();
        goto B129;

    B105:
        UnresolvedCall();
        goto B129;

    B106:
        UnresolvedCall();
        goto B129;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;

    B121:
        // cmp w21, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B91;
        goto B98;

    B124:
        UnresolvedCall();
        goto B129;

    B125:
        UnresolvedCall();
        goto B129;

    B126:
        UnresolvedCall();
        goto B129;

    B127:
        UnresolvedCall();
        goto B129;

    B128:
        UnresolvedCall();

    B129:

    B130:
        UnresolvedCall();
        goto B146;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;

    B145:

    B146:
        // cmp w21, #1
        if (ArmCondition.NE) goto B159;
        UnresolvedCall();
        UnresolvedCall();

    B148:
        if (x19 == 0) goto B156;
        if (x9 == 0) goto B153;

    B151:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B154;
        if (ArmCondition.NE) goto B151;

    B153:
        UnresolvedCall();
        goto B155;

    B154:

    B155:
        CallIndirect(x8);

    B156:
        if (x0 != 0) goto B158;
        return;

    B158:
        UnresolvedCall();

    B159:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupJumpTimeClip(ScreenLayerVirtualLiveFrontView frontView, Action<StreamingJumpTimeBehaviour.EventData> onJumpBegin, Action onJumpEnd, TimelineAsset timeline)
    {
        // Generated implementations: 4, 560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B177;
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

    B177:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B181;
        if (x20 == 0) goto B168;

    B180:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B165:
        if (x9 == 0) goto B166;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B166:
        UnresolvedCall();
        goto B184;

    B181:
        UnresolvedCall();
        if (x20 != 0) goto B180;

    B168:
        if (w9 != 0) goto B183;
        UnresolvedCall();

    B183:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B165;

    B15:
        UnresolvedCall();

    B16:

    B184:
        CallIndirect(x9);

    B185:
        if (x20 == 0) goto B128;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B151;
        if (x20 == 0) goto B130;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B129;
        if ((w8 & (1UL << 0)) != 0) goto B185;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B83;
        if (x21 != 0) goto B172;
        goto B39;

    B83:
        UnresolvedCall();
        if (x21 != 0) goto B172;

    B39:
        if (w9 != 0) goto B188;
        UnresolvedCall();

    B188:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B172:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B132;
        if (x9 == 0) goto B173;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B173:
        UnresolvedCall();
        goto B174;

    B48:

    B174:
        CallIndirect(x9);
        goto B191;

    B189:
        if (w8 == 0) goto B201;

    B190:
        CP.LogUtility.LogError(/* … */);

    B191:
        if (x20 == 0) goto B109;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B202;
        if (x20 == 0) goto B110;
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);
        if (x0 == 0) goto B111;
        if (x8 == 0) goto B108;
        // cmp w12, w11
        if (ArmCondition.LO) goto B108;
        // cmp x10, x9
        if (ArmCondition.NE) goto B108;
        if (x20 == 0) goto B199;
        if (x21 != 0) goto B196;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B196:
        if (x22 != 0) goto B198;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B198:
        UnresolvedCall();
        UnresolvedCall();
        goto B191;

    B199:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B87;
        if ((w8 & (1UL << 0)) == 0) goto B88;
        goto B89;

    B87:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B89;

    B88:
        UnresolvedCall();

    B89:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        if ((w8 & (1UL << 0)) != 0) goto B189;
        UnresolvedCall();
        goto B189;

    B201:
        UnresolvedCall();
        goto B190;

    B202:
        if (x21 == 0) goto B203;

    B97:
        if (x9 == 0) goto B101;

    B99:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B99;

    B101:
        UnresolvedCall();
        goto B103;

    B102:

    B103:
        CallIndirect(x8);

    B203:
        if (x20 != 0) goto B208;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B185;
        if (w22 == 0) goto B185;
        goto B151;

    B108:
        UnresolvedCall();
        goto B133;

    B109:
        UnresolvedCall();
        goto B133;

    B110:
        UnresolvedCall();
        goto B133;

    B111:
        UnresolvedCall();
        goto B133;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;

    B206:
        // cmp w20, #1
        if (ArmCondition.NE) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B97;
        goto B203;

    B128:
        UnresolvedCall();
        goto B133;

    B129:
        UnresolvedCall();
        goto B133;

    B130:
        UnresolvedCall();
        goto B133;

    B208:
        UnresolvedCall();
        goto B133;

    B132:
        UnresolvedCall();

    B133:

    B134:
        UnresolvedCall();
        goto B209;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;

    B148:

    B209:
        // cmp w20, #1
        if (ArmCondition.NE) goto B162;
        UnresolvedCall();
        UnresolvedCall();

    B151:
        if (x19 == 0) goto B159;
        if (x9 == 0) goto B156;

    B154:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B157;
        if (ArmCondition.NE) goto B154;

    B156:
        UnresolvedCall();
        goto B158;

    B157:

    B158:
        CallIndirect(x8);

    B159:
        if (x0 != 0) goto B161;
        return;

    B161:
        UnresolvedCall();

    B162:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupMeshClip(Transform stageParent, CharacterManager characterManager, TimelineAsset timeline)
    {
        // Generated implementations: 2, 276 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B15;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B178;
        if (x1 == 0) goto B179;

    B175:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B176:
        if (x9 == 0) goto B177;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B177:
        UnresolvedCall();
        goto B181;

    B178:
        UnresolvedCall();
        if (x1 != 0) goto B175;

    B179:
        if (w9 != 0) goto B180;
        UnresolvedCall();

    B180:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B176;

    B15:
        UnresolvedCall();

    B16:

    B181:
        CallIndirect(x9);

    B18:
        if (x22 == 0) goto B139;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B162;
        if (x22 == 0) goto B141;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B140;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B38;
        if (x23 != 0) goto B183;
        goto B39;

    B38:
        UnresolvedCall();
        if (x23 != 0) goto B183;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B183:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B198;
        if (x9 == 0) goto B184;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B184:
        UnresolvedCall();
        goto B185;

    B48:

    B185:
        CallIndirect(x9);
        if (x0 != 0) goto B54;

    B50:
        UnresolvedCall();
        goto B144;

    B186:
        LivePerformance.MeshBehaviour.SetTarget(/* … */);

    B53:
        if (x22 == 0) goto B50;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        if (x22 == 0) goto B113;
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);
        if (x0 == 0) goto B112;
        if (x8 == 0) goto B111;
        // cmp w12, w11
        if (ArmCondition.LO) goto B111;
        // cmp x10, x9
        if (ArmCondition.NE) goto B111;
        if (x22 == 0) goto B82;
        if (x19 == 0) goto B114;
        Core.Streaming.CharacterManager.GetCharacter(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B189;
        // cmp w8, #1
        if (ArmCondition.NE) goto B191;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (x23 == 0) goto B116;
        LivePerformance.MeshBehaviour.SetTarget(/* … */);
        goto B53;

    B82:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B88;
        if ((w8 & (1UL << 0)) == 0) goto B89;
        goto B90;

    B189:
        if ((w8 & (1UL << 0)) != 0) goto B186;
        UnresolvedCall();
        goto B186;

    B191:
        if (x23 == 0) goto B115;
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        LivePerformance.MeshBehaviour.SetTarget(/* … */);
        goto B53;

    B88:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B90;

    B89:
        UnresolvedCall();

    B90:
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        if ((w8 & (1UL << 0)) != 0) goto B194;
        UnresolvedCall();

    B194:
        if (w8 != 0) goto B196;
        UnresolvedCall();

    B196:
        CP.LogUtility.LogError(/* … */);
        goto B53;

    B99:
        if (x23 == 0) goto B107;

    B100:
        if (x9 == 0) goto B104;

    B102:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B102;

    B104:
        UnresolvedCall();
        goto B106;

    B105:

    B106:
        CallIndirect(x8);

    B107:
        if (x22 != 0) goto B197;
        // cmp w24, #3
        if (ArmCondition.EQ) goto B18;
        if (w24 == 0) goto B18;
        goto B162;

    B111:
        UnresolvedCall();
        goto B144;

    B112:
        UnresolvedCall();
        goto B144;

    B113:
        UnresolvedCall();
        goto B144;

    B114:
        UnresolvedCall();
        goto B144;

    B115:
        UnresolvedCall();
        goto B144;

    B116:
        UnresolvedCall();
        goto B144;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;

    B136:
        // cmp w22, #1
        if (ArmCondition.NE) goto B145;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B100;
        goto B107;

    B139:
        UnresolvedCall();
        goto B144;

    B140:
        UnresolvedCall();
        goto B144;

    B141:
        UnresolvedCall();
        goto B144;

    B197:
        UnresolvedCall();
        goto B144;

    B198:
        UnresolvedCall();

    B144:

    B145:
        UnresolvedCall();
        goto B160;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;
        goto B159;

    B159:

    B160:
        // cmp w22, #1
        if (ArmCondition.NE) goto B173;
        UnresolvedCall();
        UnresolvedCall();

    B162:
        if (x19 == 0) goto B170;
        if (x9 == 0) goto B167;

    B165:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B168;
        if (ArmCondition.NE) goto B165;

    B167:
        UnresolvedCall();
        goto B169;

    B168:

    B169:
        CallIndirect(x8);

    B170:
        if (x0 != 0) goto B172;
        return;

    B172:
        UnresolvedCall();

    B173:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupPenlightClip(MobAvatarManager mobAvatarManager, TimelineAsset timeline)
    {
        // Generated implementations: 3, 280 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B159;
        if (x1 == 0) goto B160;

    B156:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B157:
        if (x9 == 0) goto B158;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B158:
        UnresolvedCall();
        goto B162;

    B159:
        UnresolvedCall();
        if (x1 != 0) goto B156;

    B160:
        if (w9 != 0) goto B161;
        UnresolvedCall();

    B161:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B157;

    B15:
        UnresolvedCall();

    B16:

    B162:
        CallIndirect(x9);

    B18:
        if (x19 == 0) goto B120;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B143;
        if (x19 == 0) goto B122;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B121;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B38;
        if (x20 != 0) goto B164;
        goto B39;

    B38:
        UnresolvedCall();
        if (x20 != 0) goto B164;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B164:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B168;
        if (x9 == 0) goto B165;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B165:
        UnresolvedCall();
        goto B166;

    B48:

    B166:
        CallIndirect(x9);
        goto B51;

    B50:
        UnresolvedCall();

    B51:
        if (x19 == 0) goto B103;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B90;
        if (x19 == 0) goto B104;
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);
        if (x0 == 0) goto B105;
        if (x8 == 0) goto B102;
        // cmp w12, w11
        if (ArmCondition.LO) goto B102;
        // cmp x10, x9
        if (ArmCondition.NE) goto B102;
        if (x19 == 0) goto B74;
        if (w8 == 0) goto B77;
        if (x20 != 0) goto B50;
        goto B78;

    B74:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B81;
        if ((w8 & (1UL << 0)) == 0) goto B82;
        goto B83;

    B77:
        UnresolvedCall();
        if (x20 != 0) goto B50;

    B78:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B50;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B83;

    B82:
        UnresolvedCall();

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        CP.LogUtility.LogError(/* … */);
        goto B51;

    B90:
        if (x20 == 0) goto B98;

    B91:
        if (x9 == 0) goto B95;

    B93:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B93;

    B95:
        UnresolvedCall();
        goto B97;

    B96:

    B97:
        CallIndirect(x8);

    B98:
        if (x19 != 0) goto B167;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B18;
        if (w21 == 0) goto B18;
        goto B143;

    B102:
        UnresolvedCall();
        goto B125;

    B103:
        UnresolvedCall();
        goto B125;

    B104:
        UnresolvedCall();
        goto B125;

    B105:
        UnresolvedCall();
        goto B125;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;

    B117:
        // cmp w19, #1
        if (ArmCondition.NE) goto B126;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B91;
        goto B98;

    B120:
        UnresolvedCall();
        goto B125;

    B121:
        UnresolvedCall();
        goto B125;

    B122:
        UnresolvedCall();
        goto B125;

    B167:
        UnresolvedCall();
        goto B125;

    B168:
        UnresolvedCall();

    B125:

    B126:
        UnresolvedCall();
        goto B141;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;

    B140:

    B141:
        // cmp w19, #1
        if (ArmCondition.NE) goto B154;
        UnresolvedCall();
        UnresolvedCall();

    B143:
        if (x19 == 0) goto B151;
        if (x9 == 0) goto B148;

    B146:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B149;
        if (ArmCondition.NE) goto B146;

    B148:
        UnresolvedCall();
        goto B150;

    B149:

    B150:
        CallIndirect(x8);

    B151:
        if (x0 != 0) goto B153;
        return;

    B153:
        UnresolvedCall();

    B154:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupRenderGlobalScreenFadeClip(StageManager stageManager, PlayableDirector playable)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B91;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B91;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B78;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B78;

    B15:
        if (x20 == 0) goto B91;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w9 == 0) goto B87;
        if (x1 == 0) goto B88;

    B83:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;

    B84:
        if (x9 == 0) goto B85;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B26;

    B85:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B31;
        goto B56;

    B87:
        UnresolvedCall();
        if (x1 != 0) goto B83;

    B88:
        if (w10 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B84;

    B91:
        UnresolvedCall();

    B92:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B31:
        goto B33;

    B32:
        if (x20 == 0) goto B56;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if (x20 == 0) goto B57;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        // cmp w11, w10
        if (ArmCondition.HS) goto B51;

    B49:
        if (w8 != 0) goto B53;
        goto B52;

    B51:
        // cmp x9, x8
        if (w8 != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x20 == 0) goto B58;
        UnresolvedCall();
        goto B32;

    B56:
        UnresolvedCall();
        goto B93;

    B57:
        UnresolvedCall();
        goto B93;

    B58:
        UnresolvedCall();

    B93:
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();

    B69:
        if (x19 == 0) goto B77;
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        CallIndirect(x8);

    B77:
        if (x0 != 0) goto B79;

    B78:
        return;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupRenderGlobalScreenFadeClipShort(StageManager stageManager)
    {
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalScreenFadeClip);
    }

    public void SetupRenderGlobalSettingsClip(bool isIgnoreIntensity, PlayableDirector playable)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B92;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B92;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B66;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;

    B15:
        if (x20 == 0) goto B92;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w9 == 0) goto B88;
        if (x20 == 0) goto B89;

    B84:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B92;

    B85:
        if (x9 == 0) goto B86;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B26;

    B86:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B31;
        goto B67;

    B88:
        UnresolvedCall();
        if (x20 != 0) goto B84;

    B89:
        if (w10 != 0) goto B91;
        UnresolvedCall();

    B91:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B85;

    B92:
        UnresolvedCall();

    B93:
        CallIndirect(x9);
        if (x0 == 0) goto B67;

    B31:
        goto B34;

    B32:

    B33:
        if (x20 == 0) goto B67;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x20 == 0) goto B68;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        // cmp w11, w10
        if (ArmCondition.HS) goto B52;

    B50:
        if (w8 != 0) goto B54;
        goto B53;

    B52:
        // cmp x9, x8
        if (w8 != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x20 != 0) goto B32;
        UnresolvedCall();
        goto B69;

    B57:
        if (x20 == 0) goto B65;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);

    B65:
        if (x19 != 0) goto B71;

    B66:
        return;

    B67:
        UnresolvedCall();
        goto B69;

    B68:
        UnresolvedCall();

    B69:

    B71:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B58;
        goto B65;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupRenderGlobalSettingsClipShort(bool isIgnoreIntensity)
    {
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalSettingsClip);
    }

    public void SetupShoutTimeClip(ScreenLayerVirtualLiveFrontView frontView, ILivePlayerController livePlayerController, TimelineAsset timeline)
    {
        // Generated implementations: 4, 752 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B16;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B158;
        if (x1 == 0) goto B159;

    B155:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B156:
        if (x9 == 0) goto B157;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B9;

    B157:
        UnresolvedCall();
        goto B161;

    B158:
        UnresolvedCall();
        if (x1 != 0) goto B155;

    B159:
        if (w9 != 0) goto B160;
        UnresolvedCall();

    B160:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B156;

    B16:
        UnresolvedCall();

    B17:

    B161:
        CallIndirect(x9);

    B162:
        if (x20 == 0) goto B119;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B142;
        if (x20 == 0) goto B121;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B120;
        if ((w8 & (1UL << 0)) != 0) goto B162;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B166;
        goto B40;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B166;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B166:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B181;
        if (x9 == 0) goto B167;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B167:
        UnresolvedCall();
        goto B168;

    B49:

    B168:
        CallIndirect(x9);
        goto B169;

    B51:
        LivePerformance.ShoutTimeBehaviour.Setup(/* … */);

    B169:
        if (x20 == 0) goto B101;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x20 == 0) goto B102;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        if (x0 == 0) goto B103;
        if (x8 == 0) goto B100;
        // cmp w12, w11
        if (ArmCondition.LO) goto B100;
        // cmp x10, x9
        if (ArmCondition.NE) goto B100;
        if (x20 == 0) goto B174;
        if (x21 != 0) goto B173;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B173:
        if (x22 != 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B51;

    B174:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B79;
        if ((w8 & (1UL << 0)) == 0) goto B80;
        goto B81;

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B81;

    B80:
        UnresolvedCall();

    B81:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        if ((w8 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();

    B85:
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        CP.LogUtility.LogError(/* … */);
        goto B169;

    B5:
        if (x21 == 0) goto B175;

    B89:
        if (x9 == 0) goto B93;

    B91:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B91;

    B93:
        UnresolvedCall();
        goto B95;

    B94:

    B95:
        CallIndirect(x8);

    B175:
        if (x20 != 0) goto B180;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B162;
        if (w22 == 0) goto B162;
        goto B142;

    B100:
        UnresolvedCall();
        goto B124;

    B101:
        UnresolvedCall();
        goto B124;

    B102:
        UnresolvedCall();
        goto B124;

    B103:
        UnresolvedCall();
        goto B124;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;

    B178:
        // cmp w20, #1
        if (ArmCondition.NE) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B89;
        goto B175;

    B119:
        UnresolvedCall();
        goto B124;

    B120:
        UnresolvedCall();
        goto B124;

    B121:
        UnresolvedCall();
        goto B124;

    B180:
        UnresolvedCall();
        goto B124;

    B181:
        UnresolvedCall();

    B124:

    B125:
        UnresolvedCall();
        goto B182;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;

    B139:

    B182:
        // cmp w20, #1
        if (ArmCondition.NE) goto B153;
        UnresolvedCall();
        UnresolvedCall();

    B142:
        if (x19 == 0) goto B150;
        if (x9 == 0) goto B147;

    B145:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B148;
        if (ArmCondition.NE) goto B145;

    B147:
        UnresolvedCall();
        goto B149;

    B148:

    B149:
        CallIndirect(x8);

    B150:
        if (x0 != 0) goto B152;
        return;

    B152:
        UnresolvedCall();

    B153:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupStageSwitchClip(GameObject[] props, PlayableDirector playable)
    {
        // Generated implementations: 2, 276 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B175;

    B5:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x20 == 0) goto B175;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B163;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B163;

    B15:
        if (x20 == 0) goto B175;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w9 == 0) goto B171;
        if (x1 == 0) goto B172;

    B168:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B175;

    B169:
        if (x9 == 0) goto B170;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B170:
        UnresolvedCall();
        goto B176;

    B171:
        UnresolvedCall();
        if (x1 != 0) goto B168;

    B172:
        if (w10 != 0) goto B174;
        UnresolvedCall();

    B174:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B169;

    B175:
        UnresolvedCall();

    B29:

    B176:
        CallIndirect(x9);

    B31:
        if (x20 == 0) goto B188;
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
        if ((w0 & (1UL << 0)) == 0) goto B154;
        if (x20 == 0) goto B190;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if (x0 == 0) goto B189;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B51;
        if (x21 != 0) goto B23;
        goto B52;

    B51:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B52:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B191;
        if (x9 == 0) goto B178;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B178:
        UnresolvedCall();
        goto B179;

    B61:

    B179:
        CallIndirect(x9);
        if (x0 != 0) goto B67;

    B63:
        UnresolvedCall();
        goto B135;

    B64:
        if (w8 == 0) goto B98;

    B65:
        CP.LogUtility.LogError(/* … */);

    B66:
        if (x20 == 0) goto B63;

    B67:
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        goto B73;

    B72:

    B73:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        if (x20 == 0) goto B113;
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        CallIndirect(x8);
        if (x0 == 0) goto B112;
        if (x0 == 0) goto B111;
        // cmp w11, w10
        if (ArmCondition.LO) goto B111;
        // cmp x9, x8
        if (ArmCondition.NE) goto B111;
        if (x19 == 0) goto B114;
        // cmp w8, w9
        if (ArmCondition.GE) goto B181;
        if (ArmCondition.HS) goto B115;
        UnresolvedCall();
        goto B66;

    B181:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B92;
        if ((w8 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B92:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        goto B64;

    B98:
        UnresolvedCall();
        goto B65;

    B99:
        if (x21 == 0) goto B107;

    B100:
        if (x9 == 0) goto B104;

    B102:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B102;

    B104:
        UnresolvedCall();
        goto B106;

    B105:

    B106:
        CallIndirect(x8);

    B107:
        if (x20 != 0) goto B137;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B31;
        if (w22 == 0) goto B31;
        goto B154;

    B111:
        UnresolvedCall();
        goto B135;

    B112:
        UnresolvedCall();
        goto B135;

    B113:
        UnresolvedCall();
        goto B135;

    B114:
        UnresolvedCall();
        goto B135;

    B115:
        UnresolvedCall();
        goto B135;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;
        goto B182;

    B182:
        // cmp w1, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B100;
        goto B107;

    B151:

    B184:
        UnresolvedCall();

    B185:

    B186:
        // cmp w1, #1
        if (ArmCondition.NE) goto B193;
        UnresolvedCall();
        UnresolvedCall();

    B154:
        if (x19 == 0) goto B162;
        if (x9 == 0) goto B159;

    B157:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B160;
        if (ArmCondition.NE) goto B157;

    B159:
        UnresolvedCall();
        goto B161;

    B160:

    B161:
        CallIndirect(x8);

    B162:
        if (x0 != 0) goto B192;

    B163:
        return;

    B188:
        UnresolvedCall();
        goto B135;

    B189:
        UnresolvedCall();
        goto B135;

    B190:
        UnresolvedCall();
        goto B135;

    B137:
        UnresolvedCall();
        goto B135;

    B191:
        UnresolvedCall();

    B135:

    B192:
        UnresolvedCall();

    B193:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B184;
        goto B186;
        goto B186;
        goto B186;
        goto B186;
        goto B200;
        goto B186;

    B200:
        goto B185;
        goto B186;
        goto B186;
        goto B186;
        goto B186;
        goto B186;
        goto B186;
        goto B186;
    }

    public void SetupStageSwitchClipShort(GameObject[] props)
    {
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.SetupStageSwitchClip);
    }

    public void Stop()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.Stop);

    B5:
        UnresolvedCall();
    }

    public void StopShortTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B7;

    B5:
        Core.Streaming.StreamingLivePerformanceController.DestroyEffectTrackObjects(/* … */);
        Core.Streaming.StreamingLivePerformanceController.DestroyScreenChangeEffectTrackObjects(/* … */);
        if (x0 == 0) goto B8;

    B6:
        TailCall(UnityEngine.Playables.PlayableDirector.Stop);

    B7:
        // cmp x9, x8
        Core.Streaming.StreamingLivePerformanceController.DestroyEffectTrackObjects(/* … */);
        Core.Streaming.StreamingLivePerformanceController.DestroyScreenChangeEffectTrackObjects(/* … */);
        if (x0 != 0) goto B6;

    B8:
        UnresolvedCall();
    }

    private void UnBindMovieMaterial(PlayableDirector playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x19 != 0) goto B8;
        goto B62;

    B5:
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

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x19 == 0) goto B62;

    B8:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B59;

    B13:
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B15:
        if (x19 == 0) goto B62;
        CallIndirect(x9);
        if (x0 == 0) goto B62;
        if (x9 == 0) goto B81;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B19;

    B81:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B24;
        goto B60;

    B83:
        CallIndirect(x9);
        if (x0 == 0) goto B60;

    B24:
        goto B26;

    B25:
        if (x19 == 0) goto B60;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x19 == 0) goto B61;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x9);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x0 == 0) goto B63;
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        LivePerformance.SekaiManaTrack.UnbindMovieMaterial(/* … */);
        goto B25;

    B50:
        if (x20 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x19 != 0) goto B65;

    B59:
        return;

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        UnresolvedCall();
        goto B64;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();

    B64:

    B65:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B51;
        goto B58;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnbindShortTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Streaming.StreamingLivePerformanceController.UnBindMovieMaterial(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B48;

    B8:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B10:
        if (x20 == 0) goto B52;
        CallIndirect(x9);
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B65;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B14;

    B65:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B38;

    B67:
        CallIndirect(x9);
        if (x0 == 0) goto B38;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x9);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x20 == 0) goto B49;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x20 != 0) goto B20;

    B38:
        UnresolvedCall();
        goto B51;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B53;

    B48:
        return;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnbindTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B52;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B48;

    B8:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B10:
        if (x20 == 0) goto B52;
        CallIndirect(x9);
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B65;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B14;

    B65:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B38;

    B67:
        CallIndirect(x9);
        if (x0 == 0) goto B38;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x9);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x20 == 0) goto B49;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x20 != 0) goto B20;

    B38:
        UnresolvedCall();
        goto B51;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B53;

    B48:
        return;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public double get_CurrentTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Playables.PlayableDirector.get_time);

    B8:
        UnresolvedCall();
    }

    public double get_Duration()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Playables.PlayableDirector.get_duration);

    B8:
        UnresolvedCall();
    }

    public bool get_IsMCTimelinePlaying()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsMcTimelinePaused()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsMcTimelinePlaying()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsNeedMcTimelineForceAdjust()
    {
        return Result();
    }

    public bool get_IsPaused()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool get_IsPlaying()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B9:
        UnresolvedCall();
    }

    public TimelineAsset get_McPlayableTimelineAsset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B8:

    B9:
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B5:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;
        return Result();

    B10:
        // cmp x9, x8
        return Result();

    B11:
        UnresolvedCall();
    }

    public double get_McTimelineCurrentTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Playables.PlayableDirector.get_time);

    B8:
        UnresolvedCall();
    }

    public double get_McTimelineDuration()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Playables.PlayableDirector.get_duration);

    B8:
        UnresolvedCall();
    }

    public TimelineAsset get_PerformancePlayableTimelineAsset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B8:

    B9:
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B5:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;
        return Result();

    B10:
        // cmp x9, x8
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool get_Playing()
    {
        return Result();
    }

    public void set_IsNeedMcTimelineForceAdjust(bool value)
    {
        return;
    }

}
