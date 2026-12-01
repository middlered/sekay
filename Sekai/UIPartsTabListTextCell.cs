// Sekai.UIPartsTabListTextCell
namespace Sekai;

class UIPartsTabListTextCell
{
    public UIPartsTabListTextCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public override void ChangeNotSelectedDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void ChangeSelectDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public UIPartsTabListTextCell GetInstance()
    {
        return Result();
    }

    public void OnClickLockedTab()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public override void Setup(UIPartsTabListCellBase.ViewData data, Action<UIPartsTabListCellBase.ViewData> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UIPartsTabListCellBase.Setup(/* … */);
        if (x20 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public bool get_ButtonInteractable()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action<UIPartsTabListTextCell> get_OnClickLockedTabEvent()
    {
        return Result();
    }

    public CustomText get_Text()
    {
        return Result();
    }

    public void set_ButtonInteractable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void set_Lock(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void set_OnClickLockedTabEvent(Action<UIPartsTabListTextCell> value)
    {
        TailCall(Unresolved);
    }

}
