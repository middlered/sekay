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
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B76:
        if (x9 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (x20 == 0) goto B59;
        _ = StoryFavorite.StoryFavoriteSelectListView.ViewData.IsEmpty;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        _ = StoryFavorite.StoryFavoriteSelectListView.ViewData.IsEmpty;
        if (x19 != 0) goto B83;
        goto B59;

    B7:
        if (x19 == 0) goto B59;
        _ = StoryFavorite.StoryFavoriteSelectListView.ViewData.IsEmpty;
        if (w0 == 0) goto B84;
        _ = StoryFavorite.StoryFavoriteSelectListView.ViewData.IsEmpty;

    B83:
        _ = StoryFavorite.StoryFavoriteSelectListView.ViewData.IsEmpty;
        return Result();

    B84:
        // cmp w8, #1
        if (ArmCondition.NE) goto B88;
        // cmp w8, #1
        if (ArmCondition.NE) goto B88;
        if (x8 == 0) goto B17;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B17:
        if (x8 == 0) goto B86;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();
        goto B71;

    B88:
        if (x8 == 0) goto B90;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B90:
        if (x8 == 0) goto B92;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B92:
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B93;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B93;

    B28:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        goto B98;

    B94:

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        goto B72;

    B96:

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:

    B98:
        UnresolvedCall();
        // cmp w20, w19
        // ccmp w21, w8, #0, eq
        return Result();

    B59:
        UnresolvedCall();
    }

    private void CreateEventStoryListData()
    {
        // Generated implementations: 4, 772 bytes total.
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
        // Generated implementations: 2, 584 bytes total.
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
        // Generated implementations: 10, 2432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B216;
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
        UnresolvedCall();

    B216:
        UnresolvedCall();
        CallConstructor<StoryFavorite.ScreenLayerAddStoryFavorite.<>c__DisplayClass30_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B112;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B112;
        if (x8 == 0) goto B160;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B70:
        if (w8 == 0) goto B7;

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;

    B109:
        UnresolvedCall();

    B73:
        if (w8 != 0) goto B172;
        UnresolvedCall();

    B172:
        CP.LogUtility.LogError(/* … */);
        goto B119;

    B112:
        if (x0 == 0) goto B79;
        _ = UI.UIPartsTabGroup.CurrentCell;
        if (x21 == 0) goto B79;
        if (x0 == 0) goto B118;
        // cmp w11, w9
        if (ArmCondition.HS) goto B121;
        // cmp w11, w9
        if (ArmCondition.LO) goto B122;

    B117:
        // cmp x9, x8
        UnresolvedCall();
        if (w8 != 0) goto B13;
        goto B17;

    B118:
        UnresolvedCall();
        if (w8 == 0) goto B17;

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B123;

    B119:
        if (x8 == 0) goto B79;
        // cmp w8, #0
        TailCall(Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.<GetFilteredEvents>g__InternalSort|30_1);

    B121:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B117;

    B122:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B119;

    B123:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B79;
        _ = UIPartsUnitSelectorCell.UnitType;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B129;
        UnresolvedCall();
        CallConstructor<StoryFavorite.ScreenLayerAddStoryFavorite.<>c__DisplayClass30_1>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        _ = UIPartsUnitSelectorCell.UnitType;
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B79;
        MasterDataManager.GetMasterUnitStoryIdsByUnit(/* … */);
        if (x23 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B129:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        _ = UIPartsUnitSelectorCell.UnitType;
        if (x24 == 0) goto B79;
        MasterDataManager.GetMasterEventStoryIdsByUnit(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B174;
        if (x20 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B67;

    B174:
        if (x23 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B185;

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B186;
        if ((w9 & (1UL << 0)) != 0) goto B148;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B34;

    B148:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B54:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B77;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        UnresolvedCall();
        goto B49;

    B178:
        if ((w9 & (1UL << 0)) != 0) goto B181;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B182;
        goto B183;

    B181:
        if ((w9 & (1UL << 0)) != 0) goto B183;

    B182:
        UnresolvedCall();

    B183:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B77;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B80;

    B185:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B178;

    B186:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B187:
        if (x21 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B205;

    B189:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B194;
        goto B195;

    B193:
        if ((w9 & (1UL << 0)) != 0) goto B195;

    B194:
        UnresolvedCall();

    B195:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B78;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B189;
        UnresolvedCall();
        goto B189;

    B198:
        if ((w9 & (1UL << 0)) != 0) goto B201;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B202;
        goto B203;

    B201:
        if ((w9 & (1UL << 0)) != 0) goto B203;

    B202:
        UnresolvedCall();

    B203:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B78;
        StoryFavorite.StoryFavoriteSelectListView.ViewData.IsAppearCharacters(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B81;

    B205:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B198;

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B67:
        if (x8 == 0) goto B79;
        // cmp w8, #0
        StoryFavorite.ScreenLayerAddStoryFavorite.<GetFilteredEvents>g__InternalSort|30_1(/* … */);
        return Result();

    B160:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B109;
        goto B73;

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
        goto B209;
        goto B213;
        goto B209;
        goto B209;
        goto B213;
        goto B213;
        goto B209;
        goto B213;
        goto B209;
        goto B213;
        goto B209;
        goto B213;
        goto B209;
        goto B213;
        goto B209;
        goto B213;

    B209:
        // cmp w1, #1
        if (ArmCondition.NE) goto B212;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B67;
        UnresolvedCall();

    B212:
        UnresolvedCall();
        goto B106;

    B213:
        // cmp w1, #1
        if (ArmCondition.NE) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B187;
        UnresolvedCall();

    B166:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasComment(string storyType, int storyId)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<StoryFavorite.ScreenLayerAddStoryFavorite.<>c__DisplayClass39_0>(/* … */);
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
        // Async MoveNext: 1596 bytes, 82 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.IsAppliedFilter x1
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
        // Generated implementations: 4, 1668 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsAppliedFilter()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
    {
        // Async MoveNext: 1008 bytes, 64 blocks, 26 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StoryFavorite.ScreenLayerAddStoryFavorite.InitData x1
        // Generated implementations: 2, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (x0 == 0) goto B7;
        StoryFavorite.StoryFavoriteListCell.HideOptions(/* … */);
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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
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
        // Async MoveNext: 1868 bytes, 120 blocks, 49 conditional branches.
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Enum.ToString x1
        // Generated implementations: 2, 1880 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickSetCommentButton()
    {
        // Generated implementations: 3, 644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<StoryFavorite.ScreenLayerAddStoryFavorite.<>c__DisplayClass45_0>(/* … */);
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
        if (x0 == 0) goto B11;

    B7:
        StoryFavoriteCommentSettingDialog.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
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
        if (x0 == 0) goto B13;
        _ = StoryFavorite.StoryFavoriteSelectListView.ViewData.IsEmpty;
        StoryFavorite.StoryFavoriteListCell.SetActiveEmptyText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        StoryFavorite.StoryFavoriteListCell.SetOnClickAction(/* … */);
        return;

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
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        UnresolvedCall();
        CallConstructor<StoryFavorite.ScreenLayerAddStoryFavorite.<>c__DisplayClass49_0>(/* … */);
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
        goto B17;

    B13:
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B17:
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
        if (ArmCondition.LT) goto B28;
        System.Array.Clear(/* … */);
        goto B28;

    B6:

    B28:
        UnresolvedCall();
        CallConstructor<StoryFavorite.StoryFavoriteSelectListView.ViewData>(/* … */);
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
        // Async MoveNext: 1820 bytes, 101 blocks, 35 conditional branches.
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
        // Generated implementations: 4, 2376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if (x0 == 0) goto B7;
        _ = StoryFavorite.StoryFavoriteSelectListView.ViewData.IsEmpty;
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void WaitResetVerticalNormalizedPositionAsync(StoryFavoriteCommentSettingDialog dialog)
    {
        // Async MoveNext: 948 bytes, 57 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.StoryFavoriteCommentSettingDialog.ResetVerticalNormalizedPosition x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate x1
        // Generated implementations: 2, 960 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
