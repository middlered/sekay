// Sekai.UI.UIPartsLeftTabListCellBase
namespace Sekai.UI;

class UIPartsLeftTabListCellBase
{
    protected UIPartsLeftTabListCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void OnClick()
    {
        if (x1 == 0) goto B9;
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        if (x1 == 0) goto B9;

    B4:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UIPartsLeftTabListCellView.SetLockBalloon);

    B6:
        if (x8 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected void SetActiveText(bool isActive)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B3:
        UnresolvedCall();
    }

    protected void SetAttentionBadge()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        if (x0 == 0) goto B4;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetInteractive()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B3:
        UnresolvedCall();
    }

    private void SetLine()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.UIPartsLeftTabListCellView.SetLine);

    B3:
        UnresolvedCall();
    }

    protected void SetLocked(bool isLocked)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsLeftTabListCellView.SetLocked);

    B2:
        UnresolvedCall();
    }

    protected virtual void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    protected virtual void SetSubTabObject()
    {
        if (x21 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        if (x19 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsLeftTabListCellView.SetSubTabObject);

    B6:
        UnresolvedCall();
    }

    protected void SetText(string name)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    protected virtual void SetView()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.UIPartsLeftTabListCellView.SetLocked(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.UIPartsLeftTabListCellView.SetLine(/* … */);
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x0 == 0) goto B11;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public void Setup(UIPartsLeftTabListCellBase.ViewData data)
    {
        UnresolvedCall();
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

}
