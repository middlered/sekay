// Sekai.Mysekai.ContentList.ContentListSelectorCell
namespace Sekai.Mysekai.ContentList;

class ContentListSelectorCell
{
    public ContentListSelectorCell()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UIPartsSelectorCell..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIPartsSelectorCell..ctor);
    }

    protected override Color GetTextColor(bool isSelected)
    {
        // tst w1, #1
        return Result();
    }

    public void SetMission(bool isMission)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public override void SetSelected(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsSelectorCellBase<object>.SetSelected(/* … */);
        if (x21 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B5:
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B7:
        if ((w20 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B23;
        goto B12;

    B10:
        if (x8 == 0) goto B23;

    B12:
        if (x0 == 0) goto B23;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B16;
        if (x11 == 0) goto B23;
        goto B18;

    B16:
        if (x11 == 0) goto B23;

    B18:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x19 == 0) goto B23;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        TailCall(Sekai.UI.CustomImage.SetActive);

    B23:
        UnresolvedCall();
    }

}
