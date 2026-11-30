// Sekai.ApiData.UserMysekaiNormalMission
namespace Sekai.ApiData;

class UserMysekaiNormalMission
{
    public UserMysekaiNormalMission()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiNormalMission(int mysekaiNormalMissionId, int progress, MysekaiMissionStatus mysekaiMissionStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiMissionStatus get_MissionStatus()
    {
        return Result();
    }

    private void set_MissionStatus(MysekaiMissionStatus value)
    {
        return;
    }

}
