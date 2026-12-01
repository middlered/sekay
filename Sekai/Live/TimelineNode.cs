// Sekai.Live.TimelineNode
namespace Sekai.Live;

class TimelineNode
{
    public TimelineNode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(NodeBase..ctor);
    }

    public void BindTimeline()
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
        if (x22 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        goto B6;

    B5:
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Evaluate(/* … */);
        // cmp w24, w8
        if (ArmCondition.GE) goto B63;

    B6:
        if (x20 == 0) goto B64;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B64;
        // cmp w11, w10
        if (ArmCondition.LO) goto B64;
        // cmp x10, x9
        if (ArmCondition.NE) goto B64;
        CallIndirect(x9);
        if (x0 == 0) goto B64;
        if (x9 == 0) goto B70;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B70:
        UnresolvedCall();
        goto B71;

    B16:

    B71:
        CallIndirect(x9);
        if (x0 == 0) goto B36;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x21 == 0) goto B50;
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
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x21 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B18;

    B36:
        UnresolvedCall();
        goto B74;

    B37:
        if (x22 == 0) goto B45;

    B38:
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

    B45:
        if (x21 != 0) goto B65;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B5;
        if (w23 == 0) goto B5;
        goto B63;

    B49:
        UnresolvedCall();
        goto B74;

    B50:
        UnresolvedCall();
        goto B74;
        goto B72;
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
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B38;
        goto B45;

    B63:
        return;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B74:

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private Object GetBindingObject(Transform root, string timelineName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x19 != 0) goto B10;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:

    B9:
        if (x19 == 0) goto B6;

    B10:
        TailCall(UnityEngine.Component.get_gameObject);
    }

    public override void Initialize(Dictionary<string, Object> timelineBindingObj, Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B30;
        NodeBase.Initialize(/* … */);
        if (w8 == 0) goto B31;

    B28:
        if (x8 != 0) goto B5;
        goto B23;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        NodeBase.Initialize(/* … */);
        if (w8 != 0) goto B28;

    B31:
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B33:
        if (w8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B17:
        // cmp x25, x8
        if (ArmCondition.HS) goto B24;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B33;
        goto B22;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x10 != 0) goto B6;
        goto B94;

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
        if (x10 == 0) goto B94;

    B6:
        if (x9 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B133;

    B105:
        Core.MVDataLoader.LoadTimelineAsset(/* … */);
        if (x8 == 0) goto B94;
        // cmp w10, w9
        if (ArmCondition.HS) goto B95;
        if (x0 == 0) goto B94;
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B108;
        if (x8 == 0) goto B94;
        // cmp w10, w9
        if (ArmCondition.HS) goto B95;
        if (x0 == 0) goto B94;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B94;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B94;

    B108:
        if (x25 == 0) goto B94;
        CallIndirect(x9);
        // fcmp d8, d0
        if (ArmCondition.PL) goto B22;
        CallIndirect(x9);

    B22:
        CallIndirect(x9);
        if (x0 == 0) goto B94;
        if (x9 == 0) goto B110;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B110:
        UnresolvedCall();
        goto B111;

    B28:

    B111:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B30:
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
        if ((w0 & (1UL << 0)) == 0) goto B116;
        if (x25 == 0) goto B69;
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
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();

    B48:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B113;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B113;

    B113:
        if (x27 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x25 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x25 != 0) goto B30;

    B56:
        UnresolvedCall();
        goto B127;

    B116:
        if (x25 == 0) goto B117;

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

    B117:
        if (x24 != 0) goto B96;
        // cmp w26, w8
        if (ArmCondition.LT) goto B105;
        goto B133;

    B68:
        UnresolvedCall();
        goto B127;

    B69:
        UnresolvedCall();
        goto B127;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B58;
        goto B117;

    B80:
        // cmp w8, #1
        if (ArmCondition.GE) goto B94;

    B133:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B124;
        if ((w8 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();

    B134:
        if (x8 == 0) goto B94;
        if (x19 == 0) goto B94;
        UnresolvedCall();
        if (x0 == 0) goto B142;
        // cmp w21, w8
        if (ArmCondition.HS) goto B95;
        goto B141;

    B124:
        if ((w8 & (1UL << 0)) != 0) goto B139;
        UnresolvedCall();

    B139:
        if (x8 == 0) goto B94;

    B141:
        UnresolvedCall();
        return;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();

    B127:

    B128:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnMusicStart(float time)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x19 == 0) goto B6;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnPause(float time)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x19 == 0) goto B6;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnResume(float time)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x19 == 0) goto B6;
        UnityEngine.Playables.PlayableDirector.Resume(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnRetry()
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
        if (x21 == 0) goto B67;
        // cmp w8, #1
        if (ArmCondition.LT) goto B66;
        goto B71;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);

    B7:
        if (x19 != 0) goto B68;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B66;

    B71:
        if (x0 == 0) goto B67;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.HS) goto B22;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B67;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B67;
        if (x9 == 0) goto B73;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B19;

    B73:
        UnresolvedCall();
        goto B74;

    B22:
        // cmp x9, x8
        if (w8 != 0) goto B14;
        goto B13;

    B24:

    B74:
        CallIndirect(x9);
        if (x0 != 0) goto B30;

    B26:
        UnresolvedCall();
        goto B80;

    B75:
        UnresolvedCall();

    B76:
        CallIndirect(x9);

    B29:
        if (x19 == 0) goto B26;

    B30:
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
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x19 == 0) goto B58;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B77;

    B43:

    B77:
        CallIndirect(x8);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B75;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;
        goto B75;

    B50:
        goto B76;

    B51:
        if (x20 == 0) goto B7;

    B52:
        if (x9 == 0) goto B5;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;
        goto B5;

    B57:
        goto B6;

    B58:
        UnresolvedCall();
        goto B80;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B52;
        goto B7;

    B66:
        return;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B80:

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnSetNodeActive(bool active)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B7;
        if (w19 == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B16:
        return;

    B7:
        UnresolvedCall();
    }

    public override string get_NodeName()
    {
        return Result();
    }

    protected override Dictionary<string, Object> get_TimelineBindingObject()
    {
        return Result();
    }

    public double get_TimelineDuration()
    {
        return Result();
    }

    protected override void set_TimelineBindingObject(Dictionary<string, Object> value)
    {
        TailCall(Unresolved);
    }

}
