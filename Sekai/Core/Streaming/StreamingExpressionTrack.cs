// Sekai.Core.Streaming.StreamingExpressionTrack
namespace Sekai.Core.Streaming;

class StreamingExpressionTrack
{
    public StreamingExpressionTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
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
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B113;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        goto B134;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B134;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B130;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B133;
        if (ArmCondition.NE) goto B15;

    B130:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B24;
        goto B108;

    B18:
        if (w8 != 0) goto B132;
        UnresolvedCall();

    B132:
        UnityEngine.Debug.LogError(/* … */);
        if (w9 != 0) goto B136;
        goto B135;

    B133:
        CallIndirect(x9);
        if (x0 == 0) goto B108;

    B24:
        goto B26;

    B25:
        if (x23 == 0) goto B108;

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
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x23 == 0) goto B110;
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
        if (x0 == 0) goto B109;
        if (x8 == 0) goto B43;
        // cmp w12, w11
        if (ArmCondition.HS) goto B45;

    B43:
        if (w8 != 0) goto B47;
        goto B46;

    B45:
        // cmp x10, x9
        if (w8 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;
        if (x24 == 0) goto B111;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B51;
        Core.Streaming.StreamingExpressionClip.UpdateExpression(/* … */);

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x8 == 0) goto B107;
        // cmp w12, w11
        if (ArmCondition.LO) goto B107;
        // cmp x10, x9
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        goto B25;

    B57:
        if (x22 == 0) goto B65;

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
        if (x0 != 0) goto B114;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B68;
        if (w20 != 0) goto B81;

    B68:
        if (x21 == 0) goto B113;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B73;
        // cmp x9, x8
        if (w8 == 0) goto B74;

    B71:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        goto B134;

    B73:
        if (w8 != 0) goto B71;

    B74:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B134;

    B75:
        if (x22 == 0) goto B113;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B82;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B137;

    B134:
        if (w9 != 0) goto B136;

    B135:
        UnresolvedCall();

    B136:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B81:
        return Result();

    B82:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B134;

    B137:
        // cmp w8, #1
        if (ArmCondition.NE) goto B86;
        if (x21 == 0) goto B113;
        // cmp w8, w9
        if (ArmCondition.NE) goto B145;

    B86:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B138;
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B138;
        if (x0 == 0) goto B113;
        CPE.Live.ExpressionLipSyncExcludeShape.CreateInstance(/* … */);
        UnresolvedCall();

    B138:
        if ((w8 & (1UL << 0)) == 0) goto B142;
        if (w8 == 0) goto B143;

    B140:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        goto B144;

    B142:
        UnresolvedCall();
        if (w8 != 0) goto B140;

    B143:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B99:
        if (x8 == 0) goto B113;

    B144:
        Core.Streaming.StreamingExpressionMixerBehaviour.Setup(/* … */);
        if (w9 != 0) goto B136;
        goto B135;

    B145:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B147;
        UnresolvedCall();

    B147:
        UnityEngine.Debug.LogWarning(/* … */);
        if (w9 != 0) goto B136;
        goto B135;

    B107:
        UnresolvedCall();
        goto B112;

    B108:
        UnresolvedCall();
        goto B112;

    B109:
        UnresolvedCall();
        goto B112;

    B110:
        UnresolvedCall();
        goto B112;

    B111:
        UnresolvedCall();

    B112:

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B58;
        goto B65;

    B128:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
    {
        return;
    }

    public ExpressionPresetData GetNeutralPresetData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    protected override void OnCreateClip(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void SetDisplayName(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public int get_CharacterDataId()
    {
        return Result();
    }

    public FacialExpressionTable get_FacialExpressionTable()
    {
        return Result();
    }

    public bool get_IsResetBlendShape()
    {
        return Result();
    }

    public ExpressionLipSyncExcludeShape get_LipSyncExcludeShape()
    {
        return Result();
    }

    public bool get_UseCharacterDataId()
    {
        return Result();
    }

}
