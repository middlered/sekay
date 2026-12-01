// Sekai.UIPartsTabListImageCell
namespace Sekai;

class UIPartsTabListImageCell
{
    public UIPartsTabListImageCell()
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

    public override void Setup(UIPartsTabListCellBase.ViewData data, Action<UIPartsTabListCellBase.ViewData> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UIPartsTabListCellBase.Setup(/* … */);
        if (x0 == 0) goto B8;
        // cmp w10, w9
        if (ArmCondition.LO) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        TailJumpIndirect(x7);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public UIPartsThumbnail get_Thumbnail()
    {
        return Result();
    }

}
