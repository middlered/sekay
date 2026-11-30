// Sekai.VirtualBoothShop.CollectionGachaSpinButton
namespace Sekai.VirtualBoothShop;

class CollectionGachaSpinButton
{
    public CollectionGachaSpinButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AdjustPosition(float anchoredX)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B3:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void Setup(int behaviourId, int spinCount, int costQuantity, ResourceType costResourceType, int resourceId, Action<int> onSpinButtonAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B17;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B6:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (x23 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B17;
        UI.ResourceIconLoader.Load(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B17;
        goto B15;

    B12:
        // cmp w8, #6
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B17;

    B15:
        UI.UIPartsCommonButton.SetImage(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TearDown()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

}
