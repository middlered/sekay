// Sekai.MasterBeginnerMission
namespace Sekai;

class MasterBeginnerMission
{
    public MasterBeginnerMission()
    {
        TailCall(System.Object..ctor);
    }

    public BeginnerMissionCategory get_BeginnerMissionCategory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public BeginnerMissionV1Type get_BeginnerMissionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
