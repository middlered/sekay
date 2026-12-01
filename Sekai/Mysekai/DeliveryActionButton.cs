// Sekai.Mysekai.DeliveryActionButton
namespace Sekai.Mysekai;

class DeliveryActionButton
{
    public DeliveryActionButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UI.CustomButton..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomButton..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        UI.UITextureLoader.Unload(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        if (x0 == 0) goto B2;
        UI.UITextureLoader.Unload(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        UI.CustomButton.OnPointerDown(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        UI.CustomButton.OnPointerExit(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:

    B4:
        return;
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        UI.CustomButton.OnPointerUp(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:

    B4:
        return;
    }

    public void RegisterDeliveryEndAction(Action onTapEnd)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void RegisterDeliveryStartAction(Action onTapStart)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Setup(CancellationToken cancellationToken)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetActionButtonIconFileName(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B9;
        if (x20 == 0) goto B13;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetMysekaiActionIconName(/* … */);
        if (x20 == 0) goto B13;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

}
