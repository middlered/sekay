// Sekai.UI.UIPartsLeftTabList
namespace Sekai.UI;

class UIPartsLeftTabList
{
    public UIPartsLeftTabList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override bool AllowsPublishSelectEvent(UIPartsLeftTabListCellBase.ViewData beforeSelectedData, UIPartsLeftTabListCellBase.ViewData viewData)
    {
        if (x2 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B16;
        CallIndirect(x9);
        return Result();

    B16:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void SetDisplayingSubTab(bool isDisplaying)
    {
        if (x9 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x10 == 0) goto B6;
        if (ArmCondition.NE) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public float get_BackPanelSize()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B2:
        UnresolvedCall();
    }

}
