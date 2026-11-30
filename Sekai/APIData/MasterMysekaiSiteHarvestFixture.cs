// Sekai.ApiData.MasterMysekaiSiteHarvestFixture
namespace Sekai.ApiData;

class MasterMysekaiSiteHarvestFixture
{
    public MasterMysekaiSiteHarvestFixture()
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

    public MysekaiMaterialRarityType get_MysekaiMaterialRarityType()
    {
        return Result();
    }

    public MysekaiSiteHarvestFixtureType get_MysekaiSiteHarvestFixtureType()
    {
        return Result();
    }

    private void set_MysekaiMaterialRarityType(MysekaiMaterialRarityType value)
    {
        return;
    }

    public void set_MysekaiSiteHarvestFixtureType(MysekaiSiteHarvestFixtureType value)
    {
        return;
    }

}
