// Sekai.StreamingLive.LobbyCutscene
namespace Sekai.StreamingLive;

class LobbyCutscene
{
    public LobbyCutscene()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindInternal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        TailCall(Sekai.StreamingLive.LobbyCutscene.BindTimeline<object>);
    }

    public bool BindTimeline<T>(T model, string key)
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
        if (x0 == 0) goto B54;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B14;

    B5:
        if (w8 == 0) goto B15;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B7:
        if (x22 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        if (x9 == 0) goto B73;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B11;

    B73:
        UnresolvedCall();
        goto B74;

    B14:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B16:
        goto B51;

    B17:

    B74:
        CallIndirect(x9);

    B19:

    B20:
        if (x22 == 0) goto B52;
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
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x22 == 0) goto B53;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x9);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x22 == 0) goto B56;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B19;

    B42:
        if (x20 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x19 != 0) goto B55;

    B51:
        return Result();

    B52:
        UnresolvedCall();
        goto B57;

    B53:
        UnresolvedCall();
        goto B57;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();

    B57:
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B43;
        goto B50;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask PlayAsync(CancellationToken token)
    {
        // Async MoveNext: 1168 bytes, 81 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.StreamingLive.LobbyCutscene.SetupEffectClip x1
        // Async call: UnityEngine.Playables.PlayableDirector.Play x1
        // Async call: UnityEngine.Playables.PlayableDirector.get_duration x1
        // Async call: UnityEngine.Playables.PlayableDirector.get_state x1
        // Async call: UnityEngine.Playables.PlayableDirector.get_time x1
        // Generated implementations: 2, 1180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayLoop()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Playables.PlayableDirector.set_extrapolationMode(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Playables.PlayableDirector.Play);

    B3:
        UnresolvedCall();
    }

    public void ResetEffectClip()
    {
        // Generated implementations: 1, 132 bytes total.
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
        if (x0 == 0) goto B84;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B56;

    B8:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B10:
        if (x19 == 0) goto B84;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w9 == 0) goto B80;
        if (x1 == 0) goto B81;

    B76:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B84;

    B77:
        if (x9 == 0) goto B78;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B21;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B57;

    B80:
        UnresolvedCall();
        if (x1 != 0) goto B76;

    B81:
        if (w10 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B77;

    B84:
        UnresolvedCall();

    B85:
        CallIndirect(x9);
        if (x0 == 0) goto B57;

    B26:
        goto B28;

    B27:
        if (x19 == 0) goto B57;

    B28:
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
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x19 == 0) goto B59;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        // cmp w11, w10
        if (ArmCondition.LO) goto B60;
        // cmp x9, x8
        if (ArmCondition.NE) goto B60;
        LivePerformance.EffectTrack.DestroyEffects(/* … */);
        goto B27;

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
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B63:
        UnresolvedCall();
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
        if (x20 != 0) goto B48;
        goto B55;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(Transform root, Transform cameraTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.set_layer(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupEffectClip(Transform root, Transform cameraRoot)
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

    B2:
        if (x0 == 0) goto B154;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B142;

    B8:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B142;

    B10:
        if (x21 == 0) goto B154;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w9 == 0) goto B150;
        if (x21 == 0) goto B151;

    B147:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B154;

    B148:
        if (x9 == 0) goto B149;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B149:
        UnresolvedCall();
        goto B155;

    B150:
        UnresolvedCall();
        if (x21 != 0) goto B147;

    B151:
        if (w10 != 0) goto B153;
        UnresolvedCall();

    B153:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B148;

    B154:
        UnresolvedCall();

    B24:

    B155:
        CallIndirect(x9);
        goto B29;

    B26:
        UnresolvedCall();

    B27:
        CallIndirect(x8);

    B28:
        if (x21 != 0) goto B112;

    B29:
        if (x21 == 0) goto B108;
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
        if ((w0 & (1UL << 0)) == 0) goto B133;
        if (x21 == 0) goto B109;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x0 == 0) goto B110;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B49;
        if (x22 != 0) goto B158;
        goto B50;

    B49:
        UnresolvedCall();
        if (x22 != 0) goto B158;

    B50:
        if (w9 != 0) goto B157;
        UnresolvedCall();

    B157:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B158:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B111;
        if (x9 == 0) goto B160;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B160:
        UnresolvedCall();
        goto B161;

    B59:

    B161:
        CallIndirect(x9);
        if (x0 != 0) goto B64;

    B61:
        UnresolvedCall();
        goto B113;

    B62:
        LivePerformance.EffectBehaviour.SetParent(/* … */);

    B63:
        if (x21 == 0) goto B61;

    B64:
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B86;
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B78;

    B77:

    B78:
        CallIndirect(x8);
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B93;
        // cmp w12, w11
        if (ArmCondition.LO) goto B93;
        // cmp x10, x9
        if (ArmCondition.NE) goto B93;
        if (x0 == 0) goto B96;
        if (w8 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.NE) goto B63;
        LivePerformance.EffectBehaviour.SetParent(/* … */);
        goto B63;

    B86:
        if (x22 == 0) goto B28;

    B164:
        if (x9 == 0) goto B26;

    B89:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B89;
        goto B26;

    B92:
        goto B27;

    B93:
        UnresolvedCall();
        goto B113;

    B94:
        UnresolvedCall();
        goto B113;

    B95:
        UnresolvedCall();
        goto B113;

    B96:
        UnresolvedCall();
        goto B113;
        goto B165;
        goto B165;
        goto B165;
        goto B165;
        goto B165;
        goto B165;
        goto B165;
        goto B165;

    B165:
        // cmp w1, #1
        if (ArmCondition.NE) goto B167;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B164;
        goto B28;

    B108:
        UnresolvedCall();
        goto B113;

    B109:
        UnresolvedCall();
        goto B113;

    B110:
        UnresolvedCall();
        goto B113;

    B111:
        UnresolvedCall();
        goto B113;

    B112:
        UnresolvedCall();

    B113:

    B167:
        UnresolvedCall();

    B168:
        goto B170;
        goto B170;
        goto B170;
        goto B170;
        goto B170;
        goto B123;
        goto B170;

    B123:
        goto B168;
        goto B170;
        goto B170;
        goto B170;
        goto B170;
        goto B170;
        goto B170;

    B170:
        // cmp w1, #1
        if (ArmCondition.NE) goto B174;
        UnresolvedCall();
        UnresolvedCall();

    B133:
        if (x19 == 0) goto B141;
        if (x9 == 0) goto B138;

    B136:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B139;
        if (ArmCondition.NE) goto B136;

    B138:
        UnresolvedCall();
        goto B140;

    B139:

    B140:
        CallIndirect(x8);

    B141:
        if (x0 != 0) goto B173;

    B142:
        return;

    B173:
        UnresolvedCall();

    B174:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Skip()
    {
        return;
    }

    public void Stop()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.Stop);

    B5:
        UnresolvedCall();
    }

    public bool get_IsPlaying()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    public double get_Progress()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        return Result();

    B3:
        UnresolvedCall();
    }

}
