// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultView
{
    public LotteryResultView()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase..ctor);
    }

    public void ApplySubmitEnable(bool enable, bool coverInteractable = true)
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView.SetEnable);

    B7:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.Dispose(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.ForceLotteryButton.Dispose(/* … */);
        if (x0 == 0) goto B4;
        UI.ListView.Clear(/* … */);
        if (x19 == 0) goto B4;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B4:
        UnresolvedCall();
    }

    private void OnCreateLotteryResultCell(ListViewItem cell, int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w20 & (1UL << 31)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w20 & (1UL << 31)) != 0) goto B12;

    B6:
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B12;
        // cmp w9, w20
        if (ArmCondition.LE) goto B12;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B13;

    B12:
        return;

    B13:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell.Setup);

    B14:
        UnresolvedCall();
    }

    public override UniTask PlayListInAnimationAsync()
    {
        // Async MoveNext: 1184 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.UI.ListView.OnExcuteAllCell x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask PlayListOutAnimationAsync()
    {
        // Async MoveNext: 1184 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.UI.ListView.OnExcuteAllCell x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStampAnimationIfNeededAsync()
    {
        // Async MoveNext: 1184 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.UI.ListView.OnExcuteAllCell x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Refresh()
    {
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.SetupBgImage(/* … */);
        if (x20 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.RefreshTheme(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.RefreshPeriod(/* … */);
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.LotteryResultTab.Refresh(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B4;

    B6:
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.RefreshMessageText(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetEnabled(/* … */);
        goto B24;

    B16:
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetDisabled(/* … */);

    B24:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView.Refresh);

    B20:
        UnresolvedCall();
    }

    public void RefreshForceLotteryButton()
    {
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetEnabled);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetDisabled);

    B6:
        UnresolvedCall();
    }

    public void RefreshLotteryResultListView()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B4:
        UnresolvedCall();
    }

    private void RefreshLotteryResultTabs()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        Mysekai.MysekaiHousingCompetition.LotteryResultTab.Refresh(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void RefreshMessageText()
    {
        if (x8 == 0) goto B8;
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B8:
        UnresolvedCall();
    }

    private void RefreshSearchSubmitButton()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void SetForceLotteryButtonDisabled()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetDisabled);

    B5:
        UnresolvedCall();
    }

    private void SetForceLotteryButtonEnabled()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ForceLotteryButton.SetEnabled);

    B5:
        UnresolvedCall();
    }

    public void Setup(AssetBundleLoader bundleLoader, LotteryResultViewData viewData, Action<int> onTabIndexChanged, Action onSearchSubmitCallback, Action onClickForceLottery, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked, Action onSubmitSelected, Action onShowSubmittedInfo, bool enableSubmitButton)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.SetupBgImage(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.Setup(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView.SetupLotteryResultTabs(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B11;
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.ForceLotteryButton.Setup(/* … */);
        if (x23 == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView.SetEnable(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private void SetupBgImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B15;

    B4:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);

    B13:
        return;

    B14:
        if (x20 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B31;

    B16:
        UnresolvedCall();
        goto B31;

    B17:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupHeaderView()
    {
        if (x9 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView.Setup);

    B3:
        UnresolvedCall();
    }

    private void SetupLotteryResultListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void SetupLotteryResultTabs()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B10;
        goto B38;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;

    B10:
        goto B40;

    B39:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B38;

    B40:
        // cmp x22, x9
        if (ArmCondition.GE) goto B37;
        if (x9 == 0) goto B38;
        if (x9 == 0) goto B38;
        // cmp x22, x10
        if (ArmCondition.GE) goto B37;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B18:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B23:
        if (w8 != 0) goto B39;
        goto B34;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B26:
        if (x21 == 0) goto B35;
        if (x20 == 0) goto B38;
        Mysekai.MysekaiHousingCompetition.LotteryResultTab.Setup(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResultTab.Show(/* … */);
        if (x8 != 0) goto B40;
        goto B38;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B34:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B20;
        goto B19;

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    private void SetupTabGroup()
    {
        if (x0 == 0) goto B4;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B4:
        UnresolvedCall();
    }

}
