// Sekai.UserCharacterMissionV2Status
namespace Sekai;

class UserCharacterMissionV2Status
{
    public UserCharacterMissionV2Status()
    {
        TailCall(System.Object..ctor);
    }

    public MissionStatus get_MissionStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
