// Sekai.MasterEventMission
namespace Sekai;

class MasterEventMission
{
    public MasterEventMission()
    {
        TailCall(System.Object..ctor);
    }

    public EventMissionCategory GetEventMissionCategory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
