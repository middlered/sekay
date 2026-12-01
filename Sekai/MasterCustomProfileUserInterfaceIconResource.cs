// Sekai.MasterCustomProfileUserInterfaceIconResource
namespace Sekai;

class MasterCustomProfileUserInterfaceIconResource
{
    public MasterCustomProfileUserInterfaceIconResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public ResourceCollectionType get_ResourceCollectionType()
    {
        return Result();
    }

    public ResourceLoadType get_ResourceLoadType()
    {
        return Result();
    }

    public ResourceType get_ResourceType()
    {
        return Result();
    }

    private void set_ResourceCollectionType(ResourceCollectionType value)
    {
        return;
    }

    private void set_ResourceLoadType(ResourceLoadType value)
    {
        return;
    }

    private void set_ResourceType(ResourceType value)
    {
        return;
    }

}
