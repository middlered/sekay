// Sekai.ApiData.UserMysekaiTreasureBox
namespace Sekai.ApiData;

class UserMysekaiTreasureBox
{
    public UserMysekaiTreasureBox()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiSiteHarvestRefreshType get_MysekaiSiteHarvestRefreshType()
    {
        return Result();
    }

    public UserMysekaiTreasureBoxStatus get_UserMysekaiTreasureBoxStatus()
    {
        return Result();
    }

    public void set_MysekaiSiteHarvestRefreshType(MysekaiSiteHarvestRefreshType value)
    {
        return;
    }

    public void set_UserMysekaiTreasureBoxStatus(UserMysekaiTreasureBoxStatus value)
    {
        return;
    }

}
