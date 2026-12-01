// Sekai.AccountDeviceIdData
namespace Sekai;

class AccountDeviceIdData
{
    static AccountDeviceIdData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Application.persistentDataPath;
        System.String.Format(/* … */);
        TailCall(Unresolved);
    }

    public AccountDeviceIdData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public static void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B6;
        TailCall(Sekai.PersistentDataUtility.DeleteFromCustomPath<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.DeleteFromCustomPath<__Il2CppFullySharedGenericType>);
    }

    public static AccountDeviceIdData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        PersistentDataUtility.LoadFromCustomPath<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        PersistentDataUtility.LoadFromCustomPath<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B6;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public static void SaveToStorage(AccountDeviceIdData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.PersistentDataUtility.SaveToCustomPath<__Il2CppFullySharedGenericType>);
    }

    public string get_DeviceId()
    {
        return Result();
    }

    public void set_DeviceId(string value)
    {
        TailCall(Unresolved);
    }

}
