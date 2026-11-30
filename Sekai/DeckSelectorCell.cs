// Sekai.DeckSelectorCell
namespace Sekai;

class DeckSelectorCell
{
    public DeckSelectorCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActiveMainLabel(bool enable)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetActiveMainLabelCover(bool enable)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetButtonEnable(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsSelectorCellBase<object>.SetEnabled);

    B4:
        UnresolvedCall();
    }

    public UIPartsSelectorCell get_Cell()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

}
