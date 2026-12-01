// Sekai.Core.Setup3DUtility.SetupLightUtility
namespace Sekai.Core.Setup3DUtility;

class SetupLightUtility
{
    public static void BindCharacterPartsAmbientLight(Dictionary<string, Object> timelineBindingObj, CharacterModel characterModel, int characterId, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        System.Int32.ToString(/* … */);
        // cmp w21, #0
        System.String.Concat(/* … */);
        if (x20 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private static GameObject LoadModel(GameObject prefab, Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B11;

    B4:
        TailCall(UnityEngine.Object.Instantiate<object>);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x20 == 0) goto B12;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        goto B4;

    B12:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiAmbientLight(Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateAmbientLight(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnityEngine.Object.set_name(/* … */);
        TailCall(UnityEngine.Component.get_gameObject);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateAmbientLight(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiCharacterAmbientLight(Transform root, int formationId, int trackCharacterNumber, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.GraphicsUtility.CreateCharacterAmbientLight(/* … */);
        Core.Setup3DUtility.TimelineTrackNames.GetCharacterAmbientLightName(/* … */);
        if (x22 == 0) goto B7;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        return Result();

    B7:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiCharacterRimLight(Transform root, int formationId, int trackCharacterNumber, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.GraphicsUtility.CreateCharacterRimLight(/* … */);
        Core.Setup3DUtility.TimelineTrackNames.GetCharacterRimLightName(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        Core.SekaiCharacterRimLight.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        return Result();

    B12:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiDirectionalLight(Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateDirectionalLight(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnityEngine.Object.set_name(/* … */);
        TailCall(UnityEngine.Component.get_gameObject);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateDirectionalLight(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiFlareLight(Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateFlareLight(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnityEngine.Object.set_name(/* … */);
        TailCall(UnityEngine.Component.get_gameObject);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateFlareLight(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiGlobalCharacterShadowLight(Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateGlobalCharacterShadowLight(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnityEngine.Object.set_name(/* … */);
        TailCall(UnityEngine.Component.get_gameObject);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateGlobalCharacterShadowLight(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiGlobalSettingsModel(Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateGlobalSettings(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnityEngine.Object.set_name(/* … */);
        TailCall(UnityEngine.Component.get_gameObject);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateGlobalSettings(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static GameObject LoadSekaiGlobalSpotLight(Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateGlobalSpotLight(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnityEngine.Object.set_name(/* … */);
        TailCall(UnityEngine.Component.get_gameObject);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateGlobalSpotLight(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static RenderStagePointLight LoadStagePointLight(Transform root, int lightId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateStagePointLight(/* … */);
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateStagePointLight(/* … */);
        if (x0 == 0) goto B8;

    B6:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B8;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static void SetupAndBindLights(SetupType.Setup3DType setupType, MusicVideoData mvData, RuntimeMusicVideoData runtimeMusicVideoData, Dictionary<string, Object> timelineBindingObj, SetupLightUtility.LightCategory[] lightCategories, Transform root, int characterLength = 0, int maxPointLight = 0, int baseStageId = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B150;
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

    B150:
        // cmp w22, #0xc
        if (x20 == 0) goto B130;
        // cmp w10, #1
        // cmp w10, #2
        // cmp w8, #1
        if (ArmCondition.LT) goto B112;
        goto B152;

    B134:
        // cmp x19, x8
        if (ArmCondition.GE) goto B112;

    B152:
        // cmp w8, #4
        if (ArmCondition.GT) goto B163;
        // cmp w8, #1
        if (ArmCondition.LE) goto B177;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #4
        if (ArmCondition.NE) goto B199;
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B199;
        if (x0 == 0) goto B118;

    B28:
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B30:
        if (x28 == 0) goto B130;
        if (x8 == 0) goto B130;
        // cmp x25, x9
        if (ArmCondition.HS) goto B124;
        // cmp w28, #0
        goto B36;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B35:

    B36:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiCharacterRimLight(/* … */);
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B160;
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B160:
        // cmp x25, x8
        if (ArmCondition.HS) goto B124;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        if (x24 == 0) goto B130;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x8, x25
        if (ArmCondition.NE) goto B28;
        goto B199;

    B163:
        // cmp w8, #6
        if (ArmCondition.LE) goto B180;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B72;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B194;
        // cmp w8, #9
        if (ArmCondition.NE) goto B199;
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B97;
        if (x24 == 0) goto B114;

    B168:
        if ((w8 & (1UL << 0)) == 0) goto B172;
        if (w8 == 0) goto B173;

    B170:
        Core.GraphicsUtility.CreateStagePointLight(/* … */);
        if (x0 != 0) goto B174;
        goto B130;

    B172:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B170;

    B173:
        UnresolvedCall();
        Core.GraphicsUtility.CreateStagePointLight(/* … */);
        if (x0 == 0) goto B130;

    B174:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B130;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.Object.name;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x27 == 0) goto B130;
        UnresolvedCall();
        if (x0 == 0) goto B113;
        // cmp x20, x8
        if (ArmCondition.HS) goto B124;
        UnresolvedCall();
        // cmp x8, x20
        if (ArmCondition.NE) goto B168;

    B97:
        goto B199;

    B177:
        if (w8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B199;
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiAmbientLight(/* … */);
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B130;
        goto B191;

    B180:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B43;
        // cmp w8, #6
        if (ArmCondition.NE) goto B199;
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiGlobalCharacterShadowLight(/* … */);
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        goto B101;

    B13:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiGlobalSettingsModel(/* … */);
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B130;
        if (x24 == 0) goto B130;
        goto B198;

    B43:
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B199;

    B45:
        if (w8 == 0) goto B52;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;

    B47:
        if (x28 == 0) goto B130;
        if (x8 == 0) goto B130;
        // cmp x25, x9
        if (ArmCondition.HS) goto B124;
        // cmp w21, #0
        if ((w8 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B47;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        Core.GraphicsUtility.CreateCharacterAmbientLight(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
        if ((w21 & (1UL << 0)) == 0) goto B61;
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:
        System.String.Format(/* … */);
        if (x28 == 0) goto B130;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B130;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B130;
        if (x23 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B113;

    B68:
        // cmp x25, x8
        if (ArmCondition.HS) goto B124;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        if (x24 == 0) goto B130;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x8, x25
        if (ArmCondition.NE) goto B45;
        goto B199;

    B20:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiDirectionalLight(/* … */);
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B130;

    B191:
        goto B143;

    B72:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiGlobalCharacterShadowLight(/* … */);
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x24 == 0) goto B130;
        goto B198;

    B23:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiGlobalSpotLight(/* … */);
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B130;
        goto B143;

    B194:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiFlareLight(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B196;
        if (w8 == 0) goto B98;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B196;

    B195:
        if (x25 == 0) goto B130;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B130;
        UnityEngine.Transform.set_localPosition(/* … */);
        goto B100;

    B98:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B195;

    B196:
        if (x25 == 0) goto B130;

    B100:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B101:
        _ = UnityEngine.Object.name;
        if (x24 == 0) goto B130;

    B198:

    B143:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B199:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoLightModel>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();

    B106:
        if (x0 == 0) goto B130;
        Live.Model.MusicVideoModel.RegisterMainLightModel(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B204;
        if ((w8 & (1UL << 0)) != 0) goto B203;
        UnresolvedCall();

    B203:
        if (x0 == 0) goto B130;
        Live.Model.MusicVideoModel.RegisterCutInLightModel(/* … */);
        goto B134;

    B204:
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        if (x0 == 0) goto B130;
        Live.Model.MusicVideoModel.RegisterMainLightModel(/* … */);
        goto B134;

    B112:
        return;

    B113:
        UnresolvedCall();
        UnresolvedCall();

    B114:
        if ((w8 & (1UL << 0)) == 0) goto B125;
        if (w8 == 0) goto B126;

    B116:
        Core.GraphicsUtility.CreateStagePointLight(/* … */);
        if (x0 != 0) goto B127;
        goto B130;

    B118:
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B205;
        if (x8 == 0) goto B130;
        if (x8 == 0) goto B130;
        if (w9 != 0) goto B206;

    B124:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B116;

    B126:
        UnresolvedCall();
        Core.GraphicsUtility.CreateStagePointLight(/* … */);
        if (x0 == 0) goto B130;

    B127:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B130;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.Object.name;
        UnresolvedCall();

    B205:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiCharacterRimLight(/* … */);
        if (x0 != 0) goto B132;

    B130:
        UnresolvedCall();

    B206:
        Core.Setup3DUtility.SetupLightUtility.LoadSekaiCharacterRimLight(/* … */);
        if (x0 == 0) goto B130;

    B132:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
    }

    public static void SetupAndBindLights(SetupType.Setup3DType setupType, RuntimeMusicVideoData runtimeMusicVideoData, Dictionary<string, Object> timelineBindingObj, SetupLightUtility.LightCategory[] lightCategories, Transform root, int characterLength = 0, int maxPointLight = 0, int baseStageId = 1)
    {
        Core.Setup3DUtility.SetupLightUtility.SetupAndBindLights(/* … */);
        return;
    }

}
