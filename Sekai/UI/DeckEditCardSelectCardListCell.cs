// Sekai.UI.DeckEditCardSelectCardListCell
namespace Sekai.UI;

class DeckEditCardSelectCardListCell
{
    public DeckEditCardSelectCardListCell()
    {
        TailCall(Sekai.UI.CardListCell..ctor);
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetSelect(bool isSelect)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B5:
        UnresolvedCall();
    }

    public override void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UI.CardListCell.Setup(/* … */);
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B5:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        UI.CardListCell.SetCard(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        goto B8;

    B17:
        UI.CardListCell.SetCard(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B19:
        UnresolvedCall();
    }

}
