// Sekai.ScreenLayerHomeMemberIllustSettingPresenter
namespace Sekai;

class ScreenLayerHomeMemberIllustSettingPresenter
{
    public ScreenLayerHomeMemberIllustSettingPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void DiscardScrollBackup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.CardList.ResetBackupScrollPosition);

    B15:
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    private void DisposePreloadedHomeResources()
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
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHome.DisposePreloadedMemberIllustEnterResources);

    B12:
        UnresolvedCall();
    }

    public SlotEditData[] GetCurrentSlots()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool HasSlotChange()
    {
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B9;

    B3:
        // cmp x10, x9
        if (ArmCondition.GE) goto B11;
        if (x9 == 0) goto B9;
        // cmp x10, x11
        if (ArmCondition.HS) goto B13;
        if (x0 == 0) goto B9;
        SlotEditData.Equals(/* … */);
        if (w0 == 0) goto B12;
        if (x8 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool IsCardGrayedOut(CardThumbnailViewDataBase data)
    {
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B14;
        ScreenLayerHomeMemberIllustSettingModel.IsCardInSlotWithAnimation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B8;
        if ((w9 & (1UL << 31)) != 0) goto B9;

    B8:
        return Result();

    B9:

    B10:
        // cmp x20, x9
        if (ArmCondition.GE) goto B4;
        if (x0 == 0) goto B4;
        _ = SlotEditData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 != 0) goto B10;

    B14:
        UnresolvedCall();
    }

    private void OnChangeSortOrderBy(SortOrderBy sortOrderBy)
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        SortFilterSettingData.SetSortOrderBy(/* … */);
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void OnClickCardCell(CardThumbnailViewDataBase data)
    {
        if (x1 == 0) goto B19;
        if (x0 == 0) goto B18;
        ScreenLayerHomeMemberIllustSettingModel.FindSlotIndexByCard(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B7;
        if (x22 == 0) goto B18;
        ScreenLayerHomeMemberIllustSettingModel.ClearSlot(/* … */);
        if (x1 == 0) goto B18;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.UpdateAllViews);

    B7:
        if (x22 == 0) goto B18;
        if ((w23 & (1UL << 31)) != 0) goto B12;

    B9:
        ScreenLayerHomeMemberIllustSettingModel.SetCard(/* … */);
        if (x8 == 0) goto B18;
        HomeMemberIllustConstants.RemoveNewMemorialIllust(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.UpdateAllViews);

    B12:
        if (x8 == 0) goto B19;

    B14:
        // cmp x23, x9
        if (ArmCondition.GE) goto B19;
        if (x0 == 0) goto B20;
        _ = SlotEditData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 != 0) goto B14;

    B18:
        UnresolvedCall();

    B19:
        return;

    B20:
        if (x22 != 0) goto B9;
        goto B18;
    }

    private void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B8;

    B3:
        ScreenManager.DisableTapScreen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x20 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    private void OnClickHomeMemberDisplayToggle(bool isOn)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.UpdateAllViews);

    B3:
        UnresolvedCall();
    }

    private void OnClickReorderToggle(bool isOn)
    {
        if (x8 == 0) goto B3;
        ScreenLayerHomeMemberIllustSettingPresenter.SetHeaderBackEnabled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.UpdateAllViews);

    B3:
        UnresolvedCall();
    }

    private void OnClickReset()
    {
        // Generated implementations: 1, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommon2ButtonDialog);
    }

    private void OnClickSlot(int slotIndex)
    {
        if (x1 == 0) goto B17;
        // cmp w8, w20
        if (ArmCondition.NE) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B17;
        // cmp w9, w20
        if (ArmCondition.LS) goto B18;
        if (x0 == 0) goto B17;
        _ = SlotEditData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x1 == 0) goto B17;
        ScreenLayerHomeMemberIllustSettingModel.ClearSlot(/* … */);

    B9:
        if (x1 != 0) goto B14;
        goto B17;

    B11:
        if ((w8 & (1UL << 31)) != 0) goto B16;
        if (w9 == 0) goto B16;
        ScreenLayerHomeMemberIllustSettingModel.SwapSlots(/* … */);
        if (x1 == 0) goto B17;

    B14:
        if (x0 == 0) goto B17;

    B15:
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.UpdateAllViews);

    B16:
        if (x0 != 0) goto B15;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void OnFilterOK(CardListFilterSortSettingData settingData)
    {
        ScreenLayerHomeMemberIllustSettingPresenter.SaveSortFilterSetting(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B4;
        if (x19 == 0) goto B5;
        CardList.UpdateDialogSetting(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private UniTaskVoid ResetAndSaveAsync()
    {
        // Async MoveNext: 1404 bytes, 92 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.ScreenLayerHomeMemberIllustSettingModel.CommitSnapshot x1
        // Async call: Sekai.ScreenLayerHomeMemberIllustSettingModel.ToSlotRequests x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.Service.HomeCardSettingService..ctor x1
        // Async call: Sekai.Service.HomeCardSettingService.Execute x1
        // Generated implementations: 2, 1416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public UniTask ReturnToHomeWhenIdleAsync()
    {
        // Async MoveNext: 1976 bytes, 123 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenLayerHomeMemberIllustSettingPresenter.DisposePreloadedHomeResources x2
        // Async call: Sekai.ScreenManager.ChangeUIScreen x1
        // Async call: Sekai.ScreenManager.ClearScreenStack x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 2120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SaveAndBack(Func<UniTask> onSuccess, Action onFailed)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x22 == 0) goto B8;

    B3:
        ScreenManager.DisableTapScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x22 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    private UniTaskVoid SaveAndBackAsync(Func<UniTask> onSuccess, Action onFailed)
    {
        // Async MoveNext: 3860 bytes, 252 blocks, 115 conditional branches.
        // Async call: CP.LogUtility.LogException x2
        // Async call: Sekai.ScreenLayerHome.PreloadMemberIllustEnterResourcesAsync x1
        // Async call: Sekai.ScreenLayerHomeMemberIllustSettingModel.CommitSnapshot x1
        // Async call: Sekai.ScreenLayerHomeMemberIllustSettingModel.ToSlotRequests x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.Service.HomeCardSettingService..ctor x1
        // Async call: Sekai.Service.HomeCardSettingService.Execute x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 3872 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void SaveSortFilterSetting(CardListFilterSortSettingData settingData)
    {
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private static void SetHeaderBackEnabled(bool isEnabled)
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
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.set_EnableBackUIScreen);

    B12:
        UnresolvedCall();
    }

    public void SetupModel(ScreenLayerHomeMemberIllustSettingView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingModel.Setup);

    B5:
        UnresolvedCall();
    }

    public void SetupView(bool restoresScrollPosition)
    {
        // Generated implementations: 3, 140 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<HomeMemberIllustSortFilterConfig>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        if (x24 == 0) goto B7;

    B4:
        if (x8 != 0) goto B10;
        goto B13;

    B6:
        UnresolvedCall();
        if (x24 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B13;
        ScreenLayerHomeMemberIllustSettingView.Setup(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingView.UpdateAllViews);

    B13:
        UnresolvedCall();
    }

}
