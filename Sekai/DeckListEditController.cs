// Sekai.DeckListEditController
namespace Sekai;

class DeckListEditController
{
    public DeckListEditController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddCacheLoadAssetBundleMasterCard(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B8:
        UnresolvedCall();
    }

    private void AutoEditMainDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (x8 == 0) goto B16;
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        // cmp w9, w10
        if (ArmCondition.HS) goto B30;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B30;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B29;
        TailCall(Sekai.WorldBloomRecommendedDeckOrganizationDialog.Setup);

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        // cmp w9, w10
        if (ArmCondition.HS) goto B30;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B30;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B29;
        TailCall(Sekai.RecommendedDeckOrganizationDialog.Setup);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public void ChangeDeckBack()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.DeckListView.ChangeDeck);

    B2:
        UnresolvedCall();
    }

    public void ChangeDeckNext()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.DeckListView.ChangeDeck);

    B2:
        UnresolvedCall();
    }

    public void ClearSupportDeckData()
    {
        TailCall(Unresolved);
    }

    public bool ContainsCardIdInSupportDeck(HashSet<int> cardIds)
    {
        // Generated implementations: 2, 152 bytes total.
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
        if (x19 == 0) goto B13;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    public void CreateData(bool isOnlyMV = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w20 == 0) goto B4;
        DeckListView.DeckListData.SetupForMVOnly(/* … */);
        goto B5;

    B4:
        DeckListView.DeckListData.Setup(/* … */);

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B7:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        goto B11;

    B10:

    B11:
        // cmp w24, w9
        if (ArmCondition.GE) goto B27;
        goto B14;

    B13:
        if (x8 == 0) goto B28;

    B14:
        if (x9 == 0) goto B28;
        // cmp x24, x10
        if (ArmCondition.HS) goto B29;
        if (x10 == 0) goto B28;
        if (x10 == 0) goto B28;
        // cmp w27, w11
        if (ArmCondition.GE) goto B10;
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        if (x23 == 0) goto B13;
        if (x0 == 0) goto B28;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B28;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B13;

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public PutUserDeckAPI CreatePutUserDeckAPI(PutUserDeckRequest putUserDeckRequest)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Service.DeckEditDataService.CreatePutUserDeckAPI);

    B2:
        UnresolvedCall();
    }

    public void CreateSupportDeckData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (w8 == 0) goto B5;

    B2:
        DeckUtility.GetMainDeck(/* … */);
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        DeckUtility.GetMainDeck(/* … */);
        if (x0 == 0) goto B8;

    B6:
        if (x20 == 0) goto B8;
        WorldBloomChapterUtility.CreateSupportDeckDataArray(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void DisposeCacheLoadAssetBundleMasterCard()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B17;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x19 == 0) goto B18;
        AssetManager.Dispose(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask<bool> ExecuteEditAPI(bool checkChangedMainDeck = true)
    {
        // Async MoveNext: 2808 bytes, 165 blocks, 55 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.DeckCardOrderLocalSettings.LoadFromStorage x1
        // Async call: Sekai.DeckCardOrderLocalSettings.SaveToStorage x1
        // Async call: Sekai.DeckListEditController.GetChangeMainDeckId x1
        // Async call: Sekai.DeckListEditController.PutDeckAPI x1
        // Async call: Sekai.DeckListEditController.SaveDeckForEdit x1
        // Async call: Sekai.DeckListEditController.SaveDeckForEmpty x1
        // Async call: Sekai.PutUserDeckRequest..ctor x1
        // Async call: Sekai.Service.DeckEditDataService.IsValidRequest x1
        // Async call: Sekai.UserMvDeckData.LoadFromStorage x1
        // Async call: Sekai.UserMvDeckData.SaveToStorage x1
        // Async call: Sekai.WorldBloomChapterUtility.CreateSupportDeckUpdates x1
        // Async call: System.Array.Clear x1
        // Async call: System.Array.Find<__Il2CppFullySharedGenericType> x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 2980 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Nullable<int> GetChangeMainDeckId(bool isChanged)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;

    B8:
        return Result();

    B9:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask HandleDeckMemberSwap(bool shouldSwap, CardDeckCutOutViewDataBase targetMember, CardDeckCutOutViewDataBase sourceMember)
    {
        // Async MoveNext: 1588 bytes, 126 blocks, 53 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.DeckCardOrderLocalSettings.LoadFromStorage x1
        // Async call: Sekai.DeckCardOrderLocalSettings.SetDeckCardOrderFromMemberData x1
        // Async call: Sekai.DeckListView.SetDeck x1
        // Async call: Sekai.DeckView.DeckData.SwapMember x1
        // Async call: Sekai.EventUtility.get_DisplayableWorldBloomEvent x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Generated implementations: 2, 1600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Hide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        DeckListView.Hide(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Initialize(bool isAvailableCostumeSelection, Nullable<LivePlayMode> livePlayMode, bool isMVOnlyDeck = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.DeckEditDataService>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        DeckListView.Initialize(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public bool IsDifferentLeader()
    {
        if (x8 == 0) goto B18;
        if (x10 == 0) goto B18;
        if (x9 == 0) goto B18;
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;
        if (x11 == 0) goto B18;
        if (x11 == 0) goto B18;
        if (x12 == 0) goto B17;
        if (w12 == 0) goto B19;
        if (x11 == 0) goto B18;
        if (x11 == 0) goto B18;
        // cmp w8, w10
        if (ArmCondition.HS) goto B19;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w9 == 0) goto B19;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w9, w8
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public bool IsMainDeckLeaderChange(CardDeckCutOutViewDataBase data)
    {
        if (x1 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.NE) goto B26;
        // cmp w9, #5
        if (ArmCondition.NE) goto B5;
        goto B25;

    B5:
        if (x9 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.HS) goto B35;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B26;
        if (w9 == 0) goto B35;
        if (x0 == 0) goto B34;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.HS) goto B35;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (w9 == 0) goto B35;
        if (w8 == 0) goto B27;
        if (x9 == 0) goto B34;
        if (x9 != 0) goto B31;
        goto B34;

    B25:
        return Result();

    B26:
        return Result();

    B27:
        if (x9 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x10 == 0) goto B34;
        // cmp w11, w10
        if (ArmCondition.NE) goto B33;

    B31:
        if (x10 == 0) goto B34;
        // cmp w8, #0
        // ccmp w9, w10, #0, ne
        return Result();

    B33:
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public bool IsValidCurrentDeck()
    {
        // Generated implementations: 2, 56 bytes total.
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
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        DeckListEditController.ContainsCardIdInSupportDeck(/* … */);
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public bool IsValidDeckEditCardSelect(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        // cmp w8, #5
        if (ArmCondition.NE) goto B7;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        DeckListEditController.ContainsCardIdInSupportDeck(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void MoveNextSupportDeck()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsFlexibleTabGroup<object>.MoveNextTab);

    B5:
        UnresolvedCall();
    }

    public void MovePrevSupportDeck()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsFlexibleTabGroup<object>.MovePrevTab);

    B5:
        UnresolvedCall();
    }

    private void OnCardRecommendedCallBack(HashSet<int> cardIds)
    {
        // Generated implementations: 2, 252 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B37;
        _ = EventUtility.DisplayableWorldBloomEvent;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B37;
        if (w8 == 0) goto B38;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B37;
        if (x8 == 0) goto B37;
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (w9 == 0) goto B38;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterCard(/* … */);
        // cmp w25, w26
        if (ArmCondition.NE) goto B26;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B22;
        if (x23 == 0) goto B37;
        if (x24 == 0) goto B37;
        // cmp w8, w9
        if (ArmCondition.NE) goto B27;

    B22:
        DeckListEditController.ContainsCardIdInSupportDeck(/* … */);
        if (w0 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(Sekai.DeckUtility.ShowConfirmRemoveSupportDeckMemberDialog);

    B26:
        TailCall(Sekai.DeckListEditController.SetRecommendedCardToCurrentDeck);

    B27:
        if (x8 == 0) goto B37;
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x0 == 0) goto B37;
        SupportDeckData.IsEmptyDeck(/* … */);
        if (w0 == 0) goto B34;
        DeckListEditController.SetRecommendedCardToCurrentDeck(/* … */);
        DeckListEditController.ResetSupportDeckData(/* … */);
        DeckListEditController.UpdateSupportDeckView(/* … */);
        if (x0 == 0) goto B37;
        DeckListView.DeckListData.UpdateData(/* … */);
        if (x0 == 0) goto B37;
        TailCall(Sekai.DeckListView.SetDeck);

    B34:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TailCall(Sekai.DeckUtility.ShowConfirmChangeLeaderDialog);

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private void OnClickAutoEdit()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B4;
        TailCall(Sekai.DeckListEditController.AutoEditMainDeck);

    B3:
        TailCall(Sekai.DeckListEditController.ShowSupportDeckRecommendedOrganizationDialog);

    B4:
        return;
    }

    private void OnClickCard(CardDeckCutOutViewDataBase data)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B7;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x3);

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B7:
        return;
    }

    public void OnClickDeckEditCardSelectCell(CardDeckCutOutViewDataBase data)
    {
        if (x1 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B9:
        UnresolvedCall();
    }

    public void OnClickDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B54;
        if (x19 == 0) goto B54;
        if (x8 == 0) goto B54;
        // cmp w9, w10
        if (ArmCondition.HS) goto B55;
        if (x21 == 0) goto B54;
        if (x10 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;
        if (x9 == 0) goto B48;
        goto B12;

    B11:
        // cmp w8, w25
        if (ArmCondition.EQ) goto B48;

    B12:
        if (x26 == 0) goto B54;
        if (x11 == 0) goto B11;
        // cmp w12, w11
        if (ArmCondition.NE) goto B11;
        // cmp w8, w11
        goto B18;

    B16:

    B17:
        if (x10 == 0) goto B54;

    B18:
        // cmp w27, w11
        if (ArmCondition.GE) goto B44;
        if (x22 == 0) goto B54;
        if (x10 == 0) goto B17;
        if (x11 == 0) goto B54;
        // cmp w11, w10
        // ccmp w25, w27, #4, eq
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B54;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B27:
        if (w8 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B30:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B33:
        // cmp w8, #2
        if (ArmCondition.LS) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B36:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B39:
        // cmp w8, #4
        if (ArmCondition.LS) goto B55;
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B16;
        goto B17;

    B44:
        if ((w9 & (1UL << 0)) == 0) goto B48;
        // cmp w20, w9
        if (x10 == 0) goto B49;
        // cmp w20, w9
        // ccmp w10, w8, #0, eq
        if (ArmCondition.NE) goto B49;
        goto B52;

    B48:
        // cmn w8, #1

    B49:
        DeckCardOrderLocalSettings.LoadFromStorage(/* … */);
        DeckListEditController.SwapMember(/* … */);
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (x0 == 0) goto B53;
        if (x23 == 0) goto B54;

    B51:
        DeckCardOrderLocalSettings.SetDeckCardOrderFromMemberData(/* … */);

    B52:
        return;

    B53:
        if (x23 != 0) goto B51;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickMVOnlyDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B37;
        if (x19 == 0) goto B37;
        if (x8 == 0) goto B37;
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x21 == 0) goto B37;
        if (x11 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (x10 == 0) goto B17;
        goto B12;

    B11:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B17;

    B12:
        if (x12 == 0) goto B37;
        if (x13 == 0) goto B11;
        // cmp w14, w13
        if (ArmCondition.NE) goto B11;
        // cmp w8, w9
        // ccmp w10, w11, #0, eq
        if (ArmCondition.NE) goto B18;
        goto B36;

    B17:

    B18:
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B37;
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x10 == 0) goto B37;
        // cmp w9, w11
        if (ArmCondition.HS) goto B38;
        MVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(/* … */);
        MVOnlyDeckCacheData.GetUnitType(/* … */);
        if (x8 == 0) goto B37;
        if (x22 == 0) goto B37;
        // cmp w8, w9
        if (ArmCondition.NE) goto B27;
        System.Enum.ToString(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        UserDataManager.GetCharacterCostume3D(/* … */);
        if (x0 == 0) goto B37;
        if (x23 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B37;
        System.Enum.ToString(/* … */);
        UnresolvedCall();

    B35:
        DeckListEditController.SwapMember(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public void OnSelectSupportDeckEditCard(CardDeckCutOutViewDataBase data)
    {
        if (x1 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        if (x0 == 0) goto B10;
        SupportDeckData.SetMember(/* … */);
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        DeckListEditController.RemoveSupportDeckMemberIfNeeded(/* … */);
        DeckListEditController.UpdateSupportDeckView(/* … */);
        if (x8 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private UniTask OnSelectedMemberSwap(CardDeckCutOutViewDataBase data)
    {
        // Async MoveNext: 3744 bytes, 277 blocks, 99 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.DeckListEditController.HandleDeckMemberSwap x2
        // Async call: Sekai.DeckListEditController.ResetSupportDeckData x1
        // Async call: Sekai.DeckListEditController.UpdateSupportDeckView x1
        // Async call: Sekai.DeckListView.SetDeck x1
        // Async call: Sekai.DeckUtility.ShowConfirmChangeLeaderDialog x1
        // Async call: Sekai.DeckView.SetCardViews x2
        // Async call: Sekai.EventUtility.get_DisplayableWorldBloomEvent x1
        // Async call: Sekai.MVOnlyDeckCacheData.LoadFromStorage x1
        // Async call: Sekai.SupportDeckData.IsEmptyDeck x1
        // Async call: Sekai.WorldBloomChapterUtility.IsFinalChapterEvent x1
        // Async call: System.Action..ctor x2
        // Async call: System.Enum.ToString x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x14
        // Async call: System.Object..ctor x5
        // Generated implementations: 4, 3884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnSuccessSaveDeck()
    {
        if (x8 == 0) goto B2;
        DeckCardOrderLocalSettings.LoadFromStorage(/* … */);
        DeckCardOrderLocalSettings.SaveToStorage(/* … */);
        TailCall(Sekai.UserMvDeckData.SaveToStorage);

    B2:
        return;
    }

    private void OnSwapModeChanged(bool onCheck)
    {
        if (x0 == 0) goto B8;
        DeckListEditController.SetInteractive(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        DeckSelector.SetButtonEnable(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if ((w20 & (1UL << 0)) != 0) goto B7;
        DeckListEditController.ResetState(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OrganizeSupportDeckRecommend()
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;
        if (x20 == 0) goto B14;
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;
        WorldBloomChapterUtility.GetSupportDeckEffectiveCharacterId(/* … */);
        WorldBloomChapterUtility.GetSupportDeckMemberBonusHighOrder(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        SupportDeckData.ResetDeckDataAll(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        SupportDeckData.SetMember(/* … */);
        if (x0 == 0) goto B15;
        SupportDeckEditView.ResetListAnchorAll(/* … */);
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;
        DeckListEditController.RemoveSupportDeckMemberIfNeeded(/* … */);
        DeckListEditController.UpdateSupportDeckView(/* … */);
        if (x8 == 0) goto B14;
        TailJumpIndirect(x2);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private UniTask<bool> PutDeckAPI(PutUserDeckRequest putUserDeckRequest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallIndirect(x8);
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Service.DeckEditDataService.PutDeckAPI);

    B6:
        UnresolvedCall();
    }

    public void RegisterCallback(Action<bool> onSwitchMemberSwapCheckBox)
    {
        TailCall(Unresolved);
    }

    public void RemoveSupportDeckMemberIfNeeded(DeckView.DeckData deckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x10 == 0) goto B35;
        if (x9 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B8;

    B7:
        // cmp x19, x8
        if (ArmCondition.GE) goto B34;

    B8:
        if (x28 == 0) goto B35;
        if (x24 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B14;

    B12:
        SupportDeckData.ResetDeckData(/* … */);

    B13:
        // cmp w20, w8
        if (ArmCondition.GE) goto B7;

    B14:
        if (x8 == 0) goto B35;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if (x9 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B23:
        if (x10 == 0) goto B35;
        // cmp w10, w21
        if (ArmCondition.EQ) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B23;
        goto B13;

    B27:
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B29:
        if (x10 == 0) goto B35;
        // cmp w10, #5
        if (ArmCondition.NE) goto B35;
        if (ArmCondition.NE) goto B29;
        goto B7;

    B33:
        // cmp w8, #1
        if (ArmCondition.GE) goto B35;

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void ResetState()
    {
        // cmp w8, #0
        DeckListEditController.SetInteractive(/* … */);
        if (x0 == 0) goto B9;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B9;
        DeckView.DeckData.ResetSelected(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.DeckView.SetCardViews);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void ResetSupportDeckData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B26;
        // cmp w9, w10
        if (ArmCondition.HS) goto B27;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B27;
        if (x8 == 0) goto B26;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B11;

    B10:

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (w8 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        DeckUtility.GetMainDeck(/* … */);
        if (x0 == 0) goto B26;
        goto B24;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B26;
        WorldBloomChapterUtility.ResetSupportDeckDataArray(/* … */);
        UnresolvedCall();
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void ResetSupportDeckListAnchorAll()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SupportDeckEditView.ResetListAnchorAll);

    B2:
        UnresolvedCall();
    }

    private void SaveDeckForEdit(DeckView.DeckData deckData, int deckIndex, UserDeck userDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B32;
        if (x8 == 0) goto B32;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        // cmp w23, w24
        if (ArmCondition.NE) goto B8;
        if ((w0 & (1UL << 0)) != 0) goto B17;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);
        if (w0 != 0) goto B10;
        goto B17;

    B8:
        if ((w0 & (1UL << 0)) != 0) goto B10;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B10:
        DeckView.DeckData.IsSameUserDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        DeckView.DeckData.GetConvertedUserDeck(/* … */);
        DeckView.DeckData.IsEmptyDeck(/* … */);
        UnresolvedCall();
        CallConstructor<UserDeckUpdate>(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();

    B13:
        DeckView.DeckData.CheckAndClearSameCharacterInUserMvDeck(/* … */);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w9, w19
        if (ArmCondition.LS) goto B33;
        DeckView.DeckData.IsSameUserMvDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B17:
        return;

    B18:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B26;
        // cmp x9, #6
        if (ArmCondition.NE) goto B26;
        // cmp w9, #5
        if (ArmCondition.LS) goto B33;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        goto B27;

    B26:

    B27:
        if (x24 == 0) goto B32;
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B30:
        // cmp w8, w19
        if (ArmCondition.LS) goto B33;
        TailCall(Unresolved);

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SaveDeckForEmpty(DeckView.DeckData deckData, int deckIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        DeckView.DeckData.IsEnoughMemberDeck(/* … */);
        if (w0 == 0) goto B16;

    B6:
        DeckView.DeckData.GetConvertedUserDeck(/* … */);
        UnresolvedCall();
        CallConstructor<UserDeckUpdate>(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B17;
        // cmp x9, #6
        if (ArmCondition.NE) goto B17;
        // cmp w9, #5
        if (ArmCondition.LS) goto B22;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x23 != 0) goto B18;

    B15:
        UnresolvedCall();

    B16:
        return;

    B17:
        if (x23 == 0) goto B15;

    B18:
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B20:
        // cmp w8, w19
        if (ArmCondition.LS) goto B22;
        TailCall(Unresolved);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetCallback()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        DeckListEditController.SetCallbackAutoEditButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void SetCallbackAutoEditButton()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    private void SetEnabledAutoEditButton(bool enabled)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void SetInteractive(bool interactive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        DeckUtility.GetMainDeckId(/* … */);
        if (x21 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        DeckUtility.GetMainDeckId(/* … */);
        if (x21 == 0) goto B19;

    B6:
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B10:
        return;

    B11:
        if (x0 == 0) goto B19;
        DeckSelector.SetInteractive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomButton.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B17:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B19:
        UnresolvedCall();
    }

    private void SetRecommendedCardToCurrentDeck(HashSet<int> cardIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B34;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x8 == 0) goto B41;
        if (x9 == 0) goto B38;
        if (x8 == 0) goto B39;
        // cmp w9, w10
        if (ArmCondition.HS) goto B35;
        if (x8 == 0) goto B36;
        if (x22 == 0) goto B42;
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B19:
        // cmp w20, w8
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        goto B4;

    B21:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (x0 == 0) goto B34;
        DeckListView.SetDeck(/* … */);
        if (x8 == 0) goto B25;
        CallIndirect(x9);

    B25:
        DeckCardOrderLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.HS) goto B45;
        if (x19 == 0) goto B34;
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (x0 == 0) goto B33;
        if (x20 == 0) goto B34;

    B32:
        DeckCardOrderLocalSettings.SetDeckCardOrderFromMemberData(/* … */);
        return;

    B33:
        if (x20 != 0) goto B32;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B44;

    B36:
        UnresolvedCall();
        goto B44;

    B37:
        UnresolvedCall();
        goto B44;

    B38:
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupSupportDeck(MasterEvent masterEvent, Action<int> onChangedDeck)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x20 == 0) goto B14;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B14;
        UnresolvedCall();
        SupportDeckEditView.SetupView(/* … */);
        SupportDeckEditView.SetupListSize(/* … */);
        SupportDeckEditView.SetActiveArrowButtons(/* … */);
        TailCall(Sekai.SupportDeckEditView.SetCallback);

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public void SetupSupportDeckIndex(int supportDeckIndex)
    {
        return;
    }

    public void SetupView(DeckType viewType, bool has6thMember = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B8;
        if (w21 != 0) goto B21;
        if (x0 == 0) goto B22;
        DeckListView.Show(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B21;

    B8:
        if (x0 == 0) goto B22;
        DeckListView.Hide(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B21;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B13:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B17:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.SupportDeckEditView.ResetListAnchorAll);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void Show(DeckType viewType = (DeckType)0, bool has6thMember = false)
    {
        DeckListEditController.SetupView(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void ShowSupportDeckRecommendedOrganizationDialog()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SwapMember(DeckView.DeckData deckData, CardDeckCutOutViewDataBase data, int editMemberIndex, bool isSameMemberIndex)
    {
        // cmn w3, #1
        if (ArmCondition.EQ) goto B14;
        if (w4 != 0) goto B14;
        if (x21 == 0) goto B22;
        if (x20 == 0) goto B22;
        if (x24 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.HS) goto B23;
        if (x23 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w25, w8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        if (x24 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w8, w22
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        CallIndirect(x9);
        goto B20;

    B14:
        if (x21 == 0) goto B22;
        if (x20 == 0) goto B22;
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w22, w8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B22;
        DeckListView.SetDeck(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateSupportDeck()
    {
        if (x9 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, w10
        if (ArmCondition.HS) goto B7;
        DeckListEditController.RemoveSupportDeckMemberIfNeeded(/* … */);
        DeckListEditController.UpdateSupportDeckView(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void UpdateSupportDeckData()
    {
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B4;

    B3:
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;

    B4:
        if (x9 == 0) goto B12;
        if (x21 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.LT) goto B3;

    B8:
        if (x0 == 0) goto B12;
        CardViewDataBase.SetupUserCardData(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B8;
        goto B3;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateSupportDeckView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        TailCall(Sekai.SupportDeckEditView.SetupSupportDeckView);

    B11:
        UnresolvedCall();
    }

    public void UpdateView()
    {
        if (x0 == 0) goto B3;
        DeckListView.DeckListData.UpdateData(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.DeckListView.SetDeck);

    B3:
        UnresolvedCall();
    }

    public SupportDeckData get_CurrentChapterSupportDeckData()
    {
        // Generated implementations: 1, 324 bytes total.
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        WorldBloomChapterUtility.GetCurrentChapterCharacterId(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;

    B5:
        return Result();

    B6:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public DeckView.DeckData get_CurrentDeckData()
    {
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w9, w10
        if (ArmCondition.HS) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public SupportDeckData get_CurrentSupportDeckData()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_CurrentSupportDeckIndex()
    {
        return Result();
    }

    public DeckListView.DeckListData get_DeckListData()
    {
        return Result();
    }

    public DeckListView get_DeckListView()
    {
        return Result();
    }

    public bool get_IsMemberSwapMode()
    {
        // cmp w8, #1
        return Result();
    }

    public SupportDeckData[] get_SupportDeckDataArray()
    {
        return Result();
    }

    public DeckType get_ViewType()
    {
        return Result();
    }

    private void set_CurrentSupportDeckIndex(int value)
    {
        return;
    }

    private void set_SupportDeckDataArray(SupportDeckData[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ViewType(DeckType value)
    {
        return;
    }

}
