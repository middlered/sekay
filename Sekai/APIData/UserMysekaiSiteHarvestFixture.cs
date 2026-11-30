// Sekai.ApiData.UserMysekaiSiteHarvestFixture
namespace Sekai.ApiData;

class UserMysekaiSiteHarvestFixture
{
    public UserMysekaiSiteHarvestFixture()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public UserMysekaiSiteHarvestFixtureStatus get_SiteHarvestFixtureStatus()
    {
        return Result();
    }

    private void set_SiteHarvestFixtureStatus(UserMysekaiSiteHarvestFixtureStatus value)
    {
        return;
    }

}
