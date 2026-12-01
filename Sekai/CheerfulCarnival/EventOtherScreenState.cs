// Sekai.CheerfulCarnival.EventOtherScreenState
namespace Sekai.CheerfulCarnival;

class EventOtherScreenState
{
    public EventOtherScreenState(ScreenLayerCheerfulCarnivalTop owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnterd(object[] args)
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
        if (x20 == 0) goto B46;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B47;
        if (x0 == 0) goto B46;
        // cmp x8, x9
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        if (x8 != 0) goto B17;
        goto B46;

    B9:
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B11:
        if (w8 == 0) goto B44;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B46;

    B17:
        // cmp w8, #0x3e
        if (ArmCondition.EQ) goto B52;
        // cmp w8, #0x7b
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #0x65
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        CallConstructor<ScreenLayerEventStorySelect.BootData>(/* … */);
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (x20 == 0) goto B46;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B27:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B46;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.SetPhoneOpenAnimation);

    B52:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x20 == 0) goto B46;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B10:
        if (w8 == 0) goto B16;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B12:
        if (x19 == 0) goto B18;

    B13:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.ChangeStateTo);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B17:
        UnresolvedCall();
        if (x19 != 0) goto B13;

    B18:
        UnresolvedCall();
    }

}
