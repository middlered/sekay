// Sekai.Core.Live.CharacterOverrideMixerBehaviour
namespace Sekai.Core.Live;

class CharacterOverrideMixerBehaviour
{
    public CharacterOverrideMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void BindCharacter(CharacterModel characterModel)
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

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B112;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B112;

    B6:
        if (x0 == 0) goto B133;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B133;
        CallIndirect(x9);
        if (x0 == 0) goto B133;
        if (x9 == 0) goto B215;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B217;
        if (ArmCondition.NE) goto B11;

    B215:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B229;

    B217:
        CallIndirect(x9);
        if (x0 == 0) goto B229;

    B16:
        goto B18;

    B17:
        if (x21 == 0) goto B229;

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
        if ((w0 & (1UL << 0)) == 0) goto B103;
        if (x21 == 0) goto B230;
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
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B113;
        Core.Setup3DUtility.TimelineTrackNames.GetCharacterTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = UnityEngine.Playables.PlayableBinding.outputTargetType;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x19 == 0) goto B130;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B131;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B114;
        Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneSlowTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B122;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B116;
        Core.Setup3DUtility.TimelineTrackNames.GetWaterEyeTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B124;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B117;
        Core.Setup3DUtility.TimelineTrackNames.GetMeshOffTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B123;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B120;
        Core.Setup3DUtility.TimelineTrackNames.GetHeelOffsetOffTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B129;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B79:
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B115;
        Core.Setup3DUtility.TimelineTrackNames.GetHeightOverrideTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B226;
        if (w8 != 0) goto B224;
        UnresolvedCall();

    B224:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B125;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B226:
        if (w8 != 0) goto B228;
        UnresolvedCall();

    B228:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B119;
        Core.Setup3DUtility.TimelineTrackNames.GetDrawCameraSelectTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B87;
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B128;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B87:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B118;
        Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneSlowTrackName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B126;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B95:
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x8 == 0) goto B121;
        Core.Setup3DUtility.TimelineTrackNames.GetCharacterPartsAmbientLight(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B127;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B17;

    B103:
        if (x20 == 0) goto B111;

    B104:
        if (x9 == 0) goto B108;

    B106:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B109;
        if (ArmCondition.NE) goto B106;

    B108:
        UnresolvedCall();
        goto B110;

    B109:

    B110:
        CallIndirect(x8);

    B111:
        if (x19 != 0) goto B134;

    B112:
        return;

    B229:
        UnresolvedCall();
        goto B132;

    B230:
        UnresolvedCall();
        goto B132;

    B113:
        UnresolvedCall();
        goto B132;

    B114:
        UnresolvedCall();
        goto B132;

    B115:
        UnresolvedCall();
        goto B132;

    B116:
        UnresolvedCall();
        goto B132;

    B117:
        UnresolvedCall();
        goto B132;

    B118:
        UnresolvedCall();
        goto B132;

    B119:
        UnresolvedCall();
        goto B132;

    B120:
        UnresolvedCall();
        goto B132;

    B121:
        UnresolvedCall();
        goto B132;

    B122:
        UnresolvedCall();
        goto B132;

    B123:
        UnresolvedCall();
        goto B132;

    B124:
        UnresolvedCall();
        goto B132;

    B125:
        UnresolvedCall();
        goto B132;

    B126:
        UnresolvedCall();
        goto B132;

    B127:
        UnresolvedCall();
        goto B132;

    B128:
        UnresolvedCall();
        goto B132;

    B129:
        UnresolvedCall();
        goto B132;

    B130:
        UnresolvedCall();
        goto B132;

    B131:
        UnresolvedCall();

    B132:

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;

    B218:
        // cmp w1, #1
        if (ArmCondition.NE) goto B220;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B104;
        goto B111;

    B220:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private TimelineClip GetClip(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B17;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B4;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B4;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(PlayableDirector director, List<TimelineClip> clips, CharacterOverrideTrack track)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (x0 == 0) goto B6;
        Live.Model.MusicVideoCharacterModel.GetCharacter(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B75:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B77;
        UnresolvedCall();

    B77:
        if (x8 == 0) goto B69;
        if (x21 == 0) goto B70;
        if (x9 == 0) goto B70;
        if (x8 == 0) goto B70;
        // cmp w9, w10
        if (ArmCondition.HS) goto B71;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x22 == 0) goto B70;
        Core.CharacterModel.UpdateMeshView(/* … */);

    B16:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        Core.Live.CharacterOverrideMixerBehaviour.GetClip(/* … */);
        if (x0 == 0) goto B43;
        if (x26 == 0) goto B88;
        // cmp w11, w10
        if (ArmCondition.LO) goto B88;
        // cmp x9, x8
        if (ArmCondition.NE) goto B88;
        if ((w1 & (1UL << 31)) != 0) goto B88;
        Live.Model.MusicVideoCharacterModel.GetCharacter(/* … */);
        if (x8 == 0) goto B70;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B32;
        if (x22 == 0) goto B70;
        if (x23 == 0) goto B70;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B89;

    B32:
        Core.Live.CharacterOverrideMixerBehaviour.BindCharacter(/* … */);
        if (x8 == 0) goto B70;
        if (x23 == 0) goto B70;
        Core.CharacterModel.OverrideRendererFormationId(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x22 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B89:
        Core.CharacterModel.UpdatePosition(/* … */);
        // cmp w8, #0
        Core.CharacterModel.UpdateMeshView(/* … */);

    B37:
        if (x8 == 0) goto B70;
        if (x21 == 0) goto B70;
        if (x23 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B41:
        // cmp w22, w8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();
        goto B61;

    B43:
        if (w8 == 0) goto B46;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        goto B84;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B84;

    B47:
        if (w8 == 0) goto B82;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B51;
        goto B60;

    B82:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B60;

    B51:
        if (x22 == 0) goto B70;
        if (x1 == 0) goto B70;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B60;

    B84:
        Core.Live.CharacterOverrideMixerBehaviour.BindCharacter(/* … */);
        if (x8 == 0) goto B70;
        if (x22 == 0) goto B70;
        if (x21 == 0) goto B87;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B87:
        // cmp w23, w8
        if (ArmCondition.HS) goto B71;
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();

    B88:
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x8 == 0) goto B70;
        if (x9 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B69:
        return;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerable<PlayableBinding> get_Bindings()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public List<TimelineClip> get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public CharacterOverrideTrack get_Track()
    {
        return Result();
    }

    private void set_Clips(List<TimelineClip> value)
    {
        TailCall(Unresolved);
    }

    private void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_Track(CharacterOverrideTrack value)
    {
        TailCall(Unresolved);
    }

}
