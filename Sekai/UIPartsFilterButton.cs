// Sekai.UIPartsFilterButton
namespace Sekai;

class UIPartsFilterButton
{
    public UIPartsFilterButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DisableClick()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B2:
        UnresolvedCall();
    }

    public void EnableClick()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B2:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(Action onClick)
    {
        TailCall(Sekai.UIPartsFilterButton.SetCallback);
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void SetCallback(Action onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B4:
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B6:
        return;
        goto B10;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogException(/* … */);
        return;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetDisplayEnableFilter(bool enabled)
    {
        TailCall(Sekai.UIPartsFilterButton.UpdateImage);
    }

    public void Setup(bool filter, Action onClick)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B5;

    B3:
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UIPartsFilterButton.SetCallback(/* … */);
        return;

    B7:
        UnresolvedCall();
        goto B15;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogException);

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void UpdateImage()
    {
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    public bool get_Filter()
    {
        return Result();
    }

    public void set_Filter(bool value)
    {
        TailCall(Sekai.UIPartsFilterButton.UpdateImage);
    }

}
