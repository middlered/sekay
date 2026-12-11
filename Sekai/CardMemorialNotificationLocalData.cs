// Sekai.CardMemorialNotificationLocalData
namespace Sekai;

class CardMemorialNotificationLocalData
{
    public CardMemorialNotificationLocalData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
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
        PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public static CardMemorialNotificationLocalData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<CardMemorialNotificationLocalData>(/* … */);
        if (x19 == 0) goto B13;

    B8:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B12;

    B10:
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B10;

    B13:
        UnresolvedCall();
    }

    public static void SaveToStorage(CardMemorialNotificationLocalData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public List<int> get_NotifiedCardMemorializationIds()
    {
        return Result();
    }

    public List<int> get_NotifiedDeadlineCardMemorializationIds()
    {
        return Result();
    }

    public void set_NotifiedCardMemorializationIds(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_NotifiedDeadlineCardMemorializationIds(List<int> value)
    {
        TailCall(Unresolved);
    }

}
