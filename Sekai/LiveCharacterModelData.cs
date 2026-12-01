// Sekai.LiveCharacterModelData
namespace Sekai;

class LiveCharacterModelData
{
    static LiveCharacterModelData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public LiveCharacterModelData(CharacterInfo characterInfo)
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
        CallConstructor<System.Object>(/* … */);
        // cmp w21, #0x1b
        if (ArmCondition.LT) goto B13;
        // cmp w21, #0x20
        if (ArmCondition.LO) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B6:
        if (w8 == 0) goto B25;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        // cmp w21, #0x15
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B27;
        _ = MasterGameCharacterUnit.UnitType;
        if (x20 == 0) goto B27;
        UserDataManager.GetCharacterCostume3D(/* … */);
        goto B22;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);

    B22:
        LiveCharacterModelData.SetCostumeParts(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B27:
        UnresolvedCall();
    }

    public LiveCharacterModelData(MasterCharacter3D masterCharacter3D, bool isSameHeight = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B11;
        MasterCharacter3D.GetUnitType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        if (x23 == 0) goto B11;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        if (x23 == 0) goto B11;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        if (x22 == 0) goto B11;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public LiveCharacterModelData(MasterGameCharacter character, string hairAssetbundleName, string bodyAssetbundleName, string accessoryAssetbundleName, string colorAssetbundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleNames.GetLiveCharacterColorTextureName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B25;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x21 == 0) goto B25;
        System.String.Substring(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();

    B17:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetLiveHeadOptionalColorTextureName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B24;
        if (x0 == 0) goto B25;
        TailCall(Unresolved);

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    public LiveCharacterModelData(int characterId, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        TailCall(Sekai.LiveCharacterModelData.SetCostumeParts);

    B6:
        UnresolvedCall();
    }

    public LiveCharacterModelData(int characterId, UnitType unitType, int bodyCostume3DId, int hairCostume3DId, int accessoryCostume3DId, bool isSameHeight = false, int cardId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = MasterCostume3DDataModel.Id;
        if (x25 == 0) goto B13;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = MasterCostume3DDataModel.Id;
        if (x24 == 0) goto B13;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = MasterCostume3DDataModel.Id;
        if (x23 == 0) goto B13;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCard(/* … */);
        TailCall(Unresolved);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public LiveCharacterModelData(int characterId, int bodyCostume3DId, UnitType bodyModelUnit, int hairCostume3DId, UnitType hairModelUnit, int accessoryCostume3DId, UnitType accessoryModelUnit, bool isSameHeight = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterCostume3DDataModel.Id;
        if (x25 == 0) goto B10;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterCostume3DDataModel.Id;
        if (x23 == 0) goto B10;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B10;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public LiveCharacterModelData(int characterId, int cardId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCard(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        TailCall(Sekai.LiveCharacterModelData.SetCostumeParts);

    B12:
        UnresolvedCall();
    }

    public LiveCharacterModelData DeepCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterCostume3DDataModel.Id;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterCostume3DDataModel.Id;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterCostume3DDataModel.Id;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public List<string> GetAssetBundleNames()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B62;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (x8 == 0) goto B62;

    B6:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B62;
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        AssetBundleNames.GetLiveHeadOptionalModelName(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        if (x8 == 0) goto B62;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetLiveHeadOptionalColorTextureName(/* … */);
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B62;
        if (x9 == 0) goto B62;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        if (x20 == 0) goto B62;
        goto B52;

    B23:
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B62;
        // cmp w8, #1
        if (x20 == 0) goto B41;
        if (ArmCondition.LT) goto B52;
        goto B32;

    B68:
        // cmp w27, w8
        if (ArmCondition.GE) goto B51;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x23 == 0) goto B62;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;
        if (w8 == 0) goto B39;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;
        goto B40;

    B39:
        UnresolvedCall();
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;

    B40:
        UnresolvedCall();
        goto B68;

    B41:
        if (ArmCondition.LT) goto B62;
        goto B45;

    B43:
        System.String.Equals(/* … */);
        if (w0 == 0) goto B62;

    B70:
        // cmp w27, w8
        if (ArmCondition.GE) goto B51;

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x23 == 0) goto B62;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;
        if (w8 != 0) goto B43;
        UnresolvedCall();
        goto B43;

    B51:
        if (x20 == 0) goto B62;

    B52:
        UnresolvedCall();
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        AssetBundleNames.GetLiveCharacterBodyModelName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B62;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        AssetBundleNames.GetLiveCharacterColorTextureName(/* … */);
        UnresolvedCall();

    B61:
        return Result();

    B62:
        UnresolvedCall();
    }

    private void SetCostumeParts(UserCharacterCostume3D userCharacterLiveCostume)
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
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CostumeUtility.SafeGetBodyCostume(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CostumeUtility.SafeGetHairCostume(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CostumeUtility.SafeGetAccessoryCostume(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B7:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCostume3DModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        goto B10;

    B20:
        UnresolvedCall();
    }

    public MasterCostume3DDataModel get_AccessoryCostume()
    {
        return Result();
    }

    public MasterCostume3DModel get_AccessoryCostumeModel()
    {
        return Result();
    }

    public MasterCostume3DDataModel get_BodyCostume()
    {
        return Result();
    }

    public MasterCostume3DModel get_BodyCostumeModel()
    {
        return Result();
    }

    public MasterCard get_Card()
    {
        return Result();
    }

    public MasterGameCharacter get_Character()
    {
        return Result();
    }

    public MasterCharacter3D get_Character3D()
    {
        return Result();
    }

    public MasterCostume3DDataModel get_HairCostume()
    {
        return Result();
    }

    public MasterCostume3DModel get_HairCostumeModel()
    {
        return Result();
    }

    public bool get_IsSameHeight()
    {
        return Result();
    }

    public void set_AccessoryCostume(MasterCostume3DDataModel value)
    {
        TailCall(Unresolved);
    }

    public void set_AccessoryCostumeModel(MasterCostume3DModel value)
    {
        TailCall(Unresolved);
    }

    public void set_BodyCostume(MasterCostume3DDataModel value)
    {
        TailCall(Unresolved);
    }

    public void set_BodyCostumeModel(MasterCostume3DModel value)
    {
        TailCall(Unresolved);
    }

    public void set_Card(MasterCard value)
    {
        TailCall(Unresolved);
    }

    public void set_Character(MasterGameCharacter value)
    {
        TailCall(Unresolved);
    }

    public void set_Character3D(MasterCharacter3D value)
    {
        TailCall(Unresolved);
    }

    public void set_HairCostume(MasterCostume3DDataModel value)
    {
        TailCall(Unresolved);
    }

    public void set_HairCostumeModel(MasterCostume3DModel value)
    {
        TailCall(Unresolved);
    }

    public void set_IsSameHeight(bool value)
    {
        return;
    }

}
