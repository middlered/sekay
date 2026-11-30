// Sekai.ChallengeLiveDeckEditCardSelectViewModel
namespace Sekai;

class ChallengeLiveDeckEditCardSelectViewModel
{
    public ChallengeLiveDeckEditCardSelectViewModel(CardDeckCutOutViewDataBase data, DeckView.DeckData deckData, int challengeLiveCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DeckEditCardSortFilterConfig>(/* … */);
        UnresolvedCall();
        CharacterUtility.GetFilterUnit(/* … */);
        UnresolvedCall();
        CallConstructor<CardListFilterDialog.ViewData>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public override CardListCell.ViewData.EditType GetEditType(int cardId)
    {
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B12;
        if (x10 == 0) goto B11;
        // cmp w10, w1
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        // tst x9, #0xfffffffe
        if (ArmCondition.EQ) goto B12;
        if (x8 == 0) goto B11;
        // cmp w8, w1
        if (ArmCondition.NE) goto B10;
        return Result();

    B10:
        DeckView.DeckData.ContainsCard(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

}
