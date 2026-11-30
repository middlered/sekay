// Sekai.Core.Streaming.StreamingExpressionMixerBehaviour
namespace Sekai.Core.Streaming;

class StreamingExpressionMixerBehaviour
{
    public StreamingExpressionMixerBehaviour()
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

    private void EnableUpdateBlendShape(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private TimelineClip GetCurrentClip(double time)
    {
        if (x20 == 0) goto B2;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B4;

    B2:

    B3:
        return Result();

    B4:
        goto B6;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B2;

    B6:
        if (x19 == 0) goto B10;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B5;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GE) goto B3;
        goto B5;

    B10:
        UnresolvedCall();
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B11:
        if (x0 == 0) goto B20;
        Streaming.BlendShapeController.Reset(/* … */);
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B14:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B18:
        if (x8 == 0) goto B20;
        return;

    B20:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        Core.Streaming.StreamingExpressionMixerBehaviour.SetupInputController(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B11;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        Core.Streaming.StreamingExpressionMixerBehaviour.SetupFromBindingObject(/* … */);
        Core.Streaming.StreamingExpressionMixerBehaviour.SetupInputController(/* … */);
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B12:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B39;
        Streaming.BlendShapeController.Reset(/* … */);

    B16:
        if (x22 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B22;

    B20:

    B21:
        // cmp x23, w8, sxtw
        if (ArmCondition.GE) goto B32;

    B22:
        if (x20 == 0) goto B39;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B21;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LT) goto B20;
        if (x8 == 0) goto B31;
        // cmp w12, w11
        if (ArmCondition.LO) goto B31;
        // cmp x10, x9
        if (ArmCondition.NE) goto B31;
        if (x1 == 0) goto B31;
        if (x0 == 0) goto B39;
        Core.Streaming.StreamingExpressionClipInputController.SetExpressionProperty(/* … */);

    B31:
        goto B34;

    B32:
        if (x0 == 0) goto B39;
        Core.Streaming.StreamingExpressionClipInputController.SetExpressionProperty(/* … */);

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B39;
        return;

    B39:
        UnresolvedCall();
    }

    public void Setup(MotionStreamingCharacterBase motionStreamingCharacter, BlendShapeController blendShapeController, ExpressionLipSyncExcludeShape lipSyncExcludeShape, bool isResetBlendShape, FacialExpressionTable facialExpressionTable, ExpressionPresetData neutralExpressionPresetData)
    {
        // Generated implementations: 3, 96 bytes total.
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B4:
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B30;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        CPE.Live.ExpressionLipSyncExcludeShape.SetupShapeMap(/* … */);
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B11:
        if (x21 == 0) goto B35;
        UnresolvedCall();
        if (w0 == 0) goto B15;
        // cmp w2, #1
        if (ArmCondition.LT) goto B16;
        System.Array.Clear(/* … */);
        goto B16;

    B15:

    B16:
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CPE.Live.ExpressionPresetData.BlendShapeData>(/* … */);
        if (x26 == 0) goto B32;
        if (x21 == 0) goto B33;
        if (x20 == 0) goto B31;
        UnresolvedCall();
        goto B19;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupFromBindingObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B42;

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
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B6:
        if (x8 == 0) goto B43;
        if (w9 == 0) goto B44;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B11;
        // cmp w12, w11
        if (ArmCondition.HS) goto B13;

    B11:
        if (x0 != 0) goto B14;
        goto B43;

    B13:
        // cmp x10, x9
        if (x0 == 0) goto B43;

    B14:
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B42;

    B18:
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B42;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B24:
        UnresolvedCall();
        if (x21 == 0) goto B43;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B42;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B29:
        if (x20 == 0) goto B43;
        if (w8 == 0) goto B33;
        if (x22 == 0) goto B43;
        // cmp w8, w9
        if (ArmCondition.NE) goto B42;

    B33:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (w8 == 0) goto B38;

    B35:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        goto B41;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;

    B39:
        if (x8 == 0) goto B43;

    B41:
        // cmp w27, #0
        Core.Streaming.StreamingExpressionMixerBehaviour.Setup(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    private void SetupInputController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        if (x0 == 0) goto B27;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        goto B18;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B15:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B27;
        Core.Streaming.StreamingExpressionClipInputController.SetBlendShapeController(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B24;

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B25;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B25:
        if (x8 == 0) goto B27;
        return;

    B27:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
