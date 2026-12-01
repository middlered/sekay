// Sekai.ScreenLayerStampSetting
namespace Sekai;

class ScreenLayerStampSetting
{
    public ScreenLayerStampSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<StampListDataService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UserStampFavoriteRequest CreateRequest()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserStampFavoriteTabs>(/* … */);
        if (x19 == 0) goto B78;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B8:
        if (w8 == 0) goto B79;
        UnresolvedCall();
        if (w8 == 0) goto B79;
        if (x21 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B79;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = UI.CustomTextMesh.Text;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserStampFavoriteTabs>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        if (x21 == 0) goto B78;
        if (x8 == 0) goto B78;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B79;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = UI.CustomTextMesh.Text;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserStampFavoriteTabs>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B26:
        // cmp w8, #3
        if (ArmCondition.LO) goto B79;
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.LO) goto B79;
        if (x21 == 0) goto B78;
        if (x8 == 0) goto B78;
        // cmp w9, #3
        if (ArmCondition.LO) goto B79;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        _ = UI.CustomTextMesh.Text;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B83:
        UnresolvedCall();
        CallConstructor<UserStampFavorite>(/* … */);
        if (x23 == 0) goto B84;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B84:
        // cmp x19, x8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        // cmp x19, x8
        if (ArmCondition.HS) goto B79;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B78;
        // cmp x19, x8
        if (ArmCondition.HS) goto B79;
        if (x8 == 0) goto B78;
        if (ArmCondition.LO) goto B83;

    B89:
        UnresolvedCall();
        CallConstructor<UserStampFavorite>(/* … */);
        if (x23 == 0) goto B90;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B90:
        // cmp x25, x8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.HS) goto B79;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B78;
        // cmp x25, x8
        if (ArmCondition.HS) goto B79;
        if (x8 == 0) goto B78;
        // cmp x25, #0x28
        if (ArmCondition.NE) goto B89;

    B96:
        UnresolvedCall();
        CallConstructor<UserStampFavorite>(/* … */);
        if (x23 == 0) goto B97;
        UnresolvedCall();
        if (x0 == 0) goto B80;

    B97:
        // cmp x25, x8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.HS) goto B79;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B78;
        // cmp x25, x8
        if (ArmCondition.HS) goto B79;
        if (x8 == 0) goto B78;
        // cmp x25, #0x3c
        if (ArmCondition.NE) goto B96;
        if (w8 == 0) goto B70;
        if (x20 != 0) goto B74;
        goto B71;

    B70:
        UnresolvedCall();
        if (x20 != 0) goto B74;

    B71:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B74:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<UserStampFavoriteRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<UserStampFavoriteResource>(/* … */);
        if (x21 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B78;
        UnresolvedCall();
        return Result();

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();

    B81:
        UnresolvedCall();
        CallConstructor<UserStampFavorite>(/* … */);
        UnresolvedCall();
    }

    private void DestroyAll()
    {
        // Generated implementations: 2, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B30;

    B5:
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
        if (x20 == 0) goto B30;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B12:
        if (x20 != 0) goto B18;
        goto B30;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B30;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B23;
        System.Array.Clear(/* … */);
        goto B23;

    B22:

    B23:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();
        if (w0 == 0) goto B28;
        // cmp w2, #1
        if (ArmCondition.LT) goto B29;
        TailCall(System.Array.Clear);

    B28:

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void InstantiateFavoriteStampCells()
    {
        // Generated implementations: 1, 8 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B3:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Object.set_name(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        // cmp w8, #0x14
        if (ArmCondition.LT) goto B3;
        return;

    B7:
        UnresolvedCall();
    }

    private bool IsContainsFavoriteStamp(int currentTabIndex, int stampId)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenLayerStampSetting.<>c__DisplayClass66_0>(/* … */);
        if (x22 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void LoadStampViewSetting()
    {
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.CharacterFilterDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickItem(StampSettingCell.ViewData data)
    {
        // Generated implementations: 3, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<ScreenLayerStampSetting.<>c__DisplayClass52_0>(/* … */);
        if (x21 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        ScreenLayerStampSetting.IsContainsFavoriteStamp(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B10;
        if (x23 != 0) goto B14;
        goto B11;

    B8:
        if (x8 == 0) goto B31;
        ScreenLayerStampSetting.UpdateFavoriteStamp(/* … */);
        goto B30;

    B10:
        UnresolvedCall();
        if (x23 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x22 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x22 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        ScreenLayerStampSetting.UpdateFavoriteStamp(/* … */);
        // cmp w20, w8
        if (ArmCondition.EQ) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        FavoriteStampCell.RemoveStamp(/* … */);

    B30:
        ScreenLayerStampSetting.UpdateMarks(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetOtherChecked(/* … */);
        ScreenLayerStampSetting.OnTabSelectIndexChanged(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B11;
        // cmp w8, #0
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B14:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w10, w9
        if (ArmCondition.LO) goto B10;
        // cmp x8, x1
        if (ArmCondition.NE) goto B10;

    B5:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B9;
        StampSettingCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        StampSettingCell.UpdateCell(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OnEndEditErrorDialogOnClickOKNameEdit()
    {
        TailCall(Sekai.ScreenLayerStampSetting.UpdateNameEditInputFieldText);
    }

    private void OnEndEditSuccessNameEdit(string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.NGWordChecker.ShowNGWordSubWindow);

    B4:
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        if (x0 == 0) goto B8;
        UI.UIPartsSelectorCellBase<object>.SetText(/* … */);
        TailCall(Sekai.ScreenLayerStampSetting.UpdateNameEditInputFieldText);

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
        return;
    }

    protected override void OnExited()
    {
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        if (x0 == 0) goto B3;
        StampLocalSetting.Set(/* … */);
        StampViewLocalSetting.SaveToStorage(/* … */);
        TailCall(Sekai.ScreenLayerStampSetting.DestroyAll);

    B3:
        UnresolvedCall();
    }

    private void OnFinishStampAPI(APICore<UserStampFavoriteRequest, SuiteUserCommonResponse> core)
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        ScreenLayerStampSetting.Setup(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.ShowBackground);

    B9:
        UnresolvedCall();
        ScreenLayerStampSetting.Setup(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.StampSettingCell.Initialize);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnTabFavoriteSelectIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        goto B3;

    B22:
        if (x0 == 0) goto B20;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        FavoriteStampCell.Clear(/* … */);
        // cmp w20, #0x14
        if (ArmCondition.EQ) goto B19;

    B3:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B22;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, #0
        if (ArmCondition.LE) goto B25;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        FavoriteStampCell.Setup(/* … */);
        // cmp w20, #0x14
        if (ArmCondition.NE) goto B3;
        goto B19;

    B25:
        if (x0 != 0) goto B23;

    B20:
        UnresolvedCall();

    B19:
        ScreenLayerStampSetting.UpdateMarks(/* … */);
        ScreenLayerStampSetting.UpdateNameEditInputFieldText(/* … */);
        return;
    }

    private void OnTabSelectIndexChanged(int index)
    {
        ScreenLayerStampSetting.UpdateViewStamp(/* … */);
        ScreenLayerStampSetting.UpdateEmptyText(/* … */);
        ScreenLayerStampSetting.SortAllStamps(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        UI.ListView.SetContentPosition(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayerStampSetting.UpdateData);
    }

    private void RemoveSelectedMark()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        FavoriteStampCell.RemoveSelectMark(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Setup()
    {
        // Generated implementations: 1, 108 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UserDataManager.GetStamps(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        ScreenLayerStampSetting.InstantiateFavoriteStampCells(/* … */);
        ScreenLayerStampSetting.SetupCurrentFavoriteList(/* … */);
        ScreenLayerStampSetting.SetupNextFocus(/* … */);
        ScreenLayerStampSetting.SetupAllStamps(/* … */);
        if (x9 == 0) goto B20;
        // cmp w9, #0x1a
        if (ArmCondition.NE) goto B15;
        // cmp w9, #0
        goto B16;

    B15:

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        StampSettingSortDropdown.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UIPartsSortOrder.Setup(/* … */);
        ScreenLayerStampSetting.SetupTabGroup(/* … */);
        TailCall(Sekai.ScreenLayerStampSetting.SetupCallback);

    B20:
        UnresolvedCall();
    }

    private void SetupAllStamps()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerStampSetting.OnTabSelectIndexChanged);

    B5:
        UnresolvedCall();
    }

    private void SetupCallback()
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
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void SetupCurrentFavoriteList()
    {
        // Generated implementations: 1, 76 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UserDataManager.GetFavoriteStamps(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerStampSetting.<>c__DisplayClass47_0>(/* … */);
        if (x22 == 0) goto B12;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerStampSetting.<>c__DisplayClass47_1>(/* … */);
        if (x23 == 0) goto B12;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        ScreenLayerStampSetting.SetupFavoriteStampCell(/* … */);
        // cmp w8, #0x14
        if (ArmCondition.LT) goto B8;
        // cmp w28, #3
        if (ArmCondition.LT) goto B5;
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupFavoriteStampCell(int tabIndex, int cellIndex, UserStampFavorite stamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B5;
        if (x0 != 0) goto B6;
        goto B15;

    B5:
        if (x0 == 0) goto B15;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp w22, #1
        if (ArmCondition.LT) goto B14;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        FavoriteStampCell.Setup(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupNextFocus()
    {
        // Generated implementations: 3, 488 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B9;
        goto B6;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        FavoriteStampCell.OnClickCell(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    private void SetupTabGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        StampListDataService.SetupFavoriteStampTabsName(/* … */);
        ScreenLayerStampSetting.UpdateNameEditInputFieldText(/* … */);
        if (x0 == 0) goto B9;
        UI.UIPartsTabGroup.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void SortAllStamps(SortOrderBy currentOrderType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        StampListDataService.SortAllStamps(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B6:
        UnresolvedCall();
    }

    private void ToggleSortBy(StampUtility.StampSortMode sortKey)
    {
        TailCall(Sekai.ScreenLayerStampSetting.SortAllStamps);
    }

    private void UpdateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        ScreenLayerStampSetting.CreateRequest(/* … */);
        UnresolvedCall();
        CallConstructor<PatchUserStampFavoriteAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void UpdateEmptyText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    private void UpdateFavoriteStamp(int index, int stampId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        FavoriteStampCell.Setup(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateMarks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B16;
        ScreenLayerStampSetting.IsContainsFavoriteStamp(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateNameEditInputFieldText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UI.CustomTextMesh.Text;
        if (x19 == 0) goto B8;
        TailCall(TMPro.TMP_InputField.set_text);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void UpdateViewStamp()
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B52;
        StampListDataService.CollectUserCharacterStamps(/* … */);
        goto B9;

    B6:
        if (x0 == 0) goto B52;
        StampListDataService.CollectUserTextStamps(/* … */);
        goto B9;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B52;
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

    B17:
        if (x21 == 0) goto B46;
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
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x21 == 0) goto B48;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<StampSettingCell.ViewData>(/* … */);
        if (x22 == 0) goto B49;
        if (x21 == 0) goto B47;
        ScreenLayerStampSetting.IsContainsFavoriteStamp(/* … */);
        if (x0 == 0) goto B50;
        UnresolvedCall();
        goto B17;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B53;
        return;

    B46:
        UnresolvedCall();
        goto B51;

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<int> get__currentTabFavoriteStampIdList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool get__isFiltering()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
