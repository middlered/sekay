// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopModel
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class BackNumberTopModel
{
    public BackNumberTopModel(AssetBundleLoader assetBundleLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private BackNumberTopCellData CreateCellData(MysekaiHousingCompetitionBackNumberTopResponse topResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.TimestampToDateTime(/* … */);
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCellData>(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerable<BackNumberTopCellData> CreateCellDataList(IReadOnlyList<MysekaiHousingCompetitionBackNumberTopResponse> topResponses)
    {
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B38;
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
        if (x0 == 0) goto B35;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x23 == 0) goto B36;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopModel.CreateCellData(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();
        if (x23 != 0) goto B11;
        goto B35;

    B28:
        UnresolvedCall();
        goto B40;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogException(/* … */);
        if (x23 != 0) goto B11;

    B35:
        UnresolvedCall();
        goto B40;

    B36:
        UnresolvedCall();
        goto B40;

    B63:
        goto B48;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        goto B43;
        goto B48;
        goto B44;

    B43:
        UnresolvedCall();

    B44:
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();

    B50:
        if (x20 == 0) goto B58;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x0 != 0) goto B60;
        return Result();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private Dictionary<int, BackNumberTopPageData> CreatePageDataDictionary(IReadOnlyList<MysekaiHousingCompetitionBackNumberTopResponse> topResponses)
    {
        if ((w8 & (1UL << 0)) != 0) goto B146;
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

    B146:
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopModel.CreateCellDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B102;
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

    B10:
        if (x20 == 0) goto B87;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x20 == 0) goto B90;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B91;
        if (x19 == 0) goto B89;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B29:
        if (x21 == 0) goto B92;
        if (w8 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B97;
        if (w8 == 0) goto B37;
        // cmp w21, w8
        if (ArmCondition.GE) goto B38;
        goto B42;

    B35:
        if (w8 != 0) goto B40;
        goto B39;

    B37:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B42;

    B38:
        if (w8 != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B94;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B93;
        UnresolvedCall();
        goto B10;

    B45:
        if (x20 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x0 != 0) goto B103;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B56;
        if (w21 != 0) goto B85;

    B56:
        if (x19 == 0) goto B102;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B58:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if ((w9 & (1UL << 0)) != 0) goto B147;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B147:
        if ((w9 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B148;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B68;
        goto B69;

    B148:
        if ((w9 & (1UL << 0)) != 0) goto B69;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B95;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;
        if (x19 == 0) goto B98;

    B73:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B99;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B86;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B73;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B149;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B80;
        goto B81;

    B149:
        if ((w9 & (1UL << 0)) != 0) goto B81;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B58;

    B83:

    B84:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B104;

    B85:
        return Result();

    B86:
        UnresolvedCall();
        goto B101;

    B87:
        UnresolvedCall();
        goto B101;

    B88:
        UnresolvedCall();
        goto B101;

    B89:
        UnresolvedCall();
        goto B101;

    B90:
        UnresolvedCall();
        goto B101;

    B91:
        UnresolvedCall();
        goto B101;

    B92:
        UnresolvedCall();
        goto B101;

    B93:
        UnresolvedCall();
        goto B101;

    B94:
        UnresolvedCall();
        goto B101;

    B95:
        UnresolvedCall();
        goto B101;

    B96:
        UnresolvedCall();
        goto B101;

    B97:
        UnresolvedCall();
        goto B101;

    B98:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B100;

    B99:
        UnresolvedCall();
        goto B101;

    B100:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();

    B101:

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        goto B140;
        goto B140;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B140;
        goto B140;
        goto B140;
        goto B132;
        goto B132;

    B132:
        // cmp w1, #1
        if (ArmCondition.NE) goto B135;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B46;
        goto B53;

    B135:
        UnresolvedCall();
        goto B143;
        goto B140;
        goto B140;
        goto B140;
        goto B140;

    B140:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        goto B84;

    B142:
        UnresolvedCall();

    B143:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UIPartsSelectorCell.ViewData[] CreateYearTabViewDataArray()
    {
        // Generated implementations: 1, 8 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B68;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B68;
        _ = System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LE) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B68;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (w9 == 0) goto B86;
        if (x1 == 0) goto B87;

    B85:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B90;
        goto B68;

    B9:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B11:
        if (w8 == 0) goto B17;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        goto B63;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B86:
        UnresolvedCall();
        if (x1 != 0) goto B85;

    B87:
        if (w10 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;

    B90:
        if (x9 == 0) goto B91;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B26;

    B91:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B31;
        goto B49;

    B93:
        CallIndirect(x9);
        if (x0 == 0) goto B49;

    B31:

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x20 == 0) goto B66;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if (x19 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B32;

    B49:
        UnresolvedCall();
        goto B67;

    B50:
        if (x21 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x20 != 0) goto B69;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B61;
        if (w22 != 0) goto B63;

    B61:
        if (x19 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B63:
        return Result();

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B51;
        goto B58;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    public BackNumberTopViewData GetViewData()
    {
        return Result();
    }

    public UniTask RefreshAsync()
    {
        // Async MoveNext: 928 bytes, 55 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopModel.RefreshChunkedCellDataArray x1
        // Generated implementations: 2, 940 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshChunkedCellDataArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B10;
        if (x19 != 0) goto B12;
        goto B13;

    B10:
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopPageData.CreateEmpty(/* … */);
        if (x19 == 0) goto B13;

    B12:
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public UniTask SetupAsync()
    {
        // Async MoveNext: 920 bytes, 43 blocks, 15 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopModel.CreatePageDataDictionary x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopModel.CreateYearTabViewDataArray x1
        // Async call: Sekai.Mysekai.Service.MysekaiHousingCompetition.BackNumberTopListService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiHousingCompetition.BackNumberTopListService.ExecuteAsync x1
        // Generated implementations: 2, 932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateSelectedYear(int value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public int get_SelectedYearIndex()
    {
        return Result();
    }

}
