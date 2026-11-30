// Sekai.ApplicationLocalVersionData
namespace Sekai;

class ApplicationLocalVersionData
{
    public ApplicationLocalVersionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static void Delete()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>);
    }

    public static ApplicationLocalVersionData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<ApplicationLocalVersionData>(/* … */);
        return Result();
    }

    public static void SaveToStorage(ApplicationLocalVersionData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);
    }

    public string get_AssetHash()
    {
        return Result();
    }

    public string get_AssetVersion()
    {
        return Result();
    }

    public string get_DataVersion()
    {
        return Result();
    }

    public string get_MultiPlayVersion()
    {
        return Result();
    }

    public AppVersionResponse get_VersionResponse()
    {
        return Result();
    }

    public void set_AssetHash(string value)
    {
        TailCall(Unresolved);
    }

    public void set_AssetVersion(string value)
    {
        TailCall(Unresolved);
    }

    public void set_DataVersion(string value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiPlayVersion(string value)
    {
        TailCall(Unresolved);
    }

    public void set_VersionResponse(AppVersionResponse value)
    {
        TailCall(Unresolved);
    }

}
