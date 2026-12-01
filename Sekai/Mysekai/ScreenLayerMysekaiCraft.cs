// Sekai.Mysekai.ScreenLayerMysekaiCraft
namespace Sekai.Mysekai;

class ScreenLayerMysekaiCraft
{
    public ScreenLayerMysekaiCraft()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ApplyFixtureFilter()
    {
        if (x0 == 0) goto B3;
        Mysekai.ContentList.ContentListSelector.UpdateListViewAll(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ContentList.CraftContentListSelector.SelectFirstItem);

    B3:
        UnresolvedCall();
    }

    private void Crafted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B12:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        Mysekai.MysekaiMissionUtility.SetNoticeWait(/* … */);
        Mysekai.ScreenLayerMysekaiCraft.SetupMissionTargetForUpperTab(/* … */);
        if (x20 == 0) goto B31;
        Mysekai.ContentList.CraftContentList.RefreshSideTab(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        MysekaiUserDataUtility.IsCanCraftAnyColor(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.UpdateCells);

    B29:
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCraft.RestoreSelectItem);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B20:
        if (w8 == 0) goto B10;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        TailCall(CP.LogUtility.LogError);

    B31:
        UnresolvedCall();
    }

    private UniTask ExecuteHarvestLogData()
    {
        // Async MoveNext: 996 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.HarvestUserDataManager.WaitHarvestSync x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.get_Instance x2
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Generated implementations: 2, 1008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private MysekaiFixtureFilteredData.SearchTargetType GetSearchTargetType()
    {
        TailCall(Sekai.Mysekai.ContentList.CraftContentList.GetSearchTargetType);
    }

    private bool IsRequireSortAfterCraft(MasterMysekaiBlueprint masterMysekaiBlueprint, MasterMysekaiBlueprintTerm term)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        MysekaiUserDataUtility.IsCanCraftAnyColor(/* … */);
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Register(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnChangedFixtureFilterSetting(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B9;

    B4:
        return;

    B9:
        Mysekai.ContentList.CraftContentList.GetSearchTargetType(/* … */);
        Mysekai.MysekaiFixtureFilteredData.SaveToStorage(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.ContentList.ContentListSelector.UpdateListViewAll(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ContentList.CraftContentListSelector.SelectFirstItem);

    B8:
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x280
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        if (x0 == 0) goto B11;
        Mysekai.Inventory.CraftPreview.Release(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.ContentList.ContentListSelector.Dispose);

    B11:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x280
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B12;
        Mysekai.ContentList.CraftContentListSelector.UpdateCurrentCellDataList(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.Refresh);

    B10:
        Mysekai.ScreenLayerMysekaiCraft.SetupContentList(/* … */);
        Mysekai.ScreenLayerMysekaiCraft.SetupCraftPreview(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSearch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.ContentList.CraftContentList.GetSearchTargetType(/* … */);
        TailCall(Sekai.Mysekai.MysekaiFixtureTagUtility.ShowMysekaiFixtureSearchDialog);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void RestoreSelectItem(MasterMysekaiBlueprint blueprint, MasterMysekaiBlueprintTerm term)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B7:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B12:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B28:
        if (x22 == 0) goto B26;
        Mysekai.ContentList.CraftContentList.GetCellDataIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B33;
        if (x0 == 0) goto B26;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B26;
        if (x0 == 0) goto B26;
        UI.ListView.SetContentFirstIndex(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCraft.UpdateSelectContent);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B20:
        if (w8 == 0) goto B10;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(CP.LogUtility.LogError);

    B33:
        return;

    B26:
        UnresolvedCall();
    }

    private void SaveCheckedBirthdayPartyCraft()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetCurrentMasterBirthdayPartyByMysekaiLoginTime(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (x0 == 0) goto B16;
        if (ArmCondition.LT) goto B17;
        goto B9;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B14;

    B9:
        if (x27 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        goto B8;

    B14:
        if ((w26 & (1UL << 0)) == 0) goto B17;
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);
        goto B17;

    B16:
        if (ArmCondition.GE) goto B20;

    B17:
        if (x0 == 0) goto B20;
        Mysekai.ContentList.CraftContentListSelector.ShowBirthdayAnniversaryBadgeIfNeeded(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void SaveCheckedLimitedTermCraft()
    {
        // Generated implementations: 1, 24 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMysekaiBlueprintsTermInSession(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (w8 == 0) goto B8;
        if (x22 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B17;
        ImprovedLinq.SequenceEqual<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);

    B15:
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.ContentList.CraftContentListSelector.ShowLimitedTermCraftBadgeIfNeeded);

    B17:
        UnresolvedCall();
    }

    private void SaveSelectedTopTab()
    {
        // cmp w8, #0x15
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0x16
        if (ArmCondition.NE) goto B30;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCraft.SaveCheckedBirthdayPartyCraft);

    B29:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCraft.SaveCheckedLimitedTermCraft);

    B30:
        return;
    }

    private void SelectContent(ContentListBase contentListBase, object obj, int selectIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B15;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B7:
        if (x21 == 0) goto B25;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiCraft.SetupCraftPreview(/* … */);
        if (x0 == 0) goto B20;

    B21:
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B15:
        return;

    B25:
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiCraft.SetupCraftPreview(/* … */);
        if (x0 != 0) goto B21;

    B20:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B17:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCraft.UpdateSelectContent);
    }

    private void SetupContentList()
    {
        // Generated implementations: 1, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        Mysekai.ContentList.ContentListSelector.SetTabClickSe(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.ContentList.CraftContentListSelector.SelectFirstItem(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCraft.SetupMissionTargetForUpperTab);

    B12:
        UnresolvedCall();
    }

    private void SetupCraftPreview(CraftCellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B11;
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        Mysekai.Inventory.CraftPreview.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B11:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.SetupEmpty);

    B7:
        UnresolvedCall();
    }

    private void SetupMissionTargetForUpperTab()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B7;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B6:
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableMission;
        if (w0 == 0) goto B14;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.MysekaiMissionRequireData.IsCraftFixture;
        if (x20 == 0) goto B15;
        Mysekai.ContentList.CraftContentListSelector.SetMissionTarget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.MysekaiMissionRequireData.IsCraftTool;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.ContentList.CraftContentListSelector.SetMissionTarget);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void UpdateSelectContent(int selectIndex)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailJumpIndirect(x4);

    B6:
        UnresolvedCall();
    }

    private static ContentListType[] get_ContentListTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        return Result();
    }

}
