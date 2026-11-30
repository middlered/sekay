// Sekai.UserResource
namespace Sekai;

class UserResource
{
    public UserResource()
    {
        TailCall(System.Object..ctor);
    }

    public UserResource(MasterMysekaiItem master, int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UserResource(MasterMysekaiMaterial master, int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UserResource(ResourceBoxDetail boxDetail)
    {
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public UserResource(ResourceBoxDetail boxDetail, int exchangeCount)
    {
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public UserResource(int id, ResourceType resourceType, int level, int amount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return Result();
    }

    public UserResource(int id, string type, int level, int amount)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void OnAfterDeserialize()
    {
        TailCall(CP.TextUtility.Intern);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public ResourceType get_ResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
