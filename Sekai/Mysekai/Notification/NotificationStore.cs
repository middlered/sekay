// Sekai.Mysekai.Notification.NotificationStore
namespace Sekai.Mysekai.Notification;

class NotificationStore
{
    private NotificationStore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public T PeekOrDefault<T>(NotificationType type)
    {
        if (x24 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.Notification.NotificationStore.TryGetNotificationDataOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:
        UnresolvedCall();

    B5:
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public T PopOrDefault<T>(NotificationType type)
    {
        if (x24 != 0) goto B3;
        UnresolvedCall();
        if (x24 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        Mysekai.Notification.NotificationStore.TryGetNotificationDataOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void Push<T>(T data)
    {
        if (x9 != 0) goto B2;
        UnresolvedCall();
        if (x9 == 0) goto B4;

    B2:
        if ((w10 & (1UL << 0)) != 0) goto B5;

    B3:
        UnresolvedCall();
        goto B6;

    B4:
        UnresolvedCall();
        if ((w10 & (1UL << 0)) == 0) goto B3;

    B5:

    B6:
        if ((w10 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        // cmp w8, #0
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static void ResetInstanceIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private bool TryGetNotificationDataOrDefault<T>(NotificationType type, out T result)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        goto B14;

    B13:
        UnresolvedCall();

    B14:
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public static NotificationStore get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
