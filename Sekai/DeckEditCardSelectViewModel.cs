// Sekai.DeckEditCardSelectViewModel
namespace Sekai;

class DeckEditCardSelectViewModel
{
    public DeckEditCardSelectViewModel(CardDeckCutOutViewDataBase data, DeckView.DeckData deckData, SupportDeckData[] supportDeckDataArray)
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
        UnresolvedCall();
        CallConstructor<CardListFilterDialog.ViewData>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public override CardListCell.ViewData.EditType GetEditType(int cardId)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B25;
        if (x10 == 0) goto B24;
        // cmp w10, w20
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        // tst x9, #0xfffffffe
        if (ArmCondition.EQ) goto B25;
        if (x10 == 0) goto B24;
        // cmp w10, w20
        if (ArmCondition.NE) goto B13;
        return Result();

    B13:
        // cmp w9, #5
        if (ArmCondition.LS) goto B25;
        if (x8 == 0) goto B24;
        // cmp w8, w20
        if (ArmCondition.NE) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        // cmp w8, #0
        return Result();

    B18:
        DeckView.DeckData.ContainsCard(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        return Result();

    B20:
        if (x19 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        return Result();

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private SupportDeckData[] get_SupportDeckDataArray()
    {
        return Result();
    }

}
