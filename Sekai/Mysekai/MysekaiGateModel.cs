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
        if (x8 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiGateModel.SetupUserData);

    B6:
        UnresolvedCall();
    }

    public MysekaiGateModel(UserMysekaiGate userMysekaiGate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMysekaiGateById(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiGateModel.SetupUserData);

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
        if (x8 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiGateModel.SetupUserData);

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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMysekaiGateLevels(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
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
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        System.Math.Min(/* … */);
        // cmp w1, w8
        Mysekai.MysekaiGateUtility.GetPowerBonusRate(/* … */);
        return;

    B14:
        if (w8 != 0) goto B13;
        goto B12;

    B16:
        UnresolvedCall();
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMysekaiGateLevel(/* … */);
        Mysekai.MysekaiGateModel.SetupMaterialGroupModels(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B14;
        goto B7;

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

    B13:
        UnresolvedCall();
    }

    private void InitializeSkinProperties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void InitializeVisitCharacterProperties()
    {
        // Generated implementations: 2, 60 bytes total.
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
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x1 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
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
        if (x8 == 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B3;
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
        // cmp x8, #0
        if (x8 == 0) goto B5;

    B5:
        Mysekai.MysekaiGateModel.InitializeGateLevelProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeMaterialProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeVisitCharacterProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeSkinProperties(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateModel.SetupInInvitation);

    B6:
        UnresolvedCall();
    }

    public void SetupUserData(UserMysekaiGate userMysekaiGate)
    {
        UnresolvedCall();
        // cmp x8, #0
        if (x8 == 0) goto B2;

    B2:
        Mysekai.MysekaiGateModel.InitializeGateLevelProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeMaterialProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeVisitCharacterProperties(/* … */);
        Mysekai.MysekaiGateModel.InitializeSkinProperties(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateModel.SetupInInvitation);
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
