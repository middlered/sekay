// Sekai.Live.CharacterNode
namespace Sekai.Live;

class CharacterNode
{
    public CharacterNode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(NodeBase..ctor);
    }

    private string GetCharacterKey(MotionInfo motionInfo, LiveCharacterModelData characterModelData, int index, int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp w23, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = MasterGameCharacter.IsFigureMan;
        // cmp w0, #0
        System.String.Format(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        TailCall(Sekai.Core.Setup3DUtility.TimelineTrackNames.GetCharacterTrackName);

    B8:
        UnresolvedCall();
    }

    private static int GetMainCharacterCount(MusicVideoData mvData)
    {
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w10, #1
        if (ArmCondition.LT) goto B5;
        // cmp x9, #2
        if (ArmCondition.HS) goto B14;
        goto B16;

    B5:
        return Result();

    B14:

    B15:
        if (ArmCondition.NE) goto B15;
        if (x11 == 0) goto B11;

    B16:

    B17:
        if (ArmCondition.NE) goto B17;

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
    {
        Live.CharacterNode.SetupAndBindCharacter(/* … */);
        Live.CharacterNode.SetupAndBindMusicItem(/* … */);
        return;
    }

    public void OnMusicStart()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        Core.CharacterModel.PauseSpringBone(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void OnPause()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        Core.CharacterModel.PauseSpringBone(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void OnResume()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        Core.CharacterModel.PauseSpringBone(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void OnSuppressSpringBoneUpdate(bool onSuppressSpringBoneDuration)
    {
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        if (x11 == 0) goto B21;
        if (ArmCondition.NE) goto B5;
        // cmp w20, #0

    B8:
        if (x0 == 0) goto B21;
        Core.CharacterModel.UpdateMeshViewCutIn(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;

    B10:
        if (x8 == 0) goto B21;
        if ((w20 & (1UL << 0)) == 0) goto B17;

    B13:
        // cmp w20, w9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B21;
        Core.MusicItemModel.UpdateMeshVisible(/* … */);
        if (x8 != 0) goto B13;
        goto B21;

    B17:

    B18:
        // cmp w20, w9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B21;
        Core.MusicItemModel.UpdateMeshVisible(/* … */);
        if (x8 != 0) goto B18;

    B21:
        UnresolvedCall();

    B22:
        return;
    }

    public void OnUpdateCharacterState(CharacterModel.ModelState state)
    {
        if (x9 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x10 == 0) goto B6;
        if (ArmCondition.NE) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetupAndBindCharacter(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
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

    B2:
        if (x19 == 0) goto B125;
        if (x19 == 0) goto B125;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;
        // cmp x8, #2
        if (ArmCondition.HS) goto B163;
        goto B165;

    B7:
        goto B167;

    B163:

    B164:
        if (ArmCondition.NE) goto B164;
        if (x10 == 0) goto B167;

    B165:

    B166:
        if (ArmCondition.NE) goto B166;

    B167:
        if ((w8 & (1UL << 0)) != 0) goto B168;
        UnresolvedCall();

    B168:
        if (x8 == 0) goto B125;
        if (x23 == 0) goto B125;
        UnresolvedCall();
        CallConstructor<Scripts.Live.Common.CharacterLightData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B247;
        CallIndirect(x9);
        if (x0 == 0) goto B125;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B247:
        if (x8 == 0) goto B87;
        goto B171;

    B249:
        CP.LogUtility.LogError(/* … */);

    B26:

    B27:
        if (x8 == 0) goto B87;

    B171:
        // cmp x25, x9
        if (ArmCondition.GE) goto B87;
        // cmp x25, x9
        if (ArmCondition.GE) goto B87;
        if (x19 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B251;
        UnresolvedCall();

    B251:
        Live.ModelUtility.CreateCharacterModel(/* … */);
        if (x0 == 0) goto B125;
        _ = UnityEngine.Component.gameObject;
        Core.CharacterModel.SetupFormation(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B126;
        Core.CharacterModel.SetupHairShadow(/* … */);
        Core.CharacterModel.SetupShadowController(/* … */);
        Core.CharacterModel.CalmDownSpringBone(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B126;
        Core.CharacterModel.SetupOriginalSpringParams(/* … */);
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;
        goto B178;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B178;

    B41:
        if (x0 == 0) goto B125;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B125;
        Core.CharacterShadowController.SetTargetLight(/* … */);

    B178:
        if (x23 == 0) goto B125;
        UnresolvedCall();
        if (x0 == 0) goto B127;
        // cmp x25, x8
        if (ArmCondition.HS) goto B126;
        UnresolvedCall();
        // tst w26, #1
        // cmp x25, x9
        if (ArmCondition.HS) goto B126;
        Live.CharacterNode.GetCharacterKey(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B201;

    B52:
        CallIndirect(x9);
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B185;
        CallIndirect(x9);
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B185:
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B188;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B188:
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetMeshOffTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w21 == 0) goto B192;
        CallIndirect(x9);
        if (x21 == 0) goto B125;
        _ = UnityEngine.Object.name;
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B192:
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetReflectionOffTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetHeelOffsetOffTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetHeightOverrideTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetWaterEyeTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetEyeFlipbookTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetDrawCameraSelectTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneSlowTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneControlTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.TimelineTrackNames.GetCharacterWindVolumeTrackName(/* … */);
        if (x19 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        Core.Setup3DUtility.SetupLightUtility.BindCharacterPartsAmbientLight(/* … */);
        Core.CharacterModel.UpdateMeshView(/* … */);

    B255:
        goto B26;

    B201:
        if ((w26 & (1UL << 0)) == 0) goto B75;
        if ((w8 & (1UL << 0)) == 0) goto B75;
        Core.CharacterModel.UpdateMeshView(/* … */);
        goto B255;

    B75:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B83;
        if ((w8 & (1UL << 0)) == 0) goto B259;

    B257:
        if (w8 == 0) goto B85;

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B80;

    B79:
        UnresolvedCall();

    B80:
        if (w8 != 0) goto B249;
        UnresolvedCall();
        goto B249;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B257;

    B259:
        UnresolvedCall();
        if (w8 != 0) goto B78;

    B85:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B79;
        goto B80;

    B87:
        WaterEyePresetLoader.LoadPresetTable(/* … */);
        if (x19 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.LT) goto B209;
        goto B91;

    B205:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        // cmp w20, w8
        if (ArmCondition.GE) goto B208;

    B91:
        if (x0 == 0) goto B125;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B205;
        UnresolvedCall();
        goto B205;

    B208:

    B209:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCharacterModel>(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B212;
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();

    B98:
        if (x0 == 0) goto B125;
        Live.Model.MusicVideoModel.RegisterCutInCharacterModel(/* … */);
        if (w8 != 0) goto B214;
        goto B105;

    B212:
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        if (x0 == 0) goto B125;
        Live.Model.MusicVideoModel.RegisterMainCharacterModel(/* … */);
        if (w8 != 0) goto B214;

    B105:
        UnresolvedCall();

    B214:
        if ((w8 & (1UL << 0)) == 0) goto B123;
        if (w8 == 0) goto B218;

    B215:
        SekaiCharacterReflectionOffSettings.ClearCharacterReflection(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B219;
        if ((w8 & (1UL << 0)) != 0) goto B115;
        UnresolvedCall();

    B115:
        if (x10 == 0) goto B125;
        if (x8 == 0) goto B125;
        // cmp w9, w11
        if (ArmCondition.HS) goto B126;
        if (x10 == 0) goto B125;
        // cmp w9, w11
        if (ArmCondition.HS) goto B126;
        goto B121;

    B123:
        UnresolvedCall();
        if (w8 != 0) goto B215;

    B218:
        UnresolvedCall();
        goto B215;

    B219:
        if (w8 != 0) goto B221;
        UnresolvedCall();

    B221:
        if (x8 == 0) goto B125;

    B121:
        Core.Setup3DUtility.SetupCameraUtility.SetupCameraOffset(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B128;
        return;

    B125:
        UnresolvedCall();

    B126:
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();

    B128:
        UnresolvedCall();
    }

    private void SetupAndBindMusicItem(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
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

    B2:
        if (x21 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B104;
        if (x20 == 0) goto B55;
        goto B8;

    B6:

    B7:
        if (x9 == 0) goto B104;

    B8:
        // cmp w8, w11
        if (ArmCondition.GE) goto B104;
        // cmp w8, w10
        if (ArmCondition.GE) goto B104;
        // cmp w8, w11
        if (ArmCondition.HS) goto B106;
        if (x11 == 0) goto B7;
        // cmp w8, w10
        if (ArmCondition.HS) goto B106;
        goto B15;

    B73:
        // cmp w8, w10
        if (ArmCondition.HS) goto B106;

    B15:
        if (x10 == 0) goto B69;
        // cmp w9, w10
        if (ArmCondition.GE) goto B6;
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B106;
        if (x8 == 0) goto B69;
        // cmp w9, w10
        if (ArmCondition.HS) goto B106;
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B76;
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B73;

    B76:
        if ((w9 & (1UL << 0)) == 0) goto B80;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        // cmp w9, w10
        if (ArmCondition.HS) goto B106;
        if (x8 != 0) goto B36;
        goto B69;

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;

    B36:
        if (x8 == 0) goto B69;
        // cmp w9, w10
        if (ArmCondition.HS) goto B106;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Live.ModelUtility.CreateMusicItemModel(/* … */);
        if (x8 == 0) goto B69;
        if (x20 == 0) goto B69;
        if (x0 == 0) goto B69;
        Core.MusicItemModel.Setup(/* … */);
        Core.MusicItemModel.SetUseNonDefaultShader(/* … */);
        Core.MusicItemModel.set_FormationId(/* … */);
        if (x0 == 0) goto B69;
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B50:
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B73;
        _ = UnityEngine.Component.gameObject;
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B73;

    B55:
        // cmp w8, #0
        if (ArmCondition.GT) goto B69;

    B104:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B60;
        Rendering.SekaiMusicItemSettings.ClearTransparentMusicItem(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B91;
        goto B68;

    B60:
        UnresolvedCall();
        Rendering.SekaiMusicItemSettings.ClearTransparentMusicItem(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;

    B91:
        if (x19 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B68;
        goto B65;

    B92:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        // cmp w20, w8
        if (ArmCondition.GE) goto B68;

    B65:
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B92;
        UnresolvedCall();
        goto B92;

    B68:
        return;

    B69:
        UnresolvedCall();

    B106:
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

    protected override void set_TimelineBindingObject(Dictionary<string, Object> value)
    {
        TailCall(Unresolved);
    }

}
