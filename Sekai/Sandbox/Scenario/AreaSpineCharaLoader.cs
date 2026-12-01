// Sekai.Sandbox.Scenario.AreaSpineCharaLoader
namespace Sekai.Sandbox.Scenario;

class AreaSpineCharaLoader
{
    public AreaSpineCharaLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private string GetCharaResourceId(int character2dId, int costumeGroupId, AreaObjectCharacter.CharacterDirection direction)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        CharacterUtility.IsEnabledFlipDisplay(/* … */);
        // cmp w19, #4
        if (ArmCondition.NE) goto B11;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        TailCall(System.String.Concat);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogError(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private GameObject InstantiateCharaPrefab(int character2dId, AreaDataController areaDataController)
    {
        if (x2 == 0) goto B4;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Object.name;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B4;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool LoadBaseModel(Dictionary<string, CharacterCacheData> chacheMap, bool isV2SpineModel)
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

    B2:
        // cmp w20, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        AssetManager.GetCacheGameObject(/* … */);
        if (w9 == 0) goto B62;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B49;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;

    B7:
        AreaController.GetResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B59;
        CharacterCacheData.LoadBundle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        CharacterCacheData.LoadResource(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B43;

    B13:
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B15:
        if (w8 == 0) goto B53;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B37;

    B21:
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B23:
        if (w8 == 0) goto B40;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B37;

    B29:
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) == 0) goto B64;

    B31:
        if (w8 == 0) goto B65;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:

    B37:
        CP.LogUtility.LogError(/* … */);
        goto B50;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B64:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B43:
        _ = UnityEngine.Component.transform;
        if (x25 == 0) goto B59;
        UnresolvedCall();
        AreaObjectCharacter.BuildSpineModel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        // cmp w20, #0
        AssetManager.AddCacheGameObject(/* … */);
        CharacterCacheData.UnloadTexture(/* … */);
        CharacterCacheData.UnloadBundle(/* … */);
        if (x19 == 0) goto B59;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.Destroy(/* … */);
        UnityEngine.Object.Destroy(/* … */);

    B49:

    B50:
        return Result();

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B59:
        UnresolvedCall();
    }

    private bool LoadCacheData(Dictionary<string, CharacterCacheData> cacheMap, int character2dId, int costumeGroupId, AreaObjectCharacter.CharacterDirection direction)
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
        Sandbox.Scenario.AreaSpineCharaLoader.GetCharaResourceId(/* … */);
        AreaController.GetResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B24;
        CharacterCacheData.LoadBundle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        CharacterCacheData.LoadResource(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B7:
        goto B10;

    B8:
        goto B10;

    B9:

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public void RemoveCharaCache(int character2dId, int costumeGroupId, AreaObjectCharacter.CharacterDirection direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Sandbox.Scenario.AreaSpineCharaLoader.GetCharaResourceId(/* … */);
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    private void SetupCharacter(int character2dId, CharacterCacheData charaAsset, AreaDataController areaDataController, AreaObjectCharacter areaObjectCharacter, string baseCharacterModelName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B5:
        if (w8 == 0) goto B22;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        AssetManager.GetCacheGameObject(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B16:
        if (x19 == 0) goto B27;
        AreaObjectCharacter.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B27;
        TailCall(Sekai.AssetManager.AddCacheGameObject);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B22:
        UnresolvedCall();
        goto B6;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B24:
        if (x25 == 0) goto B27;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B27;
        AreaObjectCharacter.DuplicateSetup(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public GameObject SpawnCharacter(int character2dId, int costumeGroupId, float x, float y, AreaObjectCharacter.CharacterDirection direction, AreaDataController areaDataController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        SpineUtility.IsV2SpineModel(/* … */);
        Sandbox.Scenario.AreaSpineCharaLoader.LoadBaseModel(/* … */);
        if (w0 == 0) goto B11;
        Sandbox.Scenario.AreaSpineCharaLoader.LoadCacheData(/* … */);
        if (w0 == 0) goto B11;
        Sandbox.Scenario.AreaSpineCharaLoader.InstantiateCharaPrefab(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Sandbox.Scenario.AreaSpineCharaLoader.GetCharaResourceId(/* … */);
        if (x26 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w24, #0
        Sandbox.Scenario.AreaSpineCharaLoader.SetupCharacter(/* … */);
        if (x25 == 0) goto B24;
        AreaObjectCharacter.SetCellPosition(/* … */);
        // cmp w20, #2
        if (ArmCondition.GT) goto B32;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B17;
        // cmp w20, #2
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        goto B36;

    B11:
        goto B38;

    B32:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w20, #4
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        goto B20;

    B17:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;

    B36:

    B20:
        UnityEngine.Transform.set_localEulerAngles(/* … */);

    B21:
        if (x19 == 0) goto B24;
        AreaDataController.AttachDynamicObjectEvent(/* … */);

    B38:
        return Result();

    B24:
        UnresolvedCall();
    }

    public Dictionary<string, CharacterCacheData> get_CharaCacheMap()
    {
        return Result();
    }

}
