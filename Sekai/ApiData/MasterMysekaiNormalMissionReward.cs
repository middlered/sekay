// Sekai.ApiData.MasterMysekaiNormalMissionReward
namespace Sekai.ApiData;

class MasterMysekaiNormalMissionReward
{
    public MasterMysekaiNormalMissionReward()
    {
        TailCall(System.Object..ctor);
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

    public MysekaiNormalMissionRewardType get_NormalMissionRewardType()
    {
        return Result();
    }

    private void set_NormalMissionRewardType(MysekaiNormalMissionRewardType value)
    {
        return;
    }

}
