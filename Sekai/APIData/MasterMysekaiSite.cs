// Sekai.ApiData.MasterMysekaiSite
namespace Sekai.ApiData;

class MasterMysekaiSite
{
    public MasterMysekaiSite()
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

    public MysekaiSiteCategory get_SiteCategory()
    {
        return Result();
    }

    public int get_SiteId()
    {
        return Result();
    }

    public MysekaiSiteType get_SiteType()
    {
        return Result();
    }

    private void set_SiteCategory(MysekaiSiteCategory value)
    {
        return;
    }

    private void set_SiteType(MysekaiSiteType value)
    {
        return;
    }

}
