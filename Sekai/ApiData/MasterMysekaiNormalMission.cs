// Sekai.ApiData.MasterMysekaiNormalMission
namespace Sekai.ApiData;

class MasterMysekaiNormalMission
{
    public MasterMysekaiNormalMission()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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

    public MysekaiNormalMissionCategory get_NormalMissionCategory()
    {
        return Result();
    }

    public MysekaiNormalMissionType get_NormalMissionType()
    {
        return Result();
    }

    private void set_NormalMissionCategory(MysekaiNormalMissionCategory value)
    {
        return;
    }

    private void set_NormalMissionType(MysekaiNormalMissionType value)
    {
        return;
    }

}
