// Sekai.DeckEditCardSelectDialog
namespace Sekai;

class DeckEditCardSelectDialog
{
    public DeckEditCardSelectDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B10;

    B8:
        CallIndirect(x9);
        TailCall(Sekai.SubWindowDialog.Close);

    B9:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    private void CreateCellData()
    {
        // Generated implementations: 1, 248 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x21 == 0) goto B84;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B11;

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x22 == 0) goto B84;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B84;

    B18:
        CallIndirect(x8);
        if (w0 != 0) goto B10;
        goto B11;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B21:
        if (x23 == 0) goto B84;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B92;

    B91:
        DeckView.DeckData.GetConvertedUserDeck(/* … */);

    B92:
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        DeckUtility.GetMasterCardsFromUserDeckAllowNull(/* … */);
        if (x20 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B84;

    B97:
        // cmp w28, w8
        if (ArmCondition.GE) goto B85;
        // cmp w28, w8
        if (ArmCondition.HS) goto B89;
        UnresolvedCall();
        CallConstructor<CardList.CellData>(/* … */);
        if (x24 == 0) goto B100;
        UnresolvedCall();
        if (x0 == 0) goto B90;

    B100:
        // cmp w28, w8
        if (ArmCondition.HS) goto B89;
        UnresolvedCall();
        if (x24 == 0) goto B84;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B103;
        goto B105;

    B44:
        CallIndirect(x8);
        if (x0 == 0) goto B105;

    B103:
        if (x24 == 0) goto B84;
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B53;
        goto B84;

    B52:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B53:
        _ = CardDeckCutOutViewDataBase.IsNot6thMember;
        if (w0 == 0) goto B105;
        if (x8 == 0) goto B84;
        // cmp w28, w9
        if (ArmCondition.HS) goto B89;
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x23 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B105:
        if (x24 == 0) goto B84;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B107;

    B106:
        // cmp w28, w8
        if (ArmCondition.LO) goto B70;
        goto B89;

    B68:
        CallIndirect(x8);
        if (x0 != 0) goto B106;

    B107:
        // cmp w28, w8
        if (ArmCondition.HS) goto B89;

    B70:
        if (x8 == 0) goto B84;
        EventUtility.IsDeckEventBonusOverMemberCountLimit(/* … */);
        if (x8 == 0) goto B84;
        // cmp w28, w9
        if (ArmCondition.HS) goto B89;
        if (x8 == 0) goto B84;
        if (x26 == 0) goto B84;
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B110;
        goto B84;

    B81:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B110:
        if (x25 == 0) goto B84;
        // cmp w8, #0
        CardViewDataBase.SetEventBonus(/* … */);
        if (x21 != 0) goto B97;

    B84:
        UnresolvedCall();

    B85:
        return;

    B86:
        CallIndirect(x8);
        if (x0 != 0) goto B91;
        goto B92;

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
    }

    private CardListCell.ViewData GetCellData(CardThumbnailViewDataBase dummyViewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x21 == 0) goto B18;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<UI.CardListCell.ViewData>(/* … */);
        if (x19 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B18;

    B16:
        return Result();

    B17:
        CallIndirect(x8);
        if (x21 != 0) goto B16;

    B18:
        UnresolvedCall();
    }

    private void InitializeCardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B91;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B18:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B26;
        goto B91;

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B26:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B34;
        goto B91;

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B34:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B91;

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B42:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B50;
        goto B91;

    B49:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B50:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B58;
        goto B91;

    B57:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B58:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B92;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B61;

    B92:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B95;
        goto B91;

    B93:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B95:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B100;

    B98:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B98;

    B100:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B66;
        goto B91;

    B102:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B66:
        _ = SortFilterSettingData.SortOrderBy;
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B74;
        goto B91;

    B73:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B74:
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B104;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B77;

    B104:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B106;
        goto B91;

    B105:
        CallIndirect(x8);
        if (x21 == 0) goto B91;

    B106:
        // cmp w11, w10
        if (ArmCondition.LO) goto B108;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B89;

    B108:
        if (x9 == 0) goto B112;

    B109:

    B110:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B113;
        if (ArmCondition.NE) goto B110;

    B112:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B114;
        goto B91;

    B113:
        CallIndirect(x8);
        if (x0 == 0) goto B91;

    B114:
        if (x25 == 0) goto B91;
        CardList.Initialize(/* … */);
        return;

    B89:
        if (x8 == 0) goto B91;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B91;
        if (x9 != 0) goto B109;
        goto B112;

    B91:
        UnresolvedCall();
    }

    private void InitializeData(MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B80:
        if (x21 == 0) goto B72;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B72;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B72;

    B10:
        if (x22 == 0) goto B72;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B82;

    B81:
        DeckView.DeckData.GetConvertedUserDeck(/* … */);

    B82:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        DeckUtility.GetMasterCardsFromUserDeckAllowNull(/* … */);
        if (x8 == 0) goto B72;

    B86:
        // cmp w27, w9
        if (ArmCondition.GE) goto B73;
        if (x21 == 0) goto B72;
        DeckEditCardSelectDialog.GetCellData(/* … */);
        UnresolvedCall();
        CallConstructor<CardList.CellData>(/* … */);
        if (x20 == 0) goto B72;
        if (x23 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B78;

    B88:
        // cmp w27, w8
        if (ArmCondition.HS) goto B77;
        UnresolvedCall();
        if (x23 == 0) goto B72;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B34;
        goto B49;

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B49;

    B34:
        if (x23 == 0) goto B72;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B72;

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B72;

    B42:
        _ = CardDeckCutOutViewDataBase.IsNot6thMember;
        if (w0 == 0) goto B49;
        if (x8 == 0) goto B72;
        // cmp w27, w9
        if (ArmCondition.HS) goto B77;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        if (x19 == 0) goto B72;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B49:
        if (x23 == 0) goto B72;
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B58;

    B55:
        if (x8 != 0) goto B59;
        goto B72;

    B57:
        CallIndirect(x8);
        if (x0 != 0) goto B55;

    B58:
        if (x8 == 0) goto B72;

    B59:
        EventUtility.IsDeckEventBonusOverMemberCountLimit(/* … */);
        if (x8 == 0) goto B72;
        // cmp w27, w9
        if (ArmCondition.HS) goto B77;
        if (x8 == 0) goto B72;
        if (x25 == 0) goto B72;
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B70;
        goto B72;

    B69:
        CallIndirect(x8);
        if (x0 == 0) goto B72;

    B70:
        if (x24 == 0) goto B72;
        // cmp w8, #0
        CardViewDataBase.SetEventBonus(/* … */);
        if (x8 != 0) goto B86;

    B72:
        UnresolvedCall();

    B73:
        return;

    B74:
        CallIndirect(x8);
        if (x0 != 0) goto B81;
        goto B82;

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnChangeSortOrderBy(SortOrderBy sortOrderBy)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B10;

    B8:
        TailCall(Sekai.SortFilterSettingData.SetSortOrderBy);

    B9:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    private void OnClickCell(CardThumbnailViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w9
        if (ArmCondition.LO) goto B5;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B41;

    B5:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B7:
        if (w8 == 0) goto B22;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);
        if (x20 == 0) goto B35;
        if (x8 == 0) goto B35;

    B46:
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B24;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B22:
        UnresolvedCall();
        goto B8;

    B23:

    B24:
        CallIndirect(x8);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        DeckEditCardSelectDialog.SetAfterData(/* … */);
        DeckEditCardSelectDialog.UpdateDeckTotalChanged(/* … */);
        TailCall(Sekai.DeckEditCardSelectDialog.UpdateButton);

    B41:
        if (x12 == 0) goto B42;

    B42:
        // cmp w11, w9
        if (ArmCondition.HS) goto B45;
        // cmp w11, w9
        if (ArmCondition.LO) goto B31;

    B44:
        // cmp x9, x8
        goto B32;

    B45:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B44;

    B31:

    B32:
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        CardList.UpdateListView(/* … */);
        if (x8 != 0) goto B46;

    B35:
        UnresolvedCall();
    }

    private void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x20 != 0) goto B6;
        goto B14;

    B5:
        if (x20 == 0) goto B14;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    private void OnClickTotalPowerInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B175;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B175;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x20 == 0) goto B175;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B175;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B175;

    B14:
        DeckView.DeckData.GetTotalPower(/* … */);
        if (x20 == 0) goto B175;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B22;
        goto B175;

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B175;

    B22:
        DeckView.DeckData.GetAreaItemPower(/* … */);
        if (x20 == 0) goto B175;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B30;
        goto B175;

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B175;

    B30:
        DeckView.DeckData.GetCharacterRankBonusPower(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        HonorUtility.GetTotalPowerBuff(/* … */);
        if (x21 == 0) goto B175;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B40;
        goto B175;

    B39:
        CallIndirect(x8);
        if (x0 == 0) goto B175;

    B40:
        DeckView.DeckData.GetFixtureBonusPower(/* … */);
        if (x21 == 0) goto B175;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B176;
        goto B175;

    B47:
        CallIndirect(x8);
        if (x0 == 0) goto B175;

    B176:
        DeckView.DeckData.GetGateBonusPower(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerChangeDetailDialog.TotalPowerData>(/* … */);
        if (x28 == 0) goto B175;
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B56;
        goto B175;

    B55:
        CallIndirect(x8);
        if (x8 == 0) goto B175;

    B56:
        if (x0 == 0) goto B175;
        DeckView.DeckData.ContainsCard(/* … */);
        // cmp w0, #0
        if (w0 == 0) goto B66;
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B60;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if (w0 == 0) goto B103;

    B60:
        if (x23 == 0) goto B175;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B97;

    B66:
        if (x22 == 0) goto B175;
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B74;
        goto B175;

    B73:
        CallIndirect(x8);
        if (x0 == 0) goto B175;

    B74:
        DeckView.DeckData.GetSameCharacterMember(/* … */);
        if (x23 == 0) goto B175;
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        goto B89;

    B81:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B89;

    B82:
        if (x22 == 0) goto B89;
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B86;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B86;
        // cmp w8, #5
        if (ArmCondition.NE) goto B174;

    B86:
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B164;
        if (x8 != 0) goto B165;
        goto B175;

    B89:
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetTotalPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetAreaItemPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetCharacterRankBonusPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetFixtureBonusPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetGateBonusPower(/* … */);
        if (x0 == 0) goto B175;
        CardViewDataBase.ExistsCard(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerChangeDetailDialog.TotalPowerData>(/* … */);
        goto B172;

    B96:

    B97:
        CallIndirect(x8);
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if (x8 != 0) goto B101;
        goto B175;

    B100:
        if (x8 == 0) goto B175;

    B101:
        if (x23 == 0) goto B175;
        DeckView.DeckData.GetTotalPower(/* … */);

    B103:
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B105;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if (w0 == 0) goto B118;

    B105:
        if (x24 == 0) goto B175;
        if (x9 == 0) goto B110;

    B108:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B111;
        if (ArmCondition.NE) goto B108;

    B110:
        UnresolvedCall();
        goto B112;

    B111:

    B112:
        CallIndirect(x8);
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B115;
        if (x8 != 0) goto B116;
        goto B175;

    B115:
        if (x8 == 0) goto B175;

    B116:
        if (x24 == 0) goto B175;
        DeckView.DeckData.GetAreaItemPower(/* … */);

    B118:
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B120;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if (w0 == 0) goto B133;

    B120:
        if (x25 == 0) goto B175;
        if (x9 == 0) goto B125;

    B123:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B126;
        if (ArmCondition.NE) goto B123;

    B125:
        UnresolvedCall();
        goto B127;

    B126:

    B127:
        CallIndirect(x8);
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B130;
        if (x8 != 0) goto B131;
        goto B175;

    B130:
        if (x8 == 0) goto B175;

    B131:
        if (x25 == 0) goto B175;
        DeckView.DeckData.GetCharacterRankBonusPower(/* … */);

    B133:
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B135;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if (w0 == 0) goto B148;

    B135:
        if (x26 == 0) goto B175;
        if (x9 == 0) goto B140;

    B138:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B141;
        if (ArmCondition.NE) goto B138;

    B140:
        UnresolvedCall();
        goto B142;

    B141:

    B142:
        CallIndirect(x8);
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B145;
        if (x8 != 0) goto B146;
        goto B175;

    B145:
        if (x8 == 0) goto B175;

    B146:
        if (x26 == 0) goto B175;
        DeckView.DeckData.GetFixtureBonusPower(/* … */);

    B148:
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B150;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if (w0 == 0) goto B180;

    B150:
        if (x27 == 0) goto B175;
        if (x9 == 0) goto B155;

    B153:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B156;
        if (ArmCondition.NE) goto B153;

    B155:
        UnresolvedCall();
        goto B157;

    B156:

    B157:
        CallIndirect(x8);
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B160;
        if (x8 != 0) goto B161;
        goto B175;

    B160:
        if (x8 == 0) goto B175;

    B161:
        if (x27 == 0) goto B175;
        DeckView.DeckData.GetGateBonusPower(/* … */);

    B180:
        UnresolvedCall();
        CallConstructor<TotalPowerChangeDetailDialog.TotalPowerData>(/* … */);
        goto B172;

    B164:
        if (x8 == 0) goto B175;

    B165:
        if (x0 == 0) goto B175;

    B166:
        DeckView.DeckData.GetTotalPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetAreaItemPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetCharacterRankBonusPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetFixtureBonusPower(/* … */);
        if (x0 == 0) goto B175;
        DeckView.DeckData.GetGateBonusPower(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerChangeDetailDialog.TotalPowerData>(/* … */);

    B172:
        UnresolvedCall();
        CallConstructor<TotalPowerChangeDetailDialog.ViewData>(/* … */);
        if (x28 == 0) goto B175;
        TailCall(Sekai.TotalPowerChangeDetailDialog.Initialize);

    B174:
        if (x0 != 0) goto B166;

    B175:
        UnresolvedCall();
    }

    private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] unCheckedCharacterIds, CardList.FilterMemorial memorial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B83;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B10:
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B83;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B18:
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B26;
        goto B83;

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B26:
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B84;
        goto B83;

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B84:
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B83;

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B42:
        UnresolvedCall();
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B50;
        goto B83;

    B49:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B50:
        UnresolvedCall();
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B58;
        goto B83;

    B57:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B58:
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B66;
        goto B83;

    B65:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B66:
        UnresolvedCall();
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B85;
        goto B83;

    B73:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B85:
        if (x28 == 0) goto B83;
        if (x9 == 0) goto B90;

    B88:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B88;

    B90:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B74;
        goto B83;

    B92:
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B74:
        CallIndirect(x9);
        if (x0 == 0) goto B83;
        CardList.UpdateDialogSetting(/* … */);
        if (x19 == 0) goto B83;
        if (x9 == 0) goto B80;

    B78:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B78;

    B80:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B83;

    B81:
        TailJumpIndirect(x2);

    B82:
        CallIndirect(x8);
        if (x0 != 0) goto B81;

    B83:
        UnresolvedCall();
    }

    private void OnFilterOK(CardListFilterSortSettingData settingData)
    {
        if (x1 == 0) goto B2;
        DeckEditCardSelectDialog.OnFilterOK(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void OnLongPressCell(CardThumbnailViewDataBase data)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CardList.BackupScrollPosition);

    B5:
        UnresolvedCall();
    }

    public void Refresh()
    {
        DeckEditCardSelectDialog.SetBeforeData(/* … */);
        DeckEditCardSelectDialog.SetAfterData(/* … */);
        DeckEditCardSelectDialog.UpdateDeckTotalChanged(/* … */);
        DeckEditCardSelectDialog.UpdateButton(/* … */);
        DeckEditCardSelectDialog.SetupTotalPowerDataModels(/* … */);
        if (x0 == 0) goto B4;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x20 == 0) goto B4;
        DeckTotalPowerView.Setup(/* … */);
        DeckEditCardSelectDialog.CreateCellData(/* … */);
        EventUtility.GetDisplayableMasterEvent(/* … */);
        DeckEditCardSelectDialog.InitializeData(/* … */);
        DeckEditCardSelectDialog.RestoreSelectedCardView(/* … */);
        TailCall(Sekai.DeckEditCardSelectDialog.InitializeCardList);

    B4:
        UnresolvedCall();
    }

    public void RefreshMemorializationIcons()
    {
        if (x8 == 0) goto B9;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B7;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CardViewDataBase.RefreshMemorialization(/* … */);
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B6;
        TailCall(Sekai.CardList.UpdateListView);

    B9:
        return;
    }

    private void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public void RestoreSelectedCardView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x10 == 0) goto B15;
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;
        goto B7;

    B6:
        if (ArmCondition.EQ) goto B14;

    B7:
        if (x12 == 0) goto B15;
        if (x20 == 0) goto B6;
        // cmp w14, w13
        if (ArmCondition.LO) goto B6;
        // cmp x12, x11
        if (ArmCondition.NE) goto B6;
        // cmp w12, w13
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        UnresolvedCall();
        DeckEditCardSelectDialog.SetAfterData(/* … */);
        DeckEditCardSelectDialog.UpdateDeckTotalChanged(/* … */);
        TailCall(Sekai.DeckEditCardSelectDialog.UpdateButton);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetAfterData(bool initialize = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B20;
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B26;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B26;

    B11:
        if (x21 == 0) goto B26;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B26;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B26;

    B19:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B26;
        if (x20 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        DeckEditCardSelectDialog.GetCellData(/* … */);
        if (x0 == 0) goto B26;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B26;
        TailCall(Sekai.UI.DeckEditCardSelectCardView.Setup);

    B26:
        UnresolvedCall();
    }

    private void SetBeforeData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B48;

    B8:

    B48:
        CallIndirect(x8);
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x20 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        DeckEditCardSelectDialog.GetCellData(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0
        if (w0 == 0) goto B27;

    B50:
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B46;

    B26:
        CallIndirect(x8);
        // cmp w0, #0
        if (w0 != 0) goto B50;

    B27:
        goto B52;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B46;

    B29:
        _ = DeckView.DeckData.IsExistMv6thMember;
        // cmp w0, #0
        if (w0 == 0) goto B37;
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B39;
        goto B46;

    B37:
        goto B52;

    B38:
        CallIndirect(x8);
        if (x0 == 0) goto B46;

    B39:
        _ = DeckView.DeckData.Mv6thMemberCardId;
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        // cmp w0, w8

    B52:
        if (x23 == 0) goto B46;

    B44:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B46;
        TailCall(Sekai.UI.DeckEditCardSelectCardView.Setup);

    B46:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetData(IDeckEditCardSelectViewModel dataShip)
    {
        TailCall(Unresolved);
    }

    public void SetMemorializationPublishBaseTime(long baseTime)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        DeckEditCardSelectDialog.SetCallback(/* … */);
        DeckEditCardSelectDialog.SetupTotalPowerDataModels(/* … */);
        if (x0 == 0) goto B7;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x20 == 0) goto B7;
        DeckTotalPowerView.Setup(/* … */);
        DeckEditCardSelectDialog.SetBeforeData(/* … */);
        DeckEditCardSelectDialog.SetAfterData(/* … */);
        DeckEditCardSelectDialog.UpdateDeckTotalChanged(/* … */);
        DeckEditCardSelectDialog.UpdateButton(/* … */);
        DeckEditCardSelectDialog.CreateCellData(/* … */);
        EventUtility.GetDisplayableMasterEvent(/* … */);
        DeckEditCardSelectDialog.InitializeData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        TailCall(Sekai.DeckEditCardSelectDialog.InitializeCardList);

    B7:
        UnresolvedCall();
    }

    public void SetupContinue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B92:
        UnresolvedCall();
        DeckEditCardSelectDialog.SetCallback(/* … */);
        DeckEditCardSelectDialog.SetupTotalPowerDataModels(/* … */);
        if (x0 == 0) goto B84;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x20 == 0) goto B84;
        DeckTotalPowerView.Setup(/* … */);
        DeckEditCardSelectDialog.SetBeforeData(/* … */);
        DeckEditCardSelectDialog.SetAfterData(/* … */);
        DeckEditCardSelectDialog.UpdateDeckTotalChanged(/* … */);
        DeckEditCardSelectDialog.UpdateButton(/* … */);
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x21 == 0) goto B84;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B84;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B10:
        if (x22 == 0) goto B84;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B97;

    B96:
        DeckView.DeckData.GetConvertedUserDeck(/* … */);

    B97:
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        DeckUtility.GetMasterCardsFromUserDeckAllowNull(/* … */);
        if (x8 == 0) goto B84;

    B20:
        // cmp w27, w9
        if (ArmCondition.GE) goto B85;
        if (x8 == 0) goto B84;
        if (x25 == 0) goto B84;
        // cmp w11, w10
        if (ArmCondition.LO) goto B84;
        // cmp x9, x8
        if (ArmCondition.NE) goto B84;
        if (x23 == 0) goto B84;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x23 == 0) goto B84;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B40;
        goto B84;

    B39:
        CallIndirect(x8);
        if (x23 == 0) goto B84;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B47;
        goto B62;

    B46:
        CallIndirect(x8);
        if (x0 == 0) goto B62;

    B47:
        if (x23 == 0) goto B84;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B55;
        goto B84;

    B54:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B55:
        _ = CardDeckCutOutViewDataBase.IsNot6thMember;
        if (w0 == 0) goto B62;
        if (x8 == 0) goto B84;
        // cmp w27, w9
        if (ArmCondition.HS) goto B91;
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x22 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B62:
        if (x23 == 0) goto B84;
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B70;

    B68:
        goto B71;

    B69:
        CallIndirect(x8);
        if (x0 != 0) goto B68;

    B70:

    B71:
        EventUtility.IsDeckEventBonusOverMemberCountLimit(/* … */);
        if (x8 == 0) goto B84;
        // cmp w27, w9
        if (ArmCondition.HS) goto B91;
        if (x8 == 0) goto B84;
        if (x25 == 0) goto B84;
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B82;
        goto B84;

    B81:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B82:
        if (x24 == 0) goto B84;
        // cmp w8, #0
        CardViewDataBase.SetEventBonus(/* … */);
        if (x8 == 0) goto B84;
        // cmp w27, w9
        if (ArmCondition.HS) goto B91;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        CardViewDataBase.RefreshMemorialization(/* … */);
        if (x8 != 0) goto B20;

    B84:
        UnresolvedCall();

    B85:
        DeckEditCardSelectDialog.InitializeCardList(/* … */);
        if (x0 == 0) goto B84;
        CardList.UpdateListView(/* … */);
        if (x0 == 0) goto B84;
        TailCall(Sekai.CardList.ResetListViewContentPosition);

    B88:
        CallIndirect(x8);
        if (x0 != 0) goto B96;
        goto B97;

    B91:
        UnresolvedCall();
    }

    private void SetupTotalPowerDataModels()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B5;
        if (x20 == 0) goto B22;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<TotalPowerDataModel>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B22;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B14;
        goto B22;

    B13:
        CallIndirect(x8);
        if (x21 == 0) goto B22;

    B14:
        TotalPowerDataModel.UpdateDeckData(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerDataModel>(/* … */);
        UnresolvedCall();
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B22;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B22;

    B20:
        TotalPowerDataModel.UpdateDeckData(/* … */);
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        TailCall(Unresolved);

    B21:
        CallIndirect(x8);
        if (x20 != 0) goto B20;

    B22:
        UnresolvedCall();
    }

    private void UpdateAfterTotalPower(int afterTotalPower)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        if (x0 == 0) goto B12;
        CardViewDataBase.ExistsCard(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B12;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<DeckTotalPowerView.ViewData>(/* … */);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckTotalPowerView.Setup);

    B12:
        UnresolvedCall();
    }

    private void UpdateButton()
    {
        if (x0 == 0) goto B6;
        CardViewDataBase.ExistsCard(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Behaviour.enabled;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B5:
        TailCall(Sekai.DeckEditCardSelectDialog.UpdateResetButton);

    B6:
        UnresolvedCall();
    }

    private void UpdateDecideButton()
    {
        if (x0 == 0) goto B6;
        CardViewDataBase.ExistsCard(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Behaviour.enabled;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateDeckTotalChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        if (x0 == 0) goto B21;
        SupportDeckEditCardSelectView.Hide(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B15;
        goto B21;

    B14:
        CallIndirect(x8);
        if (x20 == 0) goto B21;

    B15:
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.DeckEditCardSelectDialog.UpdateTotalPowerChanger);

    B16:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        SupportDeckEditCardSelectView.Setup(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.SupportDeckEditCardSelectView.Show);

    B21:
        UnresolvedCall();
    }

    private void UpdateResetButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 == 0) goto B23;

    B8:
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B15:
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B33;

    B22:
        CallIndirect(x8);
        if (x8 != 0) goto B8;

    B23:
        if (x0 == 0) goto B33;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B26:
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B29:
        _ = UnityEngine.Behaviour.enabled;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B32;
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    private void UpdateTotalPowerChanger()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B95;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B95;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B95;

    B10:
        DeckView.DeckData.GetTotalPowerIncludeBuff(/* … */);
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B96;

    B16:

    B96:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<DeckView.DeckData>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B25;
        goto B95;

    B24:
        CallIndirect(x8);
        if (x8 == 0) goto B95;

    B25:
        if (x0 == 0) goto B95;
        DeckView.DeckData.ContainsCard(/* … */);
        if (w0 == 0) goto B97;
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B29;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if (w0 == 0) goto B99;

    B29:
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B51;

    B97:
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        goto B101;

    B42:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B101;

    B98:
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B60;
        goto B95;

    B50:

    B51:
        CallIndirect(x8);
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x8 != 0) goto B55;
        goto B95;

    B54:
        if (x8 == 0) goto B95;

    B55:
        if (x21 == 0) goto B95;
        DeckView.DeckData.GetTotalPowerIncludeBuff(/* … */);

    B99:
        DeckEditCardSelectDialog.UpdateAfterTotalPower(/* … */);
        if (x0 == 0) goto B95;
        TailCall(Sekai.UIPartsNumberChanger.SetUpChangeAfterColorFormat);

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B95;

    B60:
        DeckView.DeckData.GetSameCharacterMember(/* … */);
        if (x0 == 0) goto B101;
        if (x0 == 0) goto B95;
        DeckView.DeckData.RemoveCharacter(/* … */);
        if (x0 == 0) goto B95;
        DeckView.DeckData.Add(/* … */);
        if (x0 == 0) goto B95;
        DeckView.DeckData.RefreshMemberInfo(/* … */);
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B67;
        _ = DeckEditCardSelectDialog._isChangeToMvDeck;
        if ((w0 & (1UL << 0)) != 0) goto B67;
        // cmp w8, #5
        if (ArmCondition.NE) goto B94;

    B67:
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x8 != 0) goto B89;
        goto B95;

    B101:
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B79;

    B76:
        if (x0 == 0) goto B95;
        DeckView.DeckData.RemoveCard(/* … */);
        goto B81;

    B78:
        CallIndirect(x8);
        if (w8 != 0) goto B76;

    B79:
        if (x0 == 0) goto B95;
        DeckView.DeckData.RemoveCharacter(/* … */);

    B81:
        if (x0 == 0) goto B95;
        DeckView.DeckData.Add(/* … */);
        if (x0 == 0) goto B95;
        DeckView.DeckData.RefreshMemberInfo(/* … */);
        if (x0 == 0) goto B95;
        DeckView.DeckData.GetTotalPowerIncludeBuff(/* … */);
        DeckEditCardSelectDialog.UpdateAfterTotalPower(/* … */);
        if (x0 == 0) goto B95;
        CardViewDataBase.ExistsCard(/* … */);
        if (x22 == 0) goto B95;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x0 != 0) goto B92;
        goto B95;

    B88:
        if (x8 == 0) goto B95;

    B89:
        if (x0 == 0) goto B95;

    B104:
        DeckView.DeckData.GetTotalPowerIncludeBuff(/* … */);
        DeckEditCardSelectDialog.UpdateAfterTotalPower(/* … */);
        if (x0 == 0) goto B95;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x0 == 0) goto B95;

    B92:
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x19 == 0) goto B95;
        TailCall(Unresolved);

    B94:
        if (x0 != 0) goto B104;

    B95:
        UnresolvedCall();
    }

    private void UpdateView(bool initialize = true)
    {
        DeckEditCardSelectDialog.SetAfterData(/* … */);
        DeckEditCardSelectDialog.UpdateDeckTotalChanged(/* … */);
        TailCall(Sekai.DeckEditCardSelectDialog.UpdateButton);
    }

    private bool get__isChangeFromMvDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B33;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B10:
        _ = DeckView.DeckData.IsExistMv6thMember;
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B20;
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B23;
        goto B33;

    B20:

    B21:
        return Result();

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B23:
        _ = DeckView.DeckData.Mv6thMemberCardId;
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B33;
        if (x19 == 0) goto B33;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B31:
        _ = DeckView.DeckData.Mv6thMemberCardId;
        // cmp w20, w0
        return Result();

    B32:
        CallIndirect(x8);
        if (x0 != 0) goto B31;

    B33:
        UnresolvedCall();
    }

    private bool get__isChangeMvDeck()
    {
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.DeckEditCardSelectDialog.get__isChangeToMvDeck);
    }

    private bool get__isChangeToMvDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B33;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B10:
        _ = DeckView.DeckData.IsExistMv6thMember;
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B20;
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B23;
        goto B33;

    B20:

    B21:
        return Result();

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B23:
        _ = DeckView.DeckData.Mv6thMemberCardId;
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B33;
        if (x19 == 0) goto B33;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B31:
        _ = DeckView.DeckData.Mv6thMemberCardId;
        // cmp w20, w0
        return Result();

    B32:
        CallIndirect(x8);
        if (x0 != 0) goto B31;

    B33:
        UnresolvedCall();
    }

    private int get__mvCardId()
    {
        _ = DeckEditCardSelectDialog._isChangeFromMvDeck;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
    }

}
