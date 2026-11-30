// Sekai.DeckTabListCell
namespace Sekai;

class DeckTabListCell
{
    public DeckTabListCell()
    {
        TailCall(Sekai.UIPartsTabListTextCell..ctor);
    }

    public override void Setup(UIPartsTabListCellBase.ViewData data, Action<UIPartsTabListCellBase.ViewData> onSelect)
    {
        UIPartsTabListTextCell.Setup(/* … */);
        TailCall(Sekai.DeckTabListCell.UpdateMainSettingDisplay);
    }

    public void UpdateMainSettingDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w8, #0
        // cmp w0, w9
        if (ArmCondition.EQ) goto B20;
        if (x0 == 0) goto B21;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

}
