// Sekai.EventRanking.EventRankingContent
namespace Sekai.EventRanking;

class EventRankingContent
{
    public EventRankingContent()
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

    public Nullable<int> GetCharacterTabCurrentCharacterId()
    {
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UIPartsCharacterTabGroup.GetCurrentCharacterId);

    B9:
        UnresolvedCall();
    }

    private EventRankingPageViewModel GetWorldBloomRankingPageViewModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        // cmp w9, w10
        if (ArmCondition.HS) goto B24;
        if (x8 == 0) goto B23;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B11;
        return Result();

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public UniTask Initialize(int ownScore, bool isRankingJoined, Action<EventRankingContent.PageType, bool, int> OnClickReward, Func<EventRankingAPIType, UniTask<EventRankingPageViewModel>> connectDataService, Func<UniTask<EventRankingPageViewModel>> getEventRankingBorder, MasterEvent master, GameEventType gameEventType)
    {
        // Async MoveNext: 2384 bytes, 146 blocks, 56 conditional branches.
        // Async call: Sekai.EventRanking.EventRankingContent.GetWorldBloomRankingPageViewModel x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetOwnRankingAndNearFirstIndex x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupButton x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupCharacterTabCellViewDataList x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupCharacterTabGroup x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupTab x1
        // Async call: Sekai.EventRanking.EventRankingPage.Setup x4
        // Async call: Sekai.EventRanking.EventRankingPage.UpdateFinaleChapterListView x1
        // Async call: Sekai.UI.ListView.SetContentFirstIndex x4
        // Async call: Sekai.WorldBloomChapterUtility.IsOpenWorldBloomEvent x2
        // Generated implementations: 2, 2396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnSelectCellTabList(EventRankingContent.TabCellData tabCellData)
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x22 == 0) goto B69;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        WorldBloomChapterUtility.IsOpenWorldBloomEvent(/* … */);
        if (w0 == 0) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B69;
        if (w8 == 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        if (x8 == 0) goto B54;
        EventRanking.EventRankingContent.SetOwnRankingAndNearFirstIndex(/* … */);
        if (x3 == 0) goto B69;
        if (x8 == 0) goto B35;
        goto B36;

    B14:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        // cmp w8, #0
        EventRanking.EventRankingPage.SetActive(/* … */);
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        // cmp w8, #1
        EventRanking.EventRankingPage.SetActive(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B22;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        // cmp w8, #2
        EventRanking.EventRankingPage.SetActive(/* … */);

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B64;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B26:
        if (x19 != 0) goto B66;
        goto B69;

    B28:
        if (x3 == 0) goto B54;
        if (x8 == 0) goto B43;
        goto B44;

    B31:
        if (x3 == 0) goto B54;
        if (x8 == 0) goto B46;
        if (x20 != 0) goto B47;
        goto B69;

    B35:

    B36:
        if (x20 == 0) goto B69;
        EventRanking.EventRankingPage.Setup(/* … */);
        if (w8 == 0) goto B40;
        if (x0 == 0) goto B69;
        UI.ListView.SetContentFirstIndex(/* … */);

    B40:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        goto B53;

    B43:

    B44:
        if (x20 != 0) goto B47;
        goto B69;

    B46:
        if (x20 == 0) goto B69;

    B47:
        EventRanking.EventRankingPage.Setup(/* … */);
        if (w8 == 0) goto B50;
        if (x0 == 0) goto B69;
        UI.ListView.SetContentFirstIndex(/* … */);

    B50:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;

    B53:
        UI.ListView.SetContentFirstIndex(/* … */);

    B54:
        if (x20 == 0) goto B69;
        if (x0 == 0) goto B69;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B69;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x20 == 0) goto B69;
        if (x0 == 0) goto B69;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B69;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x20 == 0) goto B69;
        if (x0 == 0) goto B69;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B69;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B65;

    B64:
        return;

    B65:
        if (x19 == 0) goto B69;

    B66:
        if (x0 == 0) goto B69;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B69;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B69:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        EventRanking.EventRankingPage.SetupTween(/* … */);
        if (x0 == 0) goto B13;
        EventRanking.EventRankingPage.SetupTween(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B13;
        EventRanking.EventRankingPage.SetupTween(/* … */);

    B7:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B13;
        TailCall(Sekai.EventRanking.EventRankingPage.SetupTween);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetOwnRankingAndNearFirstIndex()
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B21;
        WorldBloomChapterUtility.IsOpenWorldBloomEvent(/* … */);
        if (w0 == 0) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B10;
        if (x21 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B19;

    B10:
        if (x8 == 0) goto B30;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B21;
        if (x0 == 0) goto B30;
        EventRankingPageViewModel.GetOwnRanking(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B29;
        goto B30;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B17:
        if (x0 == 0) goto B30;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);

    B19:
        if (x0 == 0) goto B30;
        EventRankingPageViewModel.GetUserRankings(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B22;

    B21:
        TailCall(Unresolved);

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B29:
        // cmp x8, #5
        return;

    B30:
        UnresolvedCall();
    }

    private void SetupButton(Action<EventRankingContent.PageType, bool, int> onClickReward)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupCharacterTabCellViewDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        WorldBloomChapterUtility.CollectCharacterTabCellViewData(/* … */);
        UnresolvedCall();

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupCharacterTabGroup(bool initialize)
    {
        // Generated implementations: 1, 124 bytes total.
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
        if (x0 == 0) goto B9;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B9;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        if (x0 == 0) goto B13;
        TailCall(Sekai.EventRanking.EventRankingPage.SetupCharacterTabGroup);

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        TailCall(Sekai.EventRanking.EventRankingPage.SetupCharacterTabGroup);

    B13:
        UnresolvedCall();
    }

    private void SetupPage(EventRankingPage page, EventRankingPageViewModel pageViewModel, int firstIndex, UserRankingStatus userRankingStatus)
    {
        if (x8 == 0) goto B3;
        if (x20 != 0) goto B4;
        goto B8;

    B3:
        if (x20 == 0) goto B8;

    B4:
        EventRanking.EventRankingPage.Setup(/* … */);
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupTab()
    {
        // Generated implementations: 3, 344 bytes total.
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
        if (w8 == 0) goto B17;

    B4:
        // cmp w9, #3
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B53;
        if (w8 == 0) goto B52;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B53;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B52;
        goto B36;

    B17:
        if (x0 == 0) goto B48;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 != 0) goto B4;
        goto B48;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B53;
        if (w8 == 0) goto B52;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B53;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B52;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B53;
        // cmp w8, #2
        if (ArmCondition.LS) goto B52;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B51;
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x23 != 0) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B51;
        // cmp w9, w10
        if (ArmCondition.HS) goto B52;
        if (x8 == 0) goto B51;
        if (x20 == 0) goto B51;
        CallIndirect(x9);

    B48:
        if (x8 == 0) goto B51;
        // cmp w9, w10
        if (ArmCondition.HS) goto B52;
        TailCall(Sekai.EventRanking.EventRankingContent.OnSelectCellTabList);

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
    }

    private EventRankingContent.TabCellData get_CurrentTabCellData()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    private bool get_existsBorderRanking()
    {
        // cmp w8, #3
        return Result();
    }

    private bool get_isWorldBloomEvent()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterEvent.IsWorldBloomEvent);

    B2:
        return Result();
    }

}
