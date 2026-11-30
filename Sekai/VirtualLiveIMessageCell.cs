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
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B62;

    B4:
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
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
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
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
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
        if (w20 == 0) goto B39;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x9 == 0) goto B62;
        if (x0 != 0) goto B43;
        goto B62;

    B32:
        if (x0 == 0) goto B62;

    B33:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B37;
        if (x0 == 0) goto B62;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B37:
        if (x0 == 0) goto B62;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B39:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x9 == 0) goto B62;
        if (x0 == 0) goto B62;

    B43:
        // cmp w23, w22
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w23, w22
        if (ArmCondition.GT) goto B46;
        if (x0 == 0) goto B62;
        UI.CustomButton.HideCover(/* … */);
        goto B48;

    B46:
        if (x0 == 0) goto B62;
        UI.CustomButton.ShowCover(/* … */);

    B48:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w23, w22
        if (ArmCondition.GT) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B55;

    B54:
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);

    B55:
        if (x21 == 0) goto B62;
        CallIndirect(x9);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B62:
        UnresolvedCall();
    }

}
