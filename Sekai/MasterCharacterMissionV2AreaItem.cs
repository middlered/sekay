// Sekai.MasterCharacterMissionV2AreaItem
namespace Sekai;

class MasterCharacterMissionV2AreaItem
{
    public MasterCharacterMissionV2AreaItem()
    {
        TailCall(System.Object..ctor);
    }

    public CharacterMissionType get_CharacterMissionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public UnitType get_UnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
