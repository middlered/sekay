// Sekai.StreamingLive.StreamingLiveTicketShopView
namespace Sekai.StreamingLive;

class StreamingLiveTicketShopView
{
    public StreamingLiveTicketShopView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(StreamingLiveTicketShopView.ViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetStreamingLiveTicketName(/* … */);
        if (x21 == 0) goto B4;
        UI.UITextureLoader.Load(/* … */);
        StreamingLive.StreamingLiveTicketShopView.SetupExchangeButtons(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetupExchangeButtons(ExchangeButtonView.ViewModel[] viewModels)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B6;

    B22:
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.GE) goto B19;

    B6:
        if (x0 == 0) goto B14;
        // cmp x21, x8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B14;
        StreamingLive.ExchangeButtonView.SetupView(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;
        goto B19;

    B11:
        if (x8 == 0) goto B14;
        // cmp x21, x9
        if (ArmCondition.HS) goto B20;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Instantiate<object>(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B14;
        StreamingLive.ExchangeButtonView.SetupView(/* … */);
        if (x0 != 0) goto B22;

    B14:
        UnresolvedCall();

    B19:
        return;

    B20:
        UnresolvedCall();
    }

}
