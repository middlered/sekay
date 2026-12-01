// Sekai.UIPartsCustomScorePlayerSelectorCell
namespace Sekai;

class UIPartsCustomScorePlayerSelectorCell
{
    public UIPartsCustomScorePlayerSelectorCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.UIPartsSelectorCellBase<object>..ctor);
    }

    protected override Color GetTextColor(bool isSelected)
    {
        // cmp w1, #0
        TailCall(Sekai.PaletteUtility.GetColor);
    }

    public override void Setup(UIPartsCustomScorePlayerSelectorCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsSelectorCellBase<object>.Setup(/* … */);
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetMultiLivePanelPlayerColor(/* … */);
        if (x19 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

}
