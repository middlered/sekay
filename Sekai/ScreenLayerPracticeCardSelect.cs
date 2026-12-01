// Sekai.ScreenLayerPracticeCardSelect
namespace Sekai;

class ScreenLayerPracticeCardSelect
{
    public ScreenLayerPracticeCardSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateCardData()
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B14;

    B20:
        // cmp x23, x8
        if (ArmCondition.GE) goto B15;
        // cmp x23, x8
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        CallConstructor<CardList.CellData>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B22:
        // cmp x23, x8
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        if (x25 != 0) goto B20;

    B14:
        UnresolvedCall();

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateCellData()
    {
        TailCall(Sekai.ScreenLayerPracticeCardSelect.CreateCardData);
    }

    private void InitializeData()
    {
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

    B2:
        EventUtility.GetDisplayableMasterEvent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DeckUtility.GetMainDeckCards(/* … */);
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B74:
        if (x8 == 0) goto B60;

    B6:

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w26 == 0) goto B78;
        // cmp w26, #1
        if (ArmCondition.EQ) goto B74;
        if (x8 == 0) goto B59;
        if (x27 == 0) goto B61;
        UnresolvedCall();
        goto B6;

    B78:
        if (x8 == 0) goto B62;
        goto B6;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        DeckUtility.GetMainDeck(/* … */);
        DeckUtility.GetMasterCardsFromUserDeckAllowNull(/* … */);
        if (x8 == 0) goto B55;

    B27:
        // cmp w19, w9
        if (ArmCondition.GE) goto B56;
        if (x23 == 0) goto B55;
        if (x20 == 0) goto B55;
        // cmp w8, w9
        if (ArmCondition.NE) goto B32;
        goto B41;

    B32:
        // cmp w8, w9
        if (ArmCondition.NE) goto B34;
        goto B41;

    B34:
        if (x27 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.EQ) goto B40;
        // cmp w24, w8
        if (ArmCondition.LT) goto B37;

    B39:
        goto B41;

    B40:

    B41:
        UnresolvedCall();
        CallConstructor<UI.CardListCell.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<CardList.CellData>(/* … */);
        if (x21 == 0) goto B55;
        if (x24 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B44:
        // cmp w19, w8
        if (ArmCondition.HS) goto B57;
        UnresolvedCall();
        if (x8 == 0) goto B55;
        // cmp w19, w9
        if (ArmCondition.HS) goto B57;
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x21 == 0) goto B55;
        EventUtility.IsDeckEventBonusOverMemberCountLimit(/* … */);
        if (x8 == 0) goto B55;
        // cmp w19, w9
        if (ArmCondition.HS) goto B57;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        // cmp w8, w9
        CardViewDataBase.SetEventBonus(/* … */);
        if (x8 != 0) goto B27;

    B55:
        UnresolvedCall();

    B56:
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();
        goto B80;

    B60:
        UnresolvedCall();
        goto B80;

    B61:
        UnresolvedCall();
        goto B80;

    B62:
        UnresolvedCall();

    B80:
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeSortFilterSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B77;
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

    B77:
        if (w9 == 0) goto B92;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B93;

    B79:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B94;

    B7:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B49;
        goto B10;

    B80:
        if (x20 == 0) goto B49;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B52;
        // cmp x8, x9
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        System.Enum.GetName(/* … */);
        System.Type.GetTypeFromHandle(/* … */);
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B53;
        // cmp x8, x9
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.GT) goto B86;
        if (w8 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        CallConstructor<CardSpecialTrainingSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B86:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B89;
        // cmp w8, #3
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        CallConstructor<CardSkillPracticeSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B34:
        UnresolvedCall();
        CallConstructor<CardPracticeSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B89:
        UnresolvedCall();
        CallConstructor<CardMasterLessonSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B38:

    B39:
        UnresolvedCall();
        if (x0 == 0) goto B47;
        if (x9 == 0) goto B91;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B91:
        UnresolvedCall();
        goto B95;

    B92:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B79;

    B93:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;

    B94:
        UnresolvedCall();

    B45:

    B95:
        CallIndirect(x9);

    B47:
        if (x19 != 0) goto B57;
        return;

    B49:
        UnresolvedCall();
        goto B55;

    B50:
        UnresolvedCall();
        goto B55;

    B51:
        UnresolvedCall();
        goto B55;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B57:
        UnresolvedCall();
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;

    B96:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        goto B39;

    B98:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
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

    B2:
        if (x20 == 0) goto B39;
        if (x8 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.GT) goto B48;
        if (w8 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B39;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        SpecialTrainingConfirmDialog.Setup(/* … */);
        goto B37;

    B48:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #3
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 != 0) goto B36;
        goto B39;

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B39;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B16:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        goto B37;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 != 0) goto B36;
        goto B39;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B39;

    B36:

    B37:
        if (x0 == 0) goto B39;
        CardList.BackupScrollPosition(/* … */);
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnCloseSpecialTrainingDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w19 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnExecutedSpecialTraining()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.ScreenLayerNewSpecialTrainingAnimation.Setup);

    B10:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.FilterCostumeType[] costumes, CardList.SortKey key, int[] unCheckedCharacterIds)
    {
        if (x8 == 0) goto B20;
        // cmp w8, #3
        if (ArmCondition.HI) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CardList.UpdateDialogSetting(/* … */);
        if (x0 == 0) goto B20;
        TailJumpIndirect(x2);

    B20:
        UnresolvedCall();
    }

    private void OnFilterOK(CardListFilterSortSettingData settingData)
    {
        if (x1 == 0) goto B2;
        ScreenLayerPracticeCardSelect.OnFilterOK(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void OnFinishSpecialTrainingAnimation()
    {
        // Generated implementations: 1, 56 bytes total.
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

    B2:
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<SpecialTrainingResultSubWindowDialog.DataShip>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B20;
        PracticeResultDialogBase<object>.Setup(/* … */);
        if (x0 == 0) goto B20;
        CardList.BackupScrollPosition(/* … */);
        ScreenLayerPracticeCardSelect.CreateCardData(/* … */);
        ScreenLayerPracticeCardSelect.InitializeData(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = SortFilterSettingData.SortOrderBy;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        CardList.Initialize(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B20;
        ScreenLayerInsertNoti.Execute(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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
        ScreenLayerPracticeCardSelect.SetTabList(/* … */);
        ScreenLayerPracticeCardSelect.CreateCardData(/* … */);
        ScreenLayerPracticeCardSelect.InitializeData(/* … */);
        ScreenLayerPracticeCardSelect.InitializeSortFilterSetting(/* … */);
        if (x8 == 0) goto B13;
        ScreenLayerPracticeCardSelect.UpdateCardListType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = SortFilterSettingData.SortOrderBy;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        CardList.Initialize(/* … */);
        TailCall(Unresolved);

    B13:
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

    private void OnSelectCellTabList(UIPartsLeftTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x1 == 0) goto B26;
        // cmp w11, w9
        if (ArmCondition.LO) goto B27;
        // cmp x10, x8
        if (ArmCondition.NE) goto B27;
        // cmp w11, w9
        if (ArmCondition.LO) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        if (x8 != 0) goto B10;
        goto B16;

    B26:
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B10:
        ScreenLayerPracticeCardSelect.UpdateCardListType(/* … */);
        ScreenLayerPracticeCardSelect.CreateCardData(/* … */);
        ScreenLayerPracticeCardSelect.InitializeData(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = SortFilterSettingData.SortOrderBy;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B16;
        CardList.Initialize(/* … */);
        return;

    B16:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SetTabList()
    {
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

    B2:
        if (x8 == 0) goto B5;
        if (w8 != 0) goto B24;
        goto B21;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        if (w8 == 0) goto B28;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B21:
        if (x8 == 0) goto B27;
        // cmp w9, w10
        if (ArmCondition.HS) goto B28;
        UnresolvedCall();

    B24:
        ScreenLayerPracticeCardSelect.SetupSkillPracticeTab(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        TailJumpIndirect(x4);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSkillPracticeTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        FacilityUtility.CheckReleased(/* … */);
        if (x8 == 0) goto B8;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B9;
        if (x19 == 0) goto B8;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        FacilityUtility.GetReleaseConditionsText(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void UpdateCardListType(CardGrowthType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        // cmp w19, #1
        if (ArmCondition.GT) goto B29;
        if (w19 == 0) goto B14;
        // cmp w19, #1
        if (ArmCondition.NE) goto B33;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        goto B20;

    B29:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w19, #3
        if (ArmCondition.NE) goto B33;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        goto B20;

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B9:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        return;

    B14:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        goto B20;

    B16:
        if (x8 == 0) goto B21;
        UnresolvedCall();

    B20:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

}
