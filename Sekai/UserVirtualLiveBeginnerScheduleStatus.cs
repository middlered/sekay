// Sekai.UserVirtualLiveBeginnerScheduleStatus
namespace Sekai;

class UserVirtualLiveBeginnerScheduleStatus
{
    public UserVirtualLiveBeginnerScheduleStatus()
    {
        TailCall(System.Object..ctor);
    }

    public VirtualLiveScheduleStatus get_LiveScheduleStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
