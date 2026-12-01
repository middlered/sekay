// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List;

class BackNumberListModel
{
    public BackNumberListModel(AssetBundleLoader assetBundleLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListViewData>(/* … */);
        TailCall(Unresolved);
    }

    private CellViewData CreateCellData(UserMysekaiHousingCompetitionBackNumber userBackNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitId>(/* … */);
        FriendUtility.IsFriend(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.IsSelf(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public EntryRequestData CreateEntryRequestData(SubmitId submitId)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        UnresolvedCall();
        goto B8;

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.BackNumber.EntryRequestData>(/* … */);
        return Result();

    B7:
        UnresolvedCall();

    B8:
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        if (w8 == 0) goto B19;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B21:
        UnresolvedCall();
    }

    private Dictionary<int, CellViewData[]> CreatePageDataDictionary(IReadOnlyList<UserMysekaiHousingCompetitionBackNumber> userBackNumbers)
    {
        // Generated implementations: 4, 480 bytes total.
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
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x1 != 0) goto B68;
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B74;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B62;
        // cmp w8, #1
        if (x20 == 0) goto B25;
        if (ArmCondition.LT) goto B26;

    B71:
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.CreateCellData(/* … */);
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B71;
        goto B26;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B18:
        if (w8 == 0) goto B60;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        CP.LogUtility.LogError(/* … */);

    B74:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B76;

    B25:
        if (ArmCondition.GE) goto B63;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        ColorUtility.Create(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = System.DateTime.Year;
        UnresolvedCall();
        System.String.Format(/* … */);
        _ = System.DateTime.Month;
        UnresolvedCall();
        System.String.Format(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        Extensions.CollectionExtensions.Chunk<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B39;
        if (x20 != 0) goto B43;
        goto B40;

    B39:
        UnresolvedCall();
        if (x20 != 0) goto B43;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B48;
        if (x20 == 0) goto B49;

    B45:
        if (w8 == 0) goto B52;

    B46:
        if (x21 != 0) goto B75;
        goto B53;

    B48:
        UnresolvedCall();
        if (x20 != 0) goto B45;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B52:
        UnresolvedCall();
        if (x21 != 0) goto B75;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B76:
        return Result();

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B62:
        UnresolvedCall();

    B63:
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.CreateCellData(/* … */);
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    public BackNumberListViewData GetViewData()
    {
        return Result();
    }

    private static bool IsSelf(long ownerUserId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B23;

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B5:
        if (w8 == 0) goto B18;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B21;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp x8, x19
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B18:
        UnresolvedCall();
        goto B6;

    B19:
        UnresolvedCall();
    }

    public UniTask RefreshAsync()
    {
        // Async MoveNext: 928 bytes, 44 blocks, 15 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.CreatePageDataDictionary x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.RefreshViewData x1
        // Async call: Sekai.Mysekai.Service.MysekaiHousingCompetition.BackNumberListService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiHousingCompetition.BackNumberListService.ExecuteAsync x1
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

    private void RefreshViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.Create(/* … */);
        if (x19 == 0) goto B12;
        goto B14;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B12;

    B14:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListViewData.Refresh);

    B12:
        UnresolvedCall();
    }

    public void SetMysekaiHousingCompetitionId(int value)
    {
        return;
    }

    public int get_MysekaiHousingCompetitionId()
    {
        return Result();
    }

}
