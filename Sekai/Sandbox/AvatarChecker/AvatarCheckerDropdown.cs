// Sekai.Sandbox.AvatarChecker.AvatarCheckerDropdown
namespace Sekai.Sandbox.AvatarChecker;

class AvatarCheckerDropdown
{
    public AvatarCheckerDropdown()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.UI.Dropdown..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.UI.Dropdown..ctor);
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailCall(UnityEngine.UI.Dropdown.OnPointerClick);
    }

    public void SetOnPointerClick(Action onSelect)
    {
        TailCall(Unresolved);
    }

    public void SnapToOption(int optionID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
