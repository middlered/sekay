// Sekai.ScenarioLive2dResourceManager
namespace Sekai;

class ScenarioLive2dResourceManager
{
    public ScenarioLive2dResourceManager()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddCantUnloadCharacter2dId(int character2dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public ScenarioModelView ChangeCostume(int characterId, string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScenarioLive2dResourceManager.Unload(/* … */);
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public ScenarioModelView[] GetAllCharacters()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private void InitPoolSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        _ = ClientConfig.Scenario.LoadCharacterPoolSize;
        // cmp w0, #0
        if (ArmCondition.LE) goto B7;

    B2:
        return;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.Scenario.LoadCharacterPoolSize;
        // cmp w0, #0
        if (ArmCondition.GT) goto B2;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 == 0) goto B9;
        UnityEngine.Debug.LogError(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Debug.LogError(/* … */);
        return;
    }

    public void Initialize()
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

    B2:
        ScenarioLive2dResourceManager.InitPoolSize(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsLoadedAndInstantiateCharacter(int characterId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public bool IsLoadedCharacterFromAssetBundle(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public ScenarioModelView LoadCharacter(int characterId)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B48;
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

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        goto B34;

    B6:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (w8 == 0) goto B55;
        if ((w8 & (1UL << 0)) == 0) goto B56;

    B52:
        if (w8 == 0) goto B57;

    B53:
        if (x0 != 0) goto B37;
        goto B35;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B56:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B57:
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B37:
        Live2D.Live2DManager.GetModelLoader(/* … */);
        ScenarioLive2dResourceManager.LoadModelFromAB(/* … */);
        if (x21 == 0) goto B35;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B62;
        if (w8 == 0) goto B63;

    B60:
        if (x0 != 0) goto B64;
        goto B35;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B63:
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B64:
        Live2D.Live2DManager.GetMotionLoader(/* … */);
        ScenarioLive2dResourceManager.LoadMotionModelFromAB(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B68;
        if (w8 == 0) goto B69;

    B66:
        if (x0 != 0) goto B18;
        goto B35;

    B68:
        UnresolvedCall();
        if (w8 != 0) goto B66;

    B69:
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B18:
        Live2D.Live2DManager.InstantiateModel<object>(/* … */);
        if (x0 == 0) goto B35;
        Live2D.ScenarioModel.SetupMotionOnDemand(/* … */);
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B35;
        Live2D.ScenarioModel.ChangeMotionForce(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        CallIndirect(x9);

    B25:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B28;

    B27:

    B28:
        ScenarioLive2dResourceManager.LoadLive2dModel(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        ScenarioLive2dResourceManager.SetUpScenarioModelView(/* … */);
        ScenarioLive2dResourceManager.RestoreModelEffects(/* … */);
        if (x22 == 0) goto B35;
        // cmp w8, w9
        if (ArmCondition.LT) goto B45;
        ScenarioLive2dResourceManager.RemoveOldOnceFromPool(/* … */);

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B35;
        UnresolvedCall();

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    private GameObject LoadLive2dModel(MasterCharacter2D character2d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        CP.GameObjectUtility.Instantiate(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x20 == 0) goto B5;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B6;

    B4:
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B5:
        System.String.Concat(/* … */);
        if (x19 != 0) goto B4;

    B6:
        UnresolvedCall();
    }

    private string LoadModelBundleName(int characterId, string resourceKey)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B24;
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w9 != 0) goto B19;
        goto B18;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.AssetBundleNames.GetLive2DModelName);

    B17:
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:

    B23:
        AssetBundleNames.GetLive2DModelName(/* … */);
        return Result();

    B24:
        UnresolvedCall();
    }

    private void LoadModelFromAB(Live2DModelLoader modelLoader, int characterId, string resourceKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B24;
        if (x20 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B11;
        ScenarioLive2dResourceManager.LoadModelBundleName(/* … */);
        goto B3;

    B24:
        ScenarioLive2dResourceManager.LoadModelBundleName(/* … */);
        if (x20 == 0) goto B12;

    B3:
        Live2D.Live2DModelLoader.LoadAssetBundle(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (x19 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadMotionModelFromAB(Live2DMotionLoader motionLoader, string motionAssetName, string motionKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B24;
        if (x20 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B26;

    B24:
        System.String.Format(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetLive2DMotionName(/* … */);
        if (x20 == 0) goto B14;
        Live2D.Live2DMotionLoader.LoadAssetBundleSimple(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(CP.LogUtility.LogError);

    B26:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PreLoadCharacters(ScenarioSceneData scenario)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B7;

    B20:
        // cmp x21, x8
        if (ArmCondition.GE) goto B16;

    B7:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w27 == 0) goto B13;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B14;

    B11:
        if (x0 != 0) goto B15;
        goto B17;

    B13:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;

    B14:
        ScenarioCharacterResourceSet.GetExceptionCostumeKey(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B15:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B20;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void RemoveCantUnloadCharacter2dId(int character2dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void RemoveOldOnceFromPool()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B9;
        goto B6;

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
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = Live2D.Live2DModel.CurrentFacialName;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = Live2D.Live2DModel.CurrentMotionName;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<ScenarioLive2dResourceHistory>(/* … */);
        if (x8 == 0) goto B23;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B20;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B22;

    B20:
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B22:
        ScenarioLive2dResourceManager.Unload(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void RestoreModelEffects(ScenarioModelView scenarioModelView, ScenarioModelView.ModelEffectType effectType, List<ScenarioLive2dResourceHistoryEffect> scenarioEffects)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.HI) goto B5;
        if (x19 == 0) goto B20;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);

    B5:
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B17;

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        Live2D.ScenarioModelView.AttachModelScenarioEffect(/* … */);
        goto B9;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B21;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B28;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RestoreMotionDataFromHistory(ScenarioModel model, ScenarioLive2dResourceHistory history)
    {
        if (x2 == 0) goto B5;
        if (x1 == 0) goto B5;
        Live2D.ScenarioModel.ChangeMotionForce(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void SetAmbientColor(ScenarioModelView.AmbientColorType ambientColorType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        Live2D.ScenarioModelView.SetAmbientColor(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetUpScenarioModelView(ScenarioModelView scenarioModelView, MasterCharacter2D character2d, string resourceKey, ScenarioModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B5;
        if (x19 == 0) goto B5;
        Live2D.ScenarioModelView.SetUp(/* … */);
        Live2D.Live2DModelView<object>.SetOpacity(/* … */);
        Live2D.ScenarioModelView.set_CurrentDisplayStatus(/* … */);
        TailCall(Sekai.Live2D.ScenarioModelView.SetAmbientColor);

    B5:
        UnresolvedCall();
    }

    public void SetupFirstCostume(int characterId, string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Unload(int characterId)
    {
        // Generated implementations: 4, 256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B19;
        if (x8 == 0) goto B20;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = Live2D.Live2DModel.CurrentFacialName;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = Live2D.Live2DModel.CurrentMotionName;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<ScenarioLive2dResourceHistory>(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B24;

    B14:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B24:
        UnresolvedCall();
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B20;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (w8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B43:
        if (w8 == 0) goto B48;

    B44:
        if (x0 != 0) goto B32;
        goto B20;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B32:
        Live2D.Live2DManager.DestroyModelLoader(/* … */);

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (w8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B51:
        if (w8 == 0) goto B55;

    B52:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B20;
        Live2D.Live2DManager.DestroyMotionLoader(/* … */);

    B19:
        return;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B55:
        UnresolvedCall();
        goto B52;

    B20:
        UnresolvedCall();
    }

    public void UnloadAll()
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
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B19;
        System.Array.Clear(/* … */);
        goto B19;

    B18:

    B19:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public ActionSetPlayer get_ActionSetPlayer()
    {
        return Result();
    }

    public ScreenLayerScenario.PlayScenarioType get_PlayScenarioType()
    {
        return Result();
    }

    public void set_ActionSetPlayer(ActionSetPlayer value)
    {
        TailCall(Unresolved);
    }

    public void set_PlayScenarioType(ScreenLayerScenario.PlayScenarioType value)
    {
        return;
    }

}
