// Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop
namespace Sekai.ApiData;

class UserMysekaiSiteHarvestResourceDrop
{
    public UserMysekaiSiteHarvestResourceDrop()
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

    public MysekaiSiteHarvestResourceDropStatus get_MysekaiSiteHarvestResourceDropStatus()
    {
        return Result();
    }

    public ResourceType get_ResourceTypeEnum()
    {
        return Result();
    }

    private void set_MysekaiSiteHarvestResourceDropStatus(MysekaiSiteHarvestResourceDropStatus value)
    {
        return;
    }

    private void set_ResourceTypeEnum(ResourceType value)
    {
        return;
    }

}
