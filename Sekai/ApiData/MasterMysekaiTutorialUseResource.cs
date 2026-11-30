// Sekai.ApiData.MasterMysekaiTutorialUseResource
namespace Sekai.ApiData;

class MasterMysekaiTutorialUseResource
{
    public MasterMysekaiTutorialUseResource()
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

    public ResourceType get_ResourceType()
    {
        return Result();
    }

    private void set_ResourceType(ResourceType value)
    {
        return;
    }

}
