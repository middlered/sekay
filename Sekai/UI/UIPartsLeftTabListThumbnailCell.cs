// Sekai.UI.UIPartsLeftTabListThumbnailCell
namespace Sekai.UI;

class UIPartsLeftTabListThumbnailCell
{
    public UIPartsLeftTabListThumbnailCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void SetView()
    {
        UI.UIPartsLeftTabListCellBase.SetView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B7;
        TailJumpIndirect(x7);

    B7:
        UnresolvedCall();
    }

    public UIPartsThumbnail get_Thumbnail()
    {
        return Result();
    }

    private UIPartsLeftTabListThumbnailCell.ThumbnailViewData get_ViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

}
