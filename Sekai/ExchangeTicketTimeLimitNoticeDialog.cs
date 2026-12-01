// Sekai.ExchangeTicketTimeLimitNoticeDialog
namespace Sekai;

class ExchangeTicketTimeLimitNoticeDialog
{
    public ExchangeTicketTimeLimitNoticeDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 1, 436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        DialogBase.AwakeProcess(/* … */);
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener);

    B5:
        UnresolvedCall();
    }

    public void Refresh(List<ExchangeTicketTimeLimitNoticeDialog.ViewData> data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B5:
        UnresolvedCall();
    }

}
