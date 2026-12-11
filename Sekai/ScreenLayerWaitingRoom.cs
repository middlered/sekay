// Sekai.ScreenLayerWaitingRoom
namespace Sekai;

class ScreenLayerWaitingRoom
{
    public ScreenLayerWaitingRoom()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateCellData()
    {
        // Generated implementations: 1, 32 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B44;
        // cmp w8, #1
        if (x20 == 0) goto B27;
        if (ArmCondition.LT) goto B36;
        goto B54;

    B53:
        // cmp w25, w8
        if (ArmCondition.GE) goto B36;

    B54:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B58;
        _ = MasterCard.IsOnlyAfterTraining;
        // cmp w8, #0
        if (ArmCondition.LE) goto B53;
        if (w0 == 0) goto B60;

    B21:
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        if (x23 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B21;
        goto B53;

    B58:
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;

    B60:

    B24:
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        if (x23 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B24;
        goto B53;

    B27:
        if (ArmCondition.LT) goto B36;

    B63:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B34;
        _ = MasterCard.IsOnlyAfterTraining;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        goto B49;

    B34:
        // cmp w8, #1
        if (ArmCondition.GE) goto B49;

    B35:
        // cmp w19, w8
        if (ArmCondition.LT) goto B63;

    B36:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B44;
        if (x20 == 0) goto B45;

    B39:
        // cmp x21, x8
        if (ArmCondition.GE) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<CardList.CellData>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B42:
        // cmp x21, x8
        if (ArmCondition.HS) goto B47;
        UnresolvedCall();
        if (x19 != 0) goto B39;

    B44:
        UnresolvedCall();

    B45:
        // cmp w8, #0
        if (ArmCondition.GT) goto B44;

    B46:
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        if (x19 == 0) goto B44;
        // cmp w23, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Init()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        ScreenLayerWaitingRoom.CreateCellData(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = SortFilterSettingData.SortOrderBy;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        CardList.Initialize(/* … */);
        if (x8 == 0) goto B18;
        if (w9 == 0) goto B19;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        ScreenLayerWaitingRoom.UpdateMaterialNumData(/* … */);
        ScreenLayerWaitingRoom.UpdateDecideButtonStatus(/* … */);
        if (x0 == 0) goto B18;
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void InitCurrentGetMaterials()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.MaterialData>(/* … */);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B7:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.MaterialData>(/* … */);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeSortOrderBy(SortOrderBy sortOrderBy)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.SortFilterSettingData.SetSortOrderBy);

    B3:
        UnresolvedCall();
    }

    private void OnClickCell(CardThumbnailViewDataBase data)
    {
        if (x1 == 0) goto B4;
        if (x9 == 0) goto B4;
        // cmp w8, #0
        ScreenLayerWaitingRoom.UpdateGetMaterial(/* … */);
        if (x0 == 0) goto B4;
        CardList.UpdateListView(/* … */);
        TailCall(Sekai.ScreenLayerWaitingRoom.UpdateDecideButtonStatus);

    B4:
        UnresolvedCall();
    }

    private void OnClickConfirmOK(List<UserCard> exchangeCards)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<UserCardExchangeRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.<>c__DisplayClass23_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w1 & (1UL << 31)) != 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        goto B4;

    B15:
        if (x1 == 0) goto B25;
        UnresolvedCall();
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserCardExchangeAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B22:
        UnresolvedCall();
        goto B26;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickDecide()
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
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

    B43:
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.<>c__DisplayClass22_0>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B12;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B31;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B31;
        WaitingRoomExchangeConfirmDialog.Setup(/* … */);
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickWaitingRoomExchangeResultDialogOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B12;

    B11:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B8:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        // cmp w10, w9
        if (ArmCondition.LO) goto B9;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        return;
    }

    private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.FilterCostumeType[] costumes, CardList.SortKey key, int[] unCheckedCharacterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B47;
        if (x9 == 0) goto B47;
        // cmp w10, w26
        if (ArmCondition.NE) goto B8;
        // cmp w10, w11
        if (ArmCondition.NE) goto B8;
        // cmp w10, w11
        if (ArmCondition.NE) goto B8;
        // cmp w9, w25
        if (ArmCondition.EQ) goto B35;

    B8:
        ScreenLayerWaitingRoom.UpdateAllCardSelect(/* … */);
        ScreenLayerWaitingRoom.InitCurrentGetMaterials(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B46;
        goto B10;

    B23:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x8 == 0) goto B47;
        if (w9 == 0) goto B48;
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B47;
        System.Int32.ToString(/* … */);
        if (x27 == 0) goto B47;
        CallIndirect(x9);
        if (x8 == 0) goto B47;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B47;
        System.Int32.ToString(/* … */);
        if (x27 == 0) goto B47;
        CallIndirect(x9);
        if (x8 == 0) goto B47;

    B35:
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        if (x0 == 0) goto B47;
        CardList.UpdateDialogSetting(/* … */);
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        return;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x27 == 0) goto B24;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFilterOK(CardListFilterSortSettingData settingData)
    {
        if (x1 == 0) goto B2;
        ScreenLayerWaitingRoom.OnFilterOK(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void OnFinishedPutUserCardExchangeAPI(APICore<UserCardExchangeRequest, UserCardExchangeResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B10;
        WaitingRoomExchangeResultDialog.Setup(/* … */);
        TailCall(Sekai.ScreenLayerWaitingRoom.Init);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B23:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 != 0) goto B27;
        goto B14;

    B25:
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
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B14;

    B27:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B20;

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B28:
        ScreenManager.ShowBackground(/* … */);
        TailCall(Sekai.ScreenLayerWaitingRoom.Init);

    B12:
        UnresolvedCall();
        CallConstructor<CardWaitingRoomSortFilterConfig>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B20:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B28;

    B14:
        UnresolvedCall();
    }

    private void OnLongPressCell(CardThumbnailViewDataBase data)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CardList.BackupScrollPosition);

    B5:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void UpdateAllCardSelect(bool selected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        // cmp w20, #0

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B5;
        if (x8 == 0) goto B19;
        ScreenLayerWaitingRoom.UpdateGetMaterial(/* … */);
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B21;
        CardList.UpdateListView(/* … */);
        ScreenLayerWaitingRoom.UpdateDecideButtonStatus(/* … */);
        return;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateDecideButtonStatus()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B11;

    B6:
        // cmp w0, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    private void UpdateGetMaterial(CardRarityType rarity, int num)
    {
        // Generated implementations: 2, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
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

    B47:
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.<>c__DisplayClass27_0>(/* … */);
        if (x22 == 0) goto B46;
        if (w20 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterCardExchangeResources(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B15;

    B44:

    B14:
        // cmp w25, w8
        if (ArmCondition.GE) goto B30;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B46;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B46;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B42;
        if (x23 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.MaterialData>(/* … */);
        if (x22 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B27:
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B44;

    B46:
        UnresolvedCall();

    B30:
        ScreenLayerWaitingRoom.InitCurrentGetMaterials(/* … */);
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B42;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B46;
        CallIndirect(x9);
        if (x8 == 0) goto B46;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B42;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B46;
        CallIndirect(x9);

    B41:
        return;

    B42:
        UnresolvedCall();
    }

    private void UpdateMaterialNumData()
    {
        // Generated implementations: 4, 304 bytes total.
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

    B2:
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterCardExchangeResources(/* … */);
        if (w8 == 0) goto B59;
        if (x20 != 0) goto B11;
        goto B60;

    B59:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B60:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x20 != 0) goto B17;
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        if (x20 != 0) goto B23;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B56;
        // cmp w8, w9
        if (ArmCondition.NE) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;

    B72:
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.<>c__DisplayClass26_0>(/* … */);
        // cmp w28, w8
        if (ArmCondition.HS) goto B57;
        if (x21 == 0) goto B56;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerWaitingRoom.MaterialData>(/* … */);
        if (x8 == 0) goto B56;
        if (x22 == 0) goto B56;
        if (x23 == 0) goto B36;
        if (x0 != 0) goto B37;
        goto B56;

    B36:
        if (x0 == 0) goto B56;

    B37:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B56;
        // cmp w28, w9
        if (ArmCondition.HS) goto B57;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B56;
        CallIndirect(x9);
        // cmp w9, w8
        if (ArmCondition.LT) goto B72;
        goto B51;

    B42:
        UnresolvedCall();
        if (x8 == 0) goto B56;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B45:
        if (w8 == 0) goto B54;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        CP.LogUtility.LogError(/* … */);

    B51:
        return;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
    }

}
