// Sekai.ApiData.MasterCardMemorializationMission
namespace Sekai.ApiData;

class MasterCardMemorializationMission
{
    public MasterCardMemorializationMission()
    {
        TailCall(System.Object..ctor);
    }

    public bool HasTermLimited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #2
        return Result();
    }

    public CardMemorializationMissionType get_MissionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
