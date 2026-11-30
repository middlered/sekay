// Sekai.MasterLiveMissionPath
namespace Sekai;

class MasterLiveMissionPath
{
    public MasterLiveMissionPath()
    {
        TailCall(System.Object..ctor);
    }

    public void ExtensionSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterLiveMissionPeriods(/* … */);
        if (x0 == 0) goto B29;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TimeUtility.TimestampToDateTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterLiveMissionPeriods(/* … */);
        if (x0 == 0) goto B29;
        TimeUtility.TimestampToDateTime(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public int get_AccessoryCostume3dId1()
    {
        return Result();
    }

    public int get_AccessoryCostume3dId2()
    {
        return Result();
    }

    public int get_BodyCostume3dId1()
    {
        return Result();
    }

    public int get_BodyCostume3dId2()
    {
        return Result();
    }

    public int get_CharacterId1()
    {
        return Result();
    }

    public int get_CharacterId2()
    {
        return Result();
    }

    public UnitType get_CharacterUnitType1()
    {
        return Result();
    }

    public UnitType get_CharacterUnitType2()
    {
        return Result();
    }

    public DateTime get_EndMissionTime()
    {
        return Result();
    }

    public int get_HairCostume3dId1()
    {
        return Result();
    }

    public int get_HairCostume3dId2()
    {
        return Result();
    }

    public DateTime get_StartMissionTime()
    {
        return Result();
    }

    public void set_AccessoryCostume3dId1(int value)
    {
        return;
    }

    public void set_AccessoryCostume3dId2(int value)
    {
        return;
    }

    public void set_BodyCostume3dId1(int value)
    {
        return;
    }

    public void set_BodyCostume3dId2(int value)
    {
        return;
    }

    public void set_CharacterId1(int value)
    {
        return;
    }

    public void set_CharacterId2(int value)
    {
        return;
    }

    public void set_CharacterUnitType1(UnitType value)
    {
        return;
    }

    public void set_CharacterUnitType2(UnitType value)
    {
        return;
    }

    public void set_EndMissionTime(DateTime value)
    {
        return;
    }

    public void set_HairCostume3dId1(int value)
    {
        return;
    }

    public void set_HairCostume3dId2(int value)
    {
        return;
    }

    public void set_StartMissionTime(DateTime value)
    {
        return;
    }

}
