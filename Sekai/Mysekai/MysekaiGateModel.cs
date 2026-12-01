// Sekai.Mysekai.MysekaiGateModel
namespace Sekai.Mysekai;

class MysekaiGateModel
{
    public MysekaiGateModel(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiGateByUnitType(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiGateModel.SetupMasterData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUserMysekaiGateById(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateModel.InitializeAllProperties);

    B6:
        UnresolvedCall();
    }

    public MysekaiGateModel(UserMysekaiGate userMysekaiGate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<System.Object>(/* … */);
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMysekaiGateById(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiGateModel.SetupMasterData(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateModel.InitializeAllProperties);

    B7:
        UnresolvedCall();
    }

    public MysekaiGateModel(int mysekaiGateId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiGateById(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiGateModel.SetupMasterData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUserMysekaiGateById(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateModel.InitializeAllProperties);

    B6:
        UnresolvedCall();
    }

    public MysekaiGateSkinModel GetDefaultGateSkinModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public float GetElapsedTime()
    {
        _ = UnityEngine.Time.time;
        return Result();
    }

    private void InitializeAllProperties()
    {
        // cmp x8, #0
        if (x8 == 0) goto B2;

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        Mysekai.MysekaiGateModel.InitializeGateLevelProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeMaterialProperties(/* … */);
        goto B5;

    B4:
        Mysekai.MysekaiGateModel.InitializeLevellessDefaults(/* … */);

    B5:
        Mysekai.MysekaiGateModel.InitializeVisitCharacterProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeSkinProperties(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateModel.SetupInInvitation);
    }

    private void InitializeBasicProperties()
    {
        // cmp x8, #0
        if (x8 == 0) goto B2;

    B2:
        return;
    }

    private void InitializeGateLevelProperties()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x0 == 0) goto B16;
        MasterDataManager.GetMysekaiGateLevels(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B20;
        return;

    B20:
        if (w8 == 0) goto B22;
        if (x21 != 0) goto B10;
        goto B7;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        System.Math.Min(/* … */);
        // cmp w1, w8
        Mysekai.MysekaiGateUtility.GetPowerBonusRate(/* … */);
        return;

    B24:
        if (w8 != 0) goto B13;
        goto B12;

    B16:
        UnresolvedCall();
    }

    private void InitializeLevellessDefaults()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B4:
        if (w8 == 0) goto B15;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B18;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        goto B5;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;
    }

    private void InitializeMaterialProperties()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMysekaiGateLevel(/* … */);
        if (x0 == 0) goto B21;
        Mysekai.MysekaiGateModel.SetupMaterialGroupModels(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B14;
        goto B7;

    B21:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B23:
        if (w8 == 0) goto B29;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        goto B17;

    B16:

    B17:
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B13:
        UnresolvedCall();
    }

    private void InitializeSkinProperties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Mysekai.MysekaiGateModel.GetDefaultGateSkinModel(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B9:
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w21, #0
        if (ArmCondition.LE) goto B6;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateSkinModel>(/* … */);
        goto B7;

    B5:

    B6:
        Mysekai.MysekaiGateModel.GetDefaultGateSkinModel(/* … */);

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B8:
        TailCall(Unresolved);
    }

    private void InitializeVisitCharacterProperties()
    {
        // Generated implementations: 4, 284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        Mysekai.MysekaiGateUtility.GetShuffleGateCharacterVisitCountRateDictionary(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B33;
        if (w8 == 0) goto B34;
        if (x21 != 0) goto B38;
        goto B35;

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMysekaiGateLevel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiGateCharacterVisitCountRate(/* … */);
        if (x0 == 0) goto B14;
        _ = ApiData.MasterMysekaiGateCharacterVisitCountRate.VisitCharacterCount;
        Mysekai.MysekaiGateUtility.GetCharacterVisitCountRateDictionary(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiGateCharacterLottery(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B54;
        if (x1 != 0) goto B56;
        goto B55;

    B33:
        goto B44;

    B34:
        UnresolvedCall();
        if (x21 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiGateCharacterLottery(/* … */);
        if (w8 == 0) goto B48;
        if (x21 != 0) goto B52;
        goto B49;

    B48:
        UnresolvedCall();
        if (x21 != 0) goto B52;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B53:
        return;

    B54:
        UnresolvedCall();
        if (x1 != 0) goto B56;

    B55:
        if (w10 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    public void ResetPutTime()
    {
        _ = UnityEngine.Time.time;
        return;
    }

    private void SetupInInvitation()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.GetUserMysekaiGateCharacter(/* … */);
        if (x0 == 0) goto B18;
        if (w9 == 0) goto B23;
        if (x20 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B24:
        if (w10 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B16;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B17;

    B16:

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupMasterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        Mysekai.MysekaiGateUtility.IsShuffleGate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B3;
        MasterDataManager.GetMysekaiGateLevels(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        return;

    B2:
        return;

    B3:
        UnresolvedCall();
    }

    private void SetupMaterialGroupModels(MasterMysekaiGateLevel mysekaiGateLevel)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B42:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B7:
        UnresolvedCall();

    B43:

    B44:
        TailCall(Unresolved);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiGateMaterialGroups(/* … */);
        if (w8 == 0) goto B18;
        if (x21 != 0) goto B22;
        goto B19;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B43;

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B23:
        UnresolvedCall();
        goto B40;

    B24:
        UnresolvedCall();
        goto B40;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupUserData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUserMysekaiGateById(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateModel.InitializeAllProperties);

    B6:
        UnresolvedCall();
    }

    public void SetupUserData(UserMysekaiGate userMysekaiGate)
    {
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateModel.InitializeAllProperties);
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public Dictionary<int, float> get_CharacterVisitCountRateDictionary()
    {
        return Result();
    }

    public int get_CurrentGateLevel()
    {
        return Result();
    }

    public int get_GameCharacterUnitIdInInvitation()
    {
        return Result();
    }

    public string get_GateName()
    {
        return Result();
    }

    public bool get_HasLevel()
    {
        return Result();
    }

    public bool get_HasSetupOnce()
    {
        return Result();
    }

    public bool get_InInvitation()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsAbleToLevelUp()
    {
        return Result();
    }

    public bool get_IsEnoughMaterial()
    {
        return Result();
    }

    public bool get_IsMaxLevel()
    {
        return Result();
    }

    public bool get_IsSettingArea()
    {
        return Result();
    }

    public bool get_IsShuffleGate()
    {
        return Result();
    }

    private MasterMysekaiGate get_MasterMysekaiGate()
    {
        return Result();
    }

    public MysekaiGateMaterialGroupModel[] get_MaterialGroupModels()
    {
        return Result();
    }

    public int get_MaxGateLevel()
    {
        return Result();
    }

    public int get_MysekaiGateId()
    {
        return Result();
    }

    public int get_MysekaiGateSkinId()
    {
        return Result();
    }

    public MysekaiGateSkinModel get_MysekaiGateSkinModel()
    {
        return Result();
    }

    public int get_NextGateLevel()
    {
        return Result();
    }

    public float get_PowerBonusRate()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private UserMysekaiGate get_UserMysekaiGate()
    {
        return Result();
    }

    public int get_VisitCharacterCount()
    {
        return Result();
    }

    public int[] get_VisitGameCharacterUnitIdArray()
    {
        return Result();
    }

    private void set_AssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterVisitCountRateDictionary(Dictionary<int, float> value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentGateLevel(int value)
    {
        return;
    }

    private void set_GameCharacterUnitIdInInvitation(int value)
    {
        return;
    }

    private void set_GateName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_HasLevel(bool value)
    {
        return;
    }

    private void set_HasSetupOnce(bool value)
    {
        return;
    }

    private void set_IsAbleToLevelUp(bool value)
    {
        return;
    }

    private void set_IsEnoughMaterial(bool value)
    {
        return;
    }

    private void set_IsMaxLevel(bool value)
    {
        return;
    }

    private void set_IsSettingArea(bool value)
    {
        return;
    }

    private void set_IsShuffleGate(bool value)
    {
        return;
    }

    private void set_MaterialGroupModels(MysekaiGateMaterialGroupModel[] value)
    {
        TailCall(Unresolved);
    }

    private void set_MaxGateLevel(int value)
    {
        return;
    }

    private void set_MysekaiGateId(int value)
    {
        return;
    }

    private void set_MysekaiGateSkinId(int value)
    {
        return;
    }

    private void set_MysekaiGateSkinModel(MysekaiGateSkinModel value)
    {
        TailCall(Unresolved);
    }

    private void set_NextGateLevel(int value)
    {
        return;
    }

    private void set_PowerBonusRate(float value)
    {
        return;
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

    private void set_UserMysekaiGate(UserMysekaiGate value)
    {
        TailCall(Unresolved);
    }

    private void set_VisitCharacterCount(int value)
    {
        return;
    }

    private void set_VisitGameCharacterUnitIdArray(int[] value)
    {
        TailCall(Unresolved);
    }

}
