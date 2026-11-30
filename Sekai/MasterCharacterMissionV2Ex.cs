// Sekai.MasterCharacterMissionV2Ex
namespace Sekai;

class MasterCharacterMissionV2Ex
{
    public MasterCharacterMissionV2Ex()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public CharacterMissionType get_CharacterMissionExType()
    {
        return Result();
    }

    public CharacterMissionType get_CharacterMissionType()
    {
        return Result();
    }

    private void set_CharacterMissionExType(CharacterMissionType value)
    {
        return;
    }

    private void set_CharacterMissionType(CharacterMissionType value)
    {
        return;
    }

}
