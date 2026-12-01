// Sekai.MusicMyListSelectLayer
namespace Sekai;

class MusicMyListSelectLayer
{
    public MusicMyListSelectLayer()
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

    private void Awake()
    {
        TailCall(Sekai.MusicMyListSelectLayer.SetupComponent);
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsTabListUnitLogoCell.LogoViewData>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        BaseMusicSelectLayer.Initialize(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBackground.ChangeDifficulty);

    B2:
        UnresolvedCall();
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

    public bool IsEdited()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void OnCallBackRegisterMyList(APICore<PutUserMusicMyListRequest, PutUserMusicMyListResponse> apiCore)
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
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnChangeSelectCell(MusicItemData itemData)
    {
        if (x0 == 0) goto B4;
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailCall(Sekai.MyListLastSelectConfig.Save);

    B4:
        UnresolvedCall();
    }

    private void OnClickButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicMyListSelectLayer.IsEdited(/* … */);
        UnresolvedCall();
        TailCall(Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);
    }

    private void OnClickCheckBox()
    {
        return;
    }

    private void OnClickDifficultyButton(MusicDifficulty difficulty)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x0 == 0) goto B6;
        ScreenLayerMusicSelectBackground.ChangeDifficulty(/* … */);
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        TailCall(Sekai.MyListLastSelectConfig.Save);

    B6:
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
        return;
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
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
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
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B18:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.MusicSelectSortDialog.Setup);

    B14:
        UnresolvedCall();
    }

    private void OnFilterCancel()
    {
        TailCall(Unresolved);
    }

    private void OnFilterOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B52;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B6:
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x0 == 0) goto B34;
        MusicSelectSortFilterConfigBase.SetFilterType(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;
        goto B52;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B45:
        if (w9 == 0) goto B51;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B47:
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B34;
        MusicSelectSortFilterConfigBase.IsFiltered(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B47;

    B52:
        return;

    B53:
        System.String.IsNullOrEmpty(/* … */);

    B54:
        if (x0 == 0) goto B34;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B34;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B34:
        UnresolvedCall();
    }

    protected override void OnSelectCellTabList(UIPartsTabListCellBase.ViewData data)
    {
        TailCall(Sekai.BaseMusicSelectLayer.OnSelectCellTabList);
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
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B17;
        MusicSelectSortFilterConfigBase.SetSortType(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B17;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();
    }

    private void OnToggleChanged(bool isPreview)
    {
        return;
    }

    public void Save(APICore<A, B>.OnAPIEventHandler callback)
    {
        return;
    }

    private void SaveSortFilterConfig()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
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

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        MusicMyListSelectLayer.InitializeFilterConfig(/* … */);
        MusicMyListSelectLayer.SetupComponent(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        MyListDifficultyButton.AdjustDifficultyButtonPosition(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Unresolved);

    B14:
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

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    private void UpdateMyListMusicNum()
    {
        return;
    }

    private void UpdateViewLinkOriginButton()
    {
        return;
    }

    private MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    private CategoryTabType get_EditMyListCategoryType()
    {
        return Result();
    }

    private int get_SelectedMyListNum()
    {
        return Result();
    }

    private void set_Difficulty(MusicDifficulty value)
    {
        return;
    }

    private void set_EditMyListCategoryType(CategoryTabType value)
    {
        return;
    }

    private void set_SelectedMyListNum(int value)
    {
        return;
    }

}
