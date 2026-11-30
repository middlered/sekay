// Sekai.UserCharacterMissionV2
namespace Sekai;

class UserCharacterMissionV2
{
    public UserCharacterMissionV2()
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

}
