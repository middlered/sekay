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
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #4
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B36;
        UnresolvedCall();
        goto B34;

    B30:
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B36;
        UnresolvedCall();

    B34:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        goto B46;

    B36:
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B40:
        if (x20 != 0) goto B46;
        goto B14;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B43:
        if (w8 == 0) goto B39;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B45:
        UnresolvedCall();
        if (x20 == 0) goto B14;

    B46:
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

    private void ExecuteMemorializationAPI(int cardId)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B6;
        CardMemorialUtility.HasEnoughStorageForMemorialAnimation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<Api.PostUserCardMemorializationApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        TailCall(Sekai.CardMemorialUtility.ShowStorageShortageDialog);

    B11:
        UnresolvedCall();
    }

    private ScreenLayerPracticeCardSelect.TabCellData[] GetDisplayTabCellDataList()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CardMemorialUtility.IsPublishedMemorializationFeature(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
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
        if (x20 == 0) goto B50;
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
        if (ArmCondition.NE) goto B51;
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
        if (ArmCondition.LE) goto B84;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B104;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B88;
        // cmp w8, #4
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        CallConstructor<CardMemorialSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B84:
        if (w8 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        CallConstructor<CardSpecialTrainingSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B104:
        UnresolvedCall();
        CallConstructor<CardMasterLessonSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B88:
        UnresolvedCall();
        CallConstructor<CardSkillPracticeSortFilterConfig>(/* … */);
        UnresolvedCall();
        goto B80;

    B34:
        UnresolvedCall();
        CallConstructor<CardPracticeSortFilterConfig>(/* … */);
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

    private bool IsMemorialDisplayTarget(UserCard card)
    {
        if (x1 == 0) goto B2;
        CardMemorialUtility.GetCurrentDisplayState(/* … */);
        // cmp w0, #1
        // ccmp w0, #4, #4, ne
        return Result();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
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

    B3:
        if (x8 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LE) goto B43;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B71;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #4
        if (ArmCondition.NE) goto B12;
        if (x20 == 0) goto B39;
        ScreenLayerPracticeCardSelect.ShowMemorialMissionListDialog(/* … */);
        if (x0 != 0) goto B38;
        goto B39;

    B43:
        if (w8 == 0) goto B75;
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
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        SpecialTrainingConfirmDialog.Setup(/* … */);
        if (x0 != 0) goto B38;
        goto B39;

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<ScreenLayerMasterLesson.BootArgs>(/* … */);
        if (x21 == 0) goto B39;
        goto B78;

    B6:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<ScreenLayerSkillPracticeItemSelect.BootArgs>(/* … */);
        if (x21 == 0) goto B39;
        goto B78;

    B75:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x21 == 0) goto B39;

    B78:
        ScreenManager.PushUIScreen(/* … */);
        if (x0 != 0) goto B38;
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
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B39;

    B38:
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

    private void OnCloseEventPointEarnedDialog()
    {
        TailCall(Sekai.ScreenLayerPracticeCardSelect.ShowMemorializationNoti);
    }

    private void OnCloseMemorializeResultDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        EventPointEarnedSubWindowDialog.Setup(/* … */);
        return;

    B8:
        TailCall(Sekai.ScreenLayerPracticeCardSelect.ShowMemorializationNoti);

    B9:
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
        UnresolvedCall();
        TailCall(Unresolved);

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

    private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.FilterCostumeType[] costumes, CardList.SortKey key, int[] unCheckedCharacterIds, CardList.FilterMemorial memorial)
    {
        if (x8 == 0) goto B20;
        // cmp w8, #4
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
        if (x8 == 0) goto B20;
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

    private void OnFinishMemorialAnimation(int cardId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        ScreenLayerPracticeCardSelect.RefreshCardList(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B12;

    B10:
        CardMemorializeResultSubWindowDialog.Setup(/* … */);
        return;

    B11:
        if (x19 != 0) goto B10;

    B12:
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

    private void OnFinishedMemorializationAPI(APICore<EmptyRequest, UserCardMemorializationResponse> apiCore, int cardId)
    {
        // Generated implementations: 2, 340 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x21 == 0) goto B20;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x22 == 0) goto B20;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        HomeMemberIllustConstants.AddNewMemorialIllusts(/* … */);
        HomeMemberIllustConstants.RefreshHeaderMenuBadge(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CardMemorialUtility.PlayCardMemorialAnimationAsync(/* … */);
        if (w8 == 0) goto B15;
        if (x2 != 0) goto B19;
        goto B16;

    B13:
        return;

    B14:
        TailCall(Sekai.ScreenLayerPracticeCardSelect.RefreshCardList);

    B15:
        UnresolvedCall();
        if (x2 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B20:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 != 0) goto B20;
        goto B13;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B13;

    B20:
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

    private void RefreshCardList()
    {
        ScreenLayerPracticeCardSelect.CreateCardData(/* … */);
        ScreenLayerPracticeCardSelect.InitializeData(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = SortFilterSettingData.SortOrderBy;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x19 == 0) goto B6;
        CardList.Initialize(/* … */);
        return;

    B6:
        UnresolvedCall();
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
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        // cmp w8, #4
        if (ArmCondition.LS) goto B28;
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
        ScreenLayerPracticeCardSelect.GetDisplayTabCellDataList(/* … */);
        if (x20 == 0) goto B27;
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

    private void ShowMemorialMissionListDialog(int cardId)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardDetailMemorialViewData>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardMemorialMissionListDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void ShowMemorializationNoti()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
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

    private void UpdateCardListType(CardGrowthType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        // cmp w19, #1
        if (ArmCondition.LE) goto B27;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B41;
        // cmp w19, #4
        if (ArmCondition.NE) goto B33;
        if (x8 == 0) goto B21;
        TailCall(Unresolved);

    B27:
        if (w19 == 0) goto B43;
        // cmp w19, #1
        if (ArmCondition.NE) goto B33;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        goto B20;

    B31:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        goto B20;

    B41:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        goto B20;

    B43:
        if (x8 == 0) goto B21;
        UnresolvedCall();

    B20:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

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

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

}
