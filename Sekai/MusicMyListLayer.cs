// Sekai.MusicMyListLayer
namespace Sekai;

class MusicMyListLayer
{
    public MusicMyListLayer()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private void ClearMyList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.UserMusicMyListService.PatchMusicMyList);
    }

    protected override void CreateTabDataList()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        goto B6;

    B4:

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w25, w8
        if (ArmCondition.GE) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicUtility.MyListIndexToCategoryType(/* … */);
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B4;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        return;
    }

    private void InitializeFilterConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<MyListSelectSortFilterConfig>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B42;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;
        goto B42;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B37:
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicSelectSortFilterConfigBase.IsFiltered(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B40:
        System.String.IsNullOrEmpty(/* … */);

    B41:
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B42:
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B27;
        CallIndirect(x9);
        if (x8 == 0) goto B27;
        return;

    B27:
        UnresolvedCall();
    }

    protected override void InitializeLastSelectConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MyListLastSelectConfig>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    protected override void InitializeTab()
    {
        // Generated implementations: 5, 140 bytes total.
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

    B2:
        CallIndirect(x9);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        goto B14;

    B4:
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();

    B14:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UIPartsTabList.SetupMiddleAlign(/* … */);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x20 == 0) goto B32;
        _ = UnityEngine.RectOffset.top;
        UnityEngine.RectOffset.set_top(/* … */);
        if (x0 == 0) goto B32;
        UIPartsTabList.Initialize(/* … */);
        return;

    B24:
        if (w8 == 0) goto B27;
        if (x21 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x21 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B16;

    B32:
        UnresolvedCall();
    }

    private void OnCallBackInitializeMyList(APICore<PutUserMusicMyListRequest, PutUserMusicMyListResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnCallBackPatchMusicMyList(APICore<EmptyRequest, PatchUserMusicMyListResponse> apiCore)
    {
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B11;
        BaseMusicSelectContent.UpdateView(/* … */);
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        MyListDifficultyButton.InitializeDisplay(/* … */);
        MyListDifficultyButton.UpdateDisplayButton(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerMusicSelectBackground.ChangeDifficulty(/* … */);
        MusicMyListLayer.UpdateViewLinkOriginButton(/* … */);
        MusicMyListLayer.UpdateMyListMusicNum(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B24:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnCallBackPutMusicMyList(APICore<PutUserMusicMyListRequest, PutUserMusicMyListResponse> apiCore)
    {
        if (x1 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        UnityEngine.UI.InputField.set_text(/* … */);
        if (x8 == 0) goto B9;
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OnChangeSelectCell(MusicItemData itemData)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MyListDifficultyButton.UpdateDifficultyButton(/* … */);
        MusicMyListLayer.UpdateViewLinkOriginButton(/* … */);
        if (x0 == 0) goto B6;
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        TailCall(Sekai.MyListLastSelectConfig.Save);

    B6:
        UnresolvedCall();
    }

    private void OnClickButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B8;

    B2:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B3;

    B9:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UserMusicMyListService.PutMusicMyList(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickDifficultyButton(MusicDifficulty difficulty)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        MyListLastSelectConfig.Save(/* … */);
        if (x0 == 0) goto B9;
        BaseMusicSelectContent.UpdateView(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MyListDifficultyButton.UpdateDifficultyButton(/* … */);
        if (x0 == 0) goto B9;
        ScreenLayerMusicSelectBackground.ChangeDifficulty(/* … */);
        TailCall(Sekai.MusicMyListLayer.UpdateViewLinkOriginButton);

    B9:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.MusicSelectFilterDialog.Setup);

    B11:
        UnresolvedCall();
    }

    private void OnClickLinkOriginButton()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.MusicDialogUtility.ShowLinkOriginDialog);

    B3:
        UnresolvedCall();
    }

    private void OnClickResetButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B10;
        if (x20 == 0) goto B10;
        TailCall(Sekai.MyListResetDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void OnClickSortButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B17:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.MusicSelectSortDialog.Setup);

    B14:
        UnresolvedCall();
    }

    private void OnEndEditMyListNameAsync(string newName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B13;

    B3:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 != 0) goto B17;
        goto B24;

    B11:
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

    B12:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B3;

    B13:
        UnresolvedCall();
        CallConstructor<UserMusicMyList>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B4;

    B15:
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B19;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        if (x0 == 0) goto B24;

    B17:
        UnityEngine.UI.InputField.set_text(/* … */);

    B18:
        return;

    B19:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if (x21 == 0) goto B24;
        // cmp w8, #0xb
        if (ArmCondition.LT) goto B23;
        System.String.Substring(/* … */);

    B23:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UserMusicMyListService.PutMusicMyList(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void OnFilterCancel()
    {
        TailCall(Unresolved);
    }

    private void OnFilterOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        MusicSelectSortFilterConfigBase.SetFilterType(/* … */);
        UnresolvedCall();
        MusicMyListLayer.SaveSortFilterConfig(/* … */);
        if (w9 == 0) goto B38;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;
        goto B35;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B39:
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B35;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B30:
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        MusicSelectSortFilterConfigBase.IsFiltered(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B33:
        System.String.IsNullOrEmpty(/* … */);

    B34:
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B35:
        MusicMyListLayer.UpdateDifficultyView(/* … */);
        TailCall(Sekai.MusicMyListLayer.UpdateViewLinkOriginButton);

    B22:
        UnresolvedCall();
    }

    protected override void OnSelectCellTabList(UIPartsTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        BaseMusicSelectLayer.OnSelectCellTabList(/* … */);
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        // cmp w8, w10
        if (ArmCondition.HS) goto B18;
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.UI.InputField.set_text(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B11;
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B12;

    B9:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B13;
        goto B17;

    B11:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B9;

    B12:
        if (x0 == 0) goto B17;

    B13:
        UnityEngine.Behaviour.set_enabled(/* … */);
        MusicMyListLayer.UpdateDifficultyView(/* … */);
        MusicMyListLayer.UpdateViewLinkOriginButton(/* … */);
        if (x8 == 0) goto B17;
        MusicMyListLayer.UpdateMyListMusicNum(/* … */);
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        TailCall(Sekai.MyListLastSelectConfig.Save);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void OnSortCancel()
    {
        TailCall(Unresolved);
    }

    private void OnSortOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x0 == 0) goto B15;
        MusicSelectSortFilterConfigBase.SetSortType(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B15;
        CallIndirect(x9);
        UnresolvedCall();
        MusicMyListLayer.SaveSortFilterConfig(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void SaveSelectedConfig()
    {
        if (x0 == 0) goto B3;
        if (x9 == 0) goto B3;
        TailCall(Sekai.MyListLastSelectConfig.Save);

    B3:
        UnresolvedCall();
    }

    private void SaveSortFilterConfig()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x20 == 0) goto B10;
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void Setup()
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

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B31;
        _ = ApplicationLocalSettings.DefaultMusicType;
        MusicMyListLayer.InitializeFilterConfig(/* … */);
        MusicMyListLayer.SetupComponent(/* … */);
        if (x20 == 0) goto B31;
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x20 == 0) goto B31;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        MusicMyListLayer.UpdateMyListMusicNum(/* … */);
        if (x8 == 0) goto B31;
        // cmp w9, w10
        if (ArmCondition.HS) goto B32;
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.UI.InputField.set_text(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B21;
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B22;

    B19:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B23;
        goto B31;

    B21:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B19;

    B22:
        if (x0 == 0) goto B31;

    B23:
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        MyListDifficultyButton.AdjustDifficultyButtonPosition(/* … */);
        MusicMyListLayer.UpdateDifficultyView(/* … */);
        MusicMyListLayer.UpdateViewLinkOriginButton(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B41;
        return;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B31;
        TailCall(Sekai.OutGameController.PlayBgm);

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    private void SetupComponent()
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
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B29;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B29:
        UnresolvedCall();
    }

    private void UpdateDifficultyView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B9;

    B6:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 != 0) goto B10;
        goto B13;

    B9:
        if (x8 == 0) goto B13;

    B10:
        if (x0 == 0) goto B13;
        MyListDifficultyButton.UpdateDifficultyButton(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerMusicSelectBackground.ChangeDifficulty);

    B13:
        UnresolvedCall();
    }

    private void UpdateMyListMusicNum()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B9;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B9;

    B5:
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B3;

    B8:
        System.Int32.ToString(/* … */);
        if (x19 != 0) goto B5;

    B9:
        UnresolvedCall();
    }

    private void UpdateViewLinkOriginButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicOriginalByMusicId(/* … */);
        // cmp x0, #0
        if (x0 != 0) goto B10;
        goto B12;

    B9:
        if (x0 == 0) goto B12;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    private MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    private void set_Difficulty(MusicDifficulty value)
    {
        return;
    }

}
