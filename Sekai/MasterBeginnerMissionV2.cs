// Sekai.MasterBeginnerMissionV2
namespace Sekai;

class MasterBeginnerMissionV2
{
    public MasterBeginnerMissionV2()
    {
        TailCall(System.Object..ctor);
    }

    public BeginnerMissionV2Category get_BeginnerMissionV2Category()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public BeginnerMissionV2Type get_BeginnerMissionV2Type()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
