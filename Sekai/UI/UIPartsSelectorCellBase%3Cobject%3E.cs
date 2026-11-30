// Sekai.UI.UIPartsSelectorCellBase<object>
namespace Sekai.UI;

class UIPartsSelectorCellBase<object>
{
    protected UIPartsSelectorCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual Color GetIconColor(bool isSelected)
    {
        return Result();
    }

    public TViewData GetViewData()
    {
        return Result();
    }

    public void SetActive(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetCallback(Action<int> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectorCellBase.<>c__DisplayClass19_0<object>>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

    public void SetEnabled(bool isEnabled)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    private void SetIconSelected(bool isSelected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B11;
        CallIndirect(x9);
        if (x21 == 0) goto B12;
        TailJumpIndirect(x2);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public virtual void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (w19 == 0) goto B6;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UI.UIPartsSelectorCellBase<object>.SetIconSelected(/* … */);
        if (x8 != 0) goto B8;
        goto B9;

    B6:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UI.UIPartsSelectorCellBase<object>.SetIconSelected(/* … */);
        if (x8 == 0) goto B9;

    B8:
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetText(string text)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

    protected virtual void SetTitle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B5;
        return;

    B5:
        if (x8 == 0) goto B8;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        System.Int32.ToString(/* … */);
        goto B11;

    B8:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x8 == 0) goto B13;

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B13:
        UnresolvedCall();
    }

    public void SetView(int viewNumber)
    {
        TailJumpIndirect(x2);
    }

    public virtual void Setup(TViewData viewData)
    {
        UnresolvedCall();
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B12;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.UI.UIPartsSelectorCellBase<object>.ShowsSelectBanner);

    B12:
        UnresolvedCall();
    }

    private void ShowsBadge(bool shows)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void ShowsLine(bool shows)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ShowsSelectBanner(bool bannerShows, bool coverShows, string bannerName = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B17;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B12:
        if (x0 == 0) goto B23;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x23 == 0) goto B23;
        _ = UnityEngine.Canvas.sortingLayerName;
        if (x24 == 0) goto B23;
        UnityEngine.Canvas.set_sortingLayerName(/* … */);
        _ = UnityEngine.Canvas.sortingOrder;
        if (x24 == 0) goto B23;
        UnityEngine.Canvas.set_sortingOrder(/* … */);

    B17:
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w23 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public CustomTextMesh get_NumberText()
    {
        return Result();
    }

}
