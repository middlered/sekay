// Sekai.StreamingLiveEnterWithoutTicketDialog
namespace Sekai;

class StreamingLiveEnterWithoutTicketDialog
{
    public StreamingLiveEnterWithoutTicketDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void OnClickGoToTicketShopButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B3:
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

}
