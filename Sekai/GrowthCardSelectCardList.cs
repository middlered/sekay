// Sekai.GrowthCardSelectCardList
namespace Sekai;

class GrowthCardSelectCardList
{
    public GrowthCardSelectCardList()
    {
        TailCall(Sekai.CardList..ctor);
    }

    protected override List<CardList.CellData> GetFilteredCellDataList(CardList.CellData[] cellDatas)
    {
        // Generated implementations: 8, 3656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CardList.GetFilteredEpisodeStates(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CardList.GetFilterCostumeTypes(/* … */);
        UnresolvedCall();
        // cmp w8, #0
        // cmp w9, #0
        // cmp w8, #2
        if (ArmCondition.HI) goto B5;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    protected override void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 2, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<GrowthCardSelectCardList.<>c__DisplayClass6_0>(/* … */);
        if (x22 == 0) goto B52;
        UnresolvedCall();
        if (x21 == 0) goto B22;
        // cmp w10, w8
        if (ArmCondition.LO) goto B53;
        // cmp x10, x1
        if (ArmCondition.NE) goto B53;
        // cmp w11, w8
        if (ArmCondition.LO) goto B53;
        // cmp x8, x1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.HI) goto B23;

    B9:
        TailJumpIndirect(x10);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w24, #0
        CardUtility.GetCardLvMax(/* … */);
        goto B48;

    B22:
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.LS) goto B9;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterMasterLesson(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B40;
        if (x23 != 0) goto B44;
        goto B41;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        // cmp w8, #0
        goto B49;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CardUtility.GetSkillLvMax(/* … */);
        goto B48;

    B40:
        UnresolvedCall();
        if (x23 != 0) goto B44;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);

    B48:
        // cmp w23, w0

    B49:
        if (x20 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        return;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    protected override List<CardList.CellData> SortCellDataList(List<CardList.CellData> sortList)
    {
        // Generated implementations: 4, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.HI) goto B47;
        TailJumpIndirect(x10);
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B32;
        goto B17;
        if (w8 == 0) goto B21;
        if (x21 != 0) goto B32;
        goto B22;
        if (w8 == 0) goto B26;
        if (x21 != 0) goto B32;
        goto B27;
        if (w8 == 0) goto B31;
        if (x21 != 0) goto B32;
        goto B44;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B32;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B33;
        goto B47;

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B32;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B33;
        goto B47;

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B32;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B33;
        goto B47;

    B31:
        UnresolvedCall();
        if (x21 == 0) goto B44;

    B32:
        if (x19 == 0) goto B47;

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B36;

    B37:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B40;
        if (w8 != 0) goto B42;
        CardList.GetSortListOrderBy(/* … */);
        CardList.GetSortListOrderBy(/* … */);
        goto B41;

    B40:
        CardList.GetSortListOrderByDescending(/* … */);
        CardList.GetSortListOrderByDescending(/* … */);

    B41:

    B42:
        if (x19 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return Result();

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B33;

    B47:
        UnresolvedCall();
    }

    public CardGrowthType get_Type()
    {
        return Result();
    }

    public void set_Type(CardGrowthType value)
    {
        return;
    }

}
