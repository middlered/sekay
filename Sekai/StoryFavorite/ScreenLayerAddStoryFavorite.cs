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
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B99:
        if (x8 == 0) goto B59;
        if (x9 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (x10 != 0) goto B103;
        if (x9 == 0) goto B114;

    B103:
        if (x19 == 0) goto B59;
        if (x9 != 0) goto B106;
        if (x11 == 0) goto B117;

    B106:
        // cmp w11, #1
        if (ArmCondition.NE) goto B15;
        // cmp w11, #1
        if (ArmCondition.NE) goto B15;
        if (x10 == 0) goto B119;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x9 == 0) goto B120;

    B110:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B71;

    B111:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B15:
        if (x8 == 0) goto B17;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B17:
        if (x8 == 0) goto B112;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B112:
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
        goto B113;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B113;

    B28:
        UnresolvedCall();

    B113:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        goto B124;

    B114:
        if (x19 == 0) goto B59;
        if (x8 == 0) goto B126;
        return Result();

    B117:
        if (x10 == 0) goto B125;
        goto B126;

    B119:
        if (x9 != 0) goto B110;

    B120:
        if ((w9 & (1UL << 0)) == 0) goto B111;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B123;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B123;

    B50:
        UnresolvedCall();

    B123:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:

    B124:
        UnresolvedCall();
        // cmp w22, w19
        // ccmp w21, w8, #0, eq
        return Result();

    B125:
        // cmp x8, #0

    B126:
        // cmp x8, #0
        return Result();

    B59:
        UnresolvedCall();
    }

    private void CreateEventStoryListData()
    {
        // Generated implementations: 4, 788 bytes total.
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
        // Generated implementations: 10, 2432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B219;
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

    B219:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if (w8 != 0) goto B221;
        UnresolvedCall();

    B221:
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
        CallConstructor<System.Object>(/* … */);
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
        if (w0 == 0) goto B224;
        if (x20 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B67;

    B224:
        if (x23 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B226:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B242;
        if ((w9 & (1UL << 0)) != 0) goto B230;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B231;
        goto B232;

    B230:
        if ((w9 & (1UL << 0)) != 0) goto B232;

    B231:
        UnresolvedCall();

    B232:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B77;
        if ((w8 & (1UL << 0)) != 0) goto B235;
        UnresolvedCall();

    B235:
        StoryFavorite.StoryFavoriteSelectListView.ViewData.SetupCharaList(/* … */);
        if (x22 == 0) goto B255;
        // cmp w8, #1
        if (ArmCondition.LT) goto B240;

    B237:
        if (x0 == 0) goto B255;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B226;
        // cmp x27, x8
        if (ArmCondition.LT) goto B237;

    B240:
        if (x20 == 0) goto B80;
        UnresolvedCall();
        goto B226;

    B242:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B243:
        if (x0 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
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
        if (x22 == 0) goto B78;
        if ((w8 & (1UL << 0)) != 0) goto B247;
        UnresolvedCall();

    B247:
        StoryFavorite.StoryFavoriteSelectListView.ViewData.SetupCharaList(/* … */);
        if (x28 == 0) goto B256;
        // cmp w8, #1
        if (ArmCondition.LT) goto B252;

    B249:
        if (x0 == 0) goto B256;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        // cmp x27, x8
        if (ArmCondition.LT) goto B249;

    B252:
        if (x20 == 0) goto B81;
        UnresolvedCall();
        goto B49;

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

    B255:
        UnresolvedCall();
        goto B82;

    B256:
        UnresolvedCall();
        goto B82;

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
        goto B257;
        goto B257;
        goto B209;
        goto B209;
        goto B257;
        goto B209;
        goto B257;
        goto B209;
        goto B257;
        goto B209;
        goto B257;
        goto B209;
        goto B257;
        goto B209;

    B257:
        // cmp w1, #1
        if (ArmCondition.NE) goto B260;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B67;
        UnresolvedCall();

    B260:
        UnresolvedCall();
        goto B106;

    B209:
        // cmp w1, #1
        if (ArmCondition.NE) goto B211;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B243;
        UnresolvedCall();

    B211:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasComment(string storyType, int storyId)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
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
        // Async MoveNext: 1596 bytes, 84 blocks, 31 conditional branches.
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
        // Async MoveNext: 1120 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1132 bytes total.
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
        // Generated implementations: 3, 640 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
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
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B13;

    B19:
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        StoryFavorite.StoryFavoriteListCell.SetOnClickAction(/* … */);
        return;

    B20:
        // cmp x8, #0
        if (x0 != 0) goto B19;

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
        if ((w8 & (1UL << 0)) != 0) goto B19;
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

    B19:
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
        if (ArmCondition.LT) goto B29;
        System.Array.Clear(/* … */);
        goto B29;

    B6:

    B29:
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
        // Async MoveNext: 1812 bytes, 101 blocks, 35 conditional branches.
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
        // Generated implementations: 4, 2364 bytes total.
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
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B13;
        if (x0 == 0) goto B7;

    B12:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        // cmp x8, #0
        if (x0 != 0) goto B12;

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
