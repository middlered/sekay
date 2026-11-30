// Sekai.ApiData.MasterMysekaiFixturePutLimitLevel
namespace Sekai.ApiData;

class MasterMysekaiFixturePutLimitLevel
{
    public MasterMysekaiFixturePutLimitLevel()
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

    public MysekaiSiteCategory get_SiteCategory()
    {
        return Result();
    }

    private void set_SiteCategory(MysekaiSiteCategory value)
    {
        return;
    }

}
