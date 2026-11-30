// Sekai.DeckEditCardSelectCardList
namespace Sekai;

class DeckEditCardSelectCardList
{
    public DeckEditCardSelectCardList()
    {
        TailCall(Sekai.CardList..ctor);
    }

    protected override List<CardList.CellData> SortCellDataList(List<CardList.CellData> sortList)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x19 != 0) goto B10;
        goto B21;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B21;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;

    B14:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B19;
        CardList.GetSortListOrderBy(/* … */);
        CardList.GetSortListOrderBy(/* … */);
        goto B18;

    B17:
        CardList.GetSortListOrderByDescending(/* … */);
        CardList.GetSortListOrderByDescending(/* … */);

    B18:

    B19:
        if (x19 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.InsertRange(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

}
