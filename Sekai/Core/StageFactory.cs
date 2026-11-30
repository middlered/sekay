// Sekai.Core.StageFactory
namespace Sekai.Core;

class StageFactory
{
    public StageFactory()
    {
        TailCall(System.Object..ctor);
    }

    public static Dictionary<string, Texture2D> CreateCutInOverrideTextureDict(int id)
    {
        TailCall(Sekai.Core.MVDataLoader.CreateOverrideTextureDict);
    }

    public static Dictionary<string, Texture2D> CreateOverrideTextureDict(int id, StageInfo stageInfo)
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
        Core.MVDataLoader.CreateOverrideTextureDict(/* … */);
        if (x9 == 0) goto B45;
        if (w8 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;

    B6:
        Core.MVDataLoader.CreateOverrideTextureDict(/* … */);
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B8;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;
        goto B45;

    B35:
        UnresolvedCall();
        goto B47;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();

    B45:
        return Result();

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static GameObject CreatePenlight(PenlightInfo info, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLivePenlightModelName(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public static GameObject[] CreateVirtualLiveDecorations(StageDecorationInfo[] infos, Transform parent)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (x21 == 0) goto B14;
        if (ArmCondition.LT) goto B13;
        goto B7;

    B6:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.GE) goto B13;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetLiveStageDecorationModelName(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B13:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B14:
        if (ArmCondition.LT) goto B22;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetLiveStageDecorationModelName(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Instantiate<object>(/* … */);

    B22:
        UnresolvedCall();
    }

    public static GameObject CreateVirtualLiveExtentionModel(StageModelData stageModelData, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveExtensionModelBundleName(/* … */);
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Instantiate<object>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static GameObject CreateVirtualLiveMusicExtensionModel(VirtualLiveAddonSettings addonSettings, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveMusicExtensionModelBundleName(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Object.Instantiate<object>);

    B10:
        UnresolvedCall();
    }

    public static Dictionary<string, Texture2D> CreateVirtualLiveOverrideTextures(int musicId, StageInfo stageInfo)
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetLiveStageOverrideTextureName(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadAssets<object>(/* … */);
        if (w8 == 0) goto B11;
        if (x20 != 0) goto B15;
        goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        TailCall(System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);
    }

    public static GameObject CreateVirtualLiveStage(StageModelData stageModelData, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetLiveStageModelName(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Instantiate<object>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static GameObject LoadBaseStage(StageInfo stageInfo, string stageName, Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.MVDataLoader.LoadBaseStageObj(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static GameObject LoadHeightFog(int mvId, bool isCutIn, Camera targetCamera, Transform dirLightTransform, Transform rootTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.MVDataLoader.LoadHeightFog(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        Rendering.HeightFogController.Setup(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static GameObject LoadLensFlareManager(Transform root)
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
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.IsExistInstance;
        if (w0 == 0) goto B5;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Component.get_gameObject);

    B5:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);
        Core.MVDataLoader.LoadLensFlareAtlas(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        if (x21 == 0) goto B16;
        UnresolvedCall();
        Rendering.LensFlareManager.Setup(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public static GameObject LoadStageDecoration(int decorationId, string stageName, Transform root, bool worldPositionStays)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.MVDataLoader.LoadStageDecorationObj(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static List<GameObject> LoadStageDecorations(StageDecorationInfo[] stageDecorationInfos, Transform root, int alreadyInstancedCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (x21 == 0) goto B8;
        if (ArmCondition.LT) goto B9;

    B6:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        Core.StageFactory.LoadStageDecoration(/* … */);
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;
        goto B9;

    B8:
        if (ArmCondition.GE) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        Core.StageFactory.LoadStageDecoration(/* … */);
        UnresolvedCall();
    }

    public static void LogOverrideTextureType(MusicVideoData mvData)
    {
        if (x0 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public static GameObject OverrideStageTextures(GameObject stage, Dictionary<string, Texture2D> overrideTextureDict, bool isCutin, Dictionary<string, Texture2D> defaultTextureDict)
    {
        if (w2 == 0) goto B2;
        Core.StageFactory.<OverrideStageTextures>g__OverrideStageTexturesForCutin|3_0(/* … */);
        return Result();

    B2:
        Core.StageFactory.OverrideStageTextures(/* … */);
        return Result();
    }

    public static void OverrideStageTextures(GameObject stage, Dictionary<string, Texture2D> overrideTextureDict, Dictionary<string, Texture2D> defaultTextureDict)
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
        if (x21 == 0) goto B24;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B7;

    B6:
        // cmp w24, w8
        if (ArmCondition.GE) goto B22;

    B7:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B13;

    B11:
        Core.StageFactory.OverrideTexture(/* … */);

    B12:
        // cmp x26, x8
        if (ArmCondition.GE) goto B6;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        // cmp x26, x8
        if (ArmCondition.HS) goto B21;
        Core.StageFactory.OverrideTexture(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B21;
        Core.StageFactory.OverrideTexture(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B21;
        Core.StageFactory.OverrideTexture(/* … */);
        // cmp x26, x8
        if (ArmCondition.LO) goto B11;

    B21:
        UnresolvedCall();

    B22:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        TailCall(Sekai.Core.LiveMonitorManager.Refresh);

    B24:
        UnresolvedCall();
    }

    private static void OverrideTexture(string key, Material material, Dictionary<string, Texture2D> overrideTextureDict, Dictionary<string, Texture2D> defaultTextureDict)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B7;
        UnityEngine.Material.GetTexture(/* … */);
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B7:
        return;

    B8:
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B10:
        if (x23 == 0) goto B16;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        _ = UnityEngine.Object.name;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Material.SetTexture(/* … */);
        if (x19 == 0) goto B7;
        _ = UnityEngine.Object.name;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = UnityEngine.Object.name;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public static bool TryCreateVirtualLiveMcExtension(StageModelData stageModelData, Transform parent, out GameObject extension)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B13;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveMcExtensionBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);

    B12:
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public static void UnloadDecoration(StageDecorationInfo[] infos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveStageDecorationModelName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetManager.Dispose(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public static void UnloadPenlight(PenlightInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLivePenlightModelName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        UnresolvedCall();
    }

    public static void UnloadStage(MusicVideoData mvData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetLiveStageModelName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void UnloadVirtualLiveDecorations(StageDecorationInfo[] infos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveStageDecorationModelName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetManager.Dispose(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public static void UnloadVirtualLiveExtentionModel(StageModelData stageModelData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveExtensionModelBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void UnloadVirtualLiveMusicExtensionModel(VirtualLiveAddonSettings addonSettings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveMusicExtensionModelBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B7:
        UnresolvedCall();
    }

    public static void UnloadVirtualLiveOverrideTextures(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLiveStageOverrideTextureName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        UnresolvedCall();
    }

    public static void UnloadVirtualLiveStage(StageModelData stageModelData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetLiveStageModelName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
