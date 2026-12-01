// Sekai.Notification.MobileNotificationManager
namespace Sekai.Notification;

class MobileNotificationManager
{
    public MobileNotificationManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private void AddSchedule(string message, int elapsedTime)
    {
        TailCall(Sekai.Notification.MobileNotificationManager.SetIOSNotification);
    }

    private void AllClear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Unity.Notifications.iOS.iOSNotificationCenter.RemoveAllScheduledNotifications(/* … */);
        Unity.Notifications.iOS.iOSNotificationCenter.RemoveAllDeliveredNotifications(/* … */);
        TailCall(Unity.Notifications.iOS.iOSNotificationCenter.set_ApplicationBadge);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Unity.Notifications.iOS.iOSNotificationCenter.RemoveAllScheduledNotifications(/* … */);
        Unity.Notifications.iOS.iOSNotificationCenter.RemoveAllDeliveredNotifications(/* … */);
        Unity.Notifications.iOS.iOSNotificationCenter.set_ApplicationBadge(/* … */);
        if (w20 == 0) goto B6;
        Notification.MobileNotificationManager.SetRecoverLiveBonusPushNotification(/* … */);
        TailCall(Sekai.Notification.MobileNotificationManager.SetConvertSlotCompletedPushNotification);

    B6:
        return;
    }

    protected override void OnInitialize()
    {
        // Async MoveNext: 292 bytes, 13 blocks, 5 conditional branches.
        // Async call: Unity.Notifications.iOS.iOSNotificationCenter.RemoveAllDeliveredNotifications x1
        // Async call: Unity.Notifications.iOS.iOSNotificationCenter.RemoveAllScheduledNotifications x1
        // Async call: Unity.Notifications.iOS.iOSNotificationCenter.set_ApplicationBadge x1
        // Generated implementations: 2, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void RegisterChannel()
    {
        return;
    }

    private void SetConvertSlotCompletedPushNotification()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        // cmp w8, #0
        // ccmp w8, #6, #4, ne
        if (ArmCondition.NE) goto B8;

    B7:
        return;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = MasterDataManager.IsValid;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.MysekaiConvertUtility.CreateConvertFurnitureSlotModels(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B18;

    B16:
        WordingManager.Get(/* … */);
        Notification.MobileNotificationManager.SetIOSNotification(/* … */);

    B17:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B18:
        if (x20 == 0) goto B24;
        Mysekai.MysekaiConvertFurnitureSlotModel.UpdateSlot(/* … */);
        _ = Mysekai.MysekaiConvertFurnitureSlotModel.IsProcessing;
        if (w0 == 0) goto B17;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        if (w8 != 0) goto B16;
        UnresolvedCall();
        goto B16;

    B24:
        UnresolvedCall();
    }

    private void SetIOSNotification(string message, int elapsedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Unity.Notifications.iOS.iOSNotification>(/* … */);
        if (x19 == 0) goto B6;
        Unity.Notifications.iOS.iOSNotification.set_Identifier(/* … */);
        Unity.Notifications.iOS.iOSNotification.set_Title(/* … */);
        Unity.Notifications.iOS.iOSNotification.set_Body(/* … */);
        Unity.Notifications.iOS.iOSNotification.set_ShowInForeground(/* … */);
        Unity.Notifications.iOS.iOSNotification.set_Badge(/* … */);
        CallConstructor<System.TimeSpan>(/* … */);
        Unity.Notifications.iOS.iOSNotificationTimeIntervalTrigger.set_TimeInterval(/* … */);
        UnresolvedCall();
        Unity.Notifications.iOS.iOSNotification.set_Trigger(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Unity.Notifications.iOS.iOSNotificationCenter.ScheduleNotification(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetRecoverLiveBonusPushNotification()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = MasterDataManager.IsValid;
        if (w0 == 0) goto B23;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UserDataManager.GetBoostAutoRecoverMax(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        // cmp w8, w19
        if (ArmCondition.GE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.GetCurrentTimestamp(/* … */);
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        TailCall(Sekai.Notification.MobileNotificationManager.SetIOSNotification);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

}
