// Sekai.ScreenLayerCardList
namespace Sekai;

class ScreenLayerCardList
{
    static ScreenLayerCardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ScreenLayerCardList()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x22 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B13;

    B19:
        // cmp x23, x8
        if (ArmCondition.GE) goto B14;
        // cmp x23, x8
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        CallConstructor<CardList.CellData>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B21:
        // cmp x23, x8
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x25 != 0) goto B19;

    B13:
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsAnyMemorialDisplayStateOutdated()
    {
        if (x8 == 0) goto B7;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B6;
        _ = CardList.CellData.IsDisplayStateOutdated;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:

    B8:
        return Result();

    B9:
        return Result();
    }

    private bool IsCellDataUpToDate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp x21, x8
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        // cmp x21, x8
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B17;

    B9:
        // cmp x20, x9
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B13;
        _ = CardList.CellData.IsDisplayStateOutdated;
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 != 0) goto B9;

    B13:
        UnresolvedCall();

    B14:

    B15:
        return Result();

    B16:
        return Result();

    B17:
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeSortOrderBy(SortOrderBy sortOrderBy)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private void OnClickCell(CardThumbnailViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CardList.BackupScrollPosition(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        UnresolvedCall();
    }

    private void OnClickWaitingRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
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
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        CardList.UpdateDialogSetting(/* … */);
        if (x0 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    private void OnFilterOK(CardListFilterSortSettingData settingData)
    {
        if (x1 == 0) goto B2;
        ScreenLayerCardList.OnFilterOK(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B29;

    B26:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 != 0) goto B30;
        goto B23;

    B28:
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
        if (w8 != 0) goto B26;

    B29:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B23;

    B30:
        ScreenLayerCardList.IsCellDataUpToDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
        CallConstructor<CardListSortFilterConfig>(/* … */);
        UnresolvedCall();
        ScreenLayerCardList.CreateCellData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (w9 != 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B15:
        if (x9 == 0) goto B23;
        if (x8 == 0) goto B23;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        CardList.InitializeAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        TailCall(Sekai.ScreenLayerCardList.SetCallback);

    B23:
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
        if (x8 == 0) goto B8;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B8:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B4:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

}
