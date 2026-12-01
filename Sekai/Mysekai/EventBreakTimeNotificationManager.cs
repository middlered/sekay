// Sekai.Mysekai.EventBreakTimeNotificationManager
namespace Sekai.Mysekai;

class EventBreakTimeNotificationManager
{
    public EventBreakTimeNotificationManager()
    {
        TailCall(System.Object..ctor);
    }

    public static void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void ShowBorderNotification()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.NoticeEventBreakTimeReachBorder);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void ShowBreakTimeNotification()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);

    B3:
        return;

    B10:
        UnresolvedCall();
    }

    public void ShowNoPointNotificationIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);

    B3:
        return;

    B10:
        UnresolvedCall();
    }

    public static EventBreakTimeNotificationManager get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
