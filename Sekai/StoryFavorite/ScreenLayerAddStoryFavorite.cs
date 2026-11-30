// Sekai.StoryFavorite.ScreenLayerAddStoryFavorite
namespace Sekai.StoryFavorite;

class ScreenLayerAddStoryFavorite
{
    public ScreenLayerAddStoryFavorite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private bool CheckSetButtonActive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B59;
        if (x9 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (x10 != 0) goto B7;
        if (x9 == 0) goto B34;

    B7:
        if (x19 == 0) goto B59;
        if (x9 != 0) goto B10;
        if (x11 == 0) goto B37;

    B10:
        if (w11 == 0) goto B15;
        if (w11 == 0) goto B15;
        if (x10 == 0) goto B39;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x9 == 0) goto B40;

    B14:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B41;

    B15:
        if (x8 == 0) goto B17;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B17:
        if (x8 == 0) goto B19;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        // cmp w22, #0
        goto B56;

    B34:
        if (x19 == 0) goto B59;
        if (x8 == 0) goto B58;
        return Result();

    B37:
        if (x10 == 0) goto B57;
        goto B58;

    B39:
        if (x9 != 0) goto B14;

    B40:

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        // cmp w22, #0

    B56:
        UnresolvedCall();
        // cmp w8, #0
        // cmp w20, w19
        return Result();

    B57:
        // cmp x8, #0

    B58:
        // cmp x8, #0
        return Result();

    B59:
        UnresolvedCall();
    }

    private void CreateEventStoryListData()
    {
        // Generated implementations: 4, 792 bytes total.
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
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetFinishedMasterEvents(/* … */);
        if (w8 == 0) goto B11;
        if (x22 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x22 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B23;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B23:
        UnresolvedCall();
    }

    private void CreateStoryListData(bool needResetPos = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        StoryFavorite.ScreenLayerAddStoryFavorite.CreateEventStoryListData(/* … */);
        StoryFavorite.ScreenLayerAddStoryFavorite.CreateUnitStoryListData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w20 == 0) goto B6;
        if (x0 == 0) goto B7;
        UI.ListView.SetContentFirstIndex(/* … */);

    B6:
        TailCall(Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.SetFilteredStoryItemList);

    B7:
        UnresolvedCall();
    }

    private void CreateUnitStoryListData()
    {
        // Generated implementations: 2, 604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterUnitStoryEpisodeGroupAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B10:
        UnresolvedCall();
    }

    private StoryFavoriteSelectListView.ViewData[] GetFilteredEvents()
    {
        // Generated implementations: 9, 2036 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B9:
        if (x0 == 0) goto B79;
        _ = UI.UIPartsTabGroup.CurrentCell;
        if (x0 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.HS) goto B16;

    B12:
        if (w8 == 0) goto B17;

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if (x8 != 0) goto B76;
        goto B79;

    B16:
        // cmp x9, x8
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B79;
        _ = UIPartsUnitSelectorCell.UnitType;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B79;
        MasterDataManager.GetMasterUnitStoryIdsByUnit(/* … */);
        if (x21 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UIPartsUnitSelectorCell.UnitType;
        if (x24 == 0) goto B79;
        MasterDataManager.GetMasterEventStoryIdsByUnit(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;
        if (x20 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B67;

    B25:
        if (x23 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B44;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B77;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        UnresolvedCall();
        goto B28;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B77;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B80;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B37;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        if (x21 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B65;

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B78;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        UnresolvedCall();
        goto B49;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B78;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B81;

    B65:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B58;

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B67:
        if (x8 == 0) goto B79;
        // cmp w8, #0
        StoryFavorite.ScreenLayerAddStoryFavorite.<GetFilteredEvents>g__InternalSort|30_2(/* … */);
        return Result();

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B70:
        if (w8 == 0) goto B7;

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B79;

    B76:
        // cmp w8, #0
        TailCall(Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.<GetFilteredEvents>g__InternalSort|30_2);

    B77:
        UnresolvedCall();
        goto B82;

    B78:
        UnresolvedCall();
        goto B82;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:
        goto B98;
        goto B102;
        goto B98;
        goto B98;
        goto B102;
        goto B102;
        goto B98;
        goto B102;
        goto B98;
        goto B102;
        goto B98;
        goto B102;
        goto B98;
        goto B102;
        goto B98;
        goto B102;

    B98:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B67;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        goto B106;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B46;
        UnresolvedCall();

    B105:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasComment(string storyType, int storyId)
    {
        // Generated implementations: 2, 108 bytes total.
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
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private UniTask InitData()
    {
        // Async MoveNext: 1600 bytes, 84 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.SetupFilterSettings x1
        // Async call: Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.UpdateButtons x1
        // Async call: Sekai.StoryFavorite.StoryFavoriteListCell.Setup x2
        // Async call: Sekai.StoryFavorite.StoryFavoriteService.GetMyStoryFavoriteCommentsAsync x1
        // Async call: Sekai.UI.UIPartsTabGroup.Setup x1
        // Async call: Sekai.UIPartsFilterButton.Setup x1
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.GameObject.SetActive x4
        // Generated implementations: 4, 1672 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsAppliedFilter()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
    {
        // Async MoveNext: 1180 bytes, 69 blocks, 30 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickCell(StoryFavoriteListCell cell)
    {
        if (x0 == 0) goto B7;
        StoryFavorite.StoryFavoriteSelectListView.OnSelectItem(/* … */);
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        StoryFavorite.StoryFavoriteListCell.Setup(/* … */);
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.UpdateButtons);

    B7:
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        System.Array.Copy(/* … */);
        if (x0 == 0) goto B10;
        CharacterFilterDialog.Setup(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.CharacterFilterDialog.HideUnit);

    B10:
        UnresolvedCall();
    }

    private void OnClickFilterDialogOk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.NE) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B8:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        // cmp x22, x8
        if (ArmCondition.LT) goto B8;

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B15;
        goto B20;

    B12:
        UnresolvedCall();
        if (x8 != 0) goto B15;
        goto B20;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B15:
        if (x0 == 0) goto B20;
        // cmp w8, #0
        UIPartsFilterButton.set_Filter(/* … */);
        if (w22 == 0) goto B19;
        StoryFavorite.ScreenLayerAddStoryFavorite.SetFilteredStoryItemList(/* … */);
        if (x0 == 0) goto B20;
        UI.ListView.SetContentFirstIndex(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void OnClickSetButton()
    {
        // Async MoveNext: 1936 bytes, 124 blocks, 53 conditional branches.
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Enum.ToString x1
        // Generated implementations: 2, 1948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickSetCommentButton()
    {
        // Generated implementations: 3, 648 bytes total.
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        StoryFavoriteCommentSettingDialog.Create(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<StoryFavoriteCommentSettingDialog.ViewData>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x21 == 0) goto B10;
        UnresolvedCall();
        // cmp w8, #0
        if (x0 == 0) goto B11;

    B7:
        StoryFavoriteCommentSettingDialog.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x21 == 0) goto B13;
        CallIndirect(x9);
        if (x19 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        StoryFavorite.StoryFavoriteListCell.Setup(/* … */);
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B12;
        if (x0 == 0) goto B13;

    B11:
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        StoryFavorite.StoryFavoriteListCell.SetOnClickAction(/* … */);
        return;

    B12:
        // cmp x8, #0
        if (x0 != 0) goto B11;

    B13:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayer.OnInitComponent(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.ShowBackground(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.CreateStoryListData);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayer.OnInitComponent(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnSelectTab()
    {
        StoryFavorite.ScreenLayerAddStoryFavorite.SetFilteredStoryItemList(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B2:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void RegisterCommentCache(UserStoryComment addComment)
    {
        // Generated implementations: 2, 192 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x24 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B13;
        if (w1 != 0) goto B13;
        if (x20 == 0) goto B16;
        UnresolvedCall();
        goto B15;

    B13:
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
    }

    private void SetFilteredStoryItemList()
    {
        // Generated implementations: 1, 140 bytes total.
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
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        StoryFavorite.ScreenLayerAddStoryFavorite.GetFilteredEvents(/* … */);
        if (x20 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B27;
        UI.ListView.Clear(/* … */);
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B12:
        if (x20 != 0) goto B18;
        goto B27;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B27;

    B18:
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:
        UnresolvedCall();
    }

    private void SetStoryFavoriteComment(StoryFavoriteCommentSettingDialog dialog)
    {
        // Async MoveNext: 1848 bytes, 104 blocks, 38 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: Sekai.NGWordChecker.CheckNGWords x1
        // Async call: Sekai.NGWordChecker.ShowNGWordSubWindow x1
        // Async call: Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.CreateStoryListData x1
        // Async call: Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.RegisterCommentCache x1
        // Async call: Sekai.StoryFavoriteCommentSettingDialog.GetCommentData x1
        // Async call: System.Action..ctor x1
        // Async call: System.Enum.ToString x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x2
        // Async call: System.Object..ctor x2
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 4, 2416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void SetupFilterSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B9;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B9:
        if (x0 == 0) goto B15;
        // cmp w8, #0
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B15:
        UnresolvedCall();
    }

    private void UpdateButtons()
    {
        StoryFavorite.ScreenLayerAddStoryFavorite.CheckSetButtonActive(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B6;
        if (x0 == 0) goto B7;

    B5:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        // cmp x8, #0
        if (x0 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

    private void WaitResetVerticalNormalizedPositionAsync(StoryFavoriteCommentSettingDialog dialog)
    {
        // Async MoveNext: 992 bytes, 60 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.StoryFavoriteCommentSettingDialog.ResetVerticalNormalizedPosition x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate x1
        // Generated implementations: 2, 1004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
