// Sekai.ApiData.MasterMysekaiSiteLayout
namespace Sekai.ApiData;

class MasterMysekaiSiteLayout
{
    public MasterMysekaiSiteLayout()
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

    public MysekaiLayoutType get_LayoutType()
    {
        return Result();
    }

    public Vector3Int get_SiteGridCount()
    {
        return Result();
    }

    private void set_LayoutType(MysekaiLayoutType value)
    {
        return;
    }

    private void set_SiteGridCount(Vector3Int value)
    {
        return;
    }

}
