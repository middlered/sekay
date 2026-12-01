// Sekai.VirtualLiveIMessageCell
namespace Sekai;

class VirtualLiveIMessageCell
{
    public VirtualLiveIMessageCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    protected override void LoadThumbnail()
    {
        return;
    }

    public void SetDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        VirtualLiveItemCell.SetCostIconActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B19:
        UnresolvedCall();
    }

    public override void UpdateCell(VirtualLiveCurrencyType currencyType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B62;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B62;

    B6:
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        // cmp w20, #2
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B62;
        CallIndirect(x9);
        VirtualLiveItemCell.SetCostIconActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B62;
        CallIndirect(x9);
        if (x8 == 0) goto B32;
        if (x21 == 0) goto B32;
        _ = ClientConfig.VirtualLive.VirtualLiveItemSendTempLimitTime;
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        TimeUtility.SecToTimestamp(/* … */);
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (x0 != 0) goto B33;
        goto B62;

    B24:
        TailCall(Sekai.VirtualLiveIMessageCell.SetDisable);

    B25:
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        VirtualLiveUtility.GetVirtualItemQuantity(/* … */);
        if (x0 == 0) goto B62;
        Core.VirtualLive.VirtualLiveController.GetCurrencyCache(/* … */);
        if (x0 == 0) goto B62;
        // cmp w21, w23
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w21, w23
        if (ArmCondition.GT) goto B37;
        if (x0 == 0) goto B62;
        UI.CustomButton.HideCover(/* … */);
        goto B48;

    B32:
        if (x0 == 0) goto B62;

    B33:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B76;
        if (x0 == 0) goto B62;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B37:
        if (x0 == 0) goto B62;
        UI.CustomButton.ShowCover(/* … */);

    B48:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w21, w23
        if (ArmCondition.GT) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B77;

    B76:
        if (x0 == 0) goto B62;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B54:
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);

    B77:
        if (x22 == 0) goto B62;
        CallIndirect(x9);
        VirtualLiveItemCell.SetCostIconActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B62:
        UnresolvedCall();
    }

}
