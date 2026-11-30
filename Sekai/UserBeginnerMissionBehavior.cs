// Sekai.UserBeginnerMissionBehavior
namespace Sekai;

class UserBeginnerMissionBehavior
{
    public UserBeginnerMissionBehavior()
    {
        TailCall(System.Object..ctor);
    }

    public BeginnerMissionBehaviorType get_BeginnerMissionBehaviorType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
