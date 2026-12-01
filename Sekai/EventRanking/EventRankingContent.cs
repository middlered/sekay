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
        if (x20 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B7:
        if (x0 == 0) goto B20;
        TailCall(Sekai.UI.UIPartsCharacterTabGroup.GetCurrentCharacterId);

    B20:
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
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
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
        // Async MoveNext: 2400 bytes, 146 blocks, 56 conditional branches.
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
        // Generated implementations: 2, 2412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B69;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        WorldBloomChapterUtility.IsOpenWorldBloomEvent(/* … */);
        if (w0 == 0) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B69;
        if (w8 == 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B80;
        // cmp w8, #1
        if (ArmCondition.NE) goto B108;
        if (x8 == 0) goto B108;
        EventRanking.EventRankingContent.SetOwnRankingAndNearFirstIndex(/* … */);
        if (x3 == 0) goto B69;
        if (x8 == 0) goto B43;
        goto B85;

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
        if (ArmCondition.EQ) goto B75;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        // cmp w8, #2
        EventRanking.EventRankingPage.SetActive(/* … */);

    B75:
        if (w9 == 0) goto B77;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B99;
        goto B64;

    B77:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B99:
        if (x19 != 0) goto B58;
        goto B69;

    B80:
        if (x3 == 0) goto B108;
        if (x8 == 0) goto B33;
        if (x20 != 0) goto B100;
        goto B69;

    B28:
        if (x3 == 0) goto B108;
        if (x8 == 0) goto B35;
        goto B36;

    B33:
        if (x20 != 0) goto B100;
        goto B69;

    B35:

    B36:
        if (x20 == 0) goto B69;

    B100:
        EventRanking.EventRankingPage.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B103;
        if (x0 == 0) goto B69;
        UI.ListView.SetContentFirstIndex(/* … */);

    B103:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        goto B107;

    B43:

    B85:
        if (x20 == 0) goto B69;
        EventRanking.EventRankingPage.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B106;
        if (x0 == 0) goto B69;
        UI.ListView.SetContentFirstIndex(/* … */);

    B106:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;

    B107:
        UI.ListView.SetContentFirstIndex(/* … */);

    B108:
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
        if (ArmCondition.NE) goto B117;

    B64:
        return;

    B117:
        if (x19 == 0) goto B69;

    B58:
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
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B13;
        EventRanking.EventRankingPage.SetupTween(/* … */);

    B17:
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B13;
        TailCall(Sekai.EventRanking.EventRankingPage.SetupTween);

    B20:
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
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        WorldBloomChapterUtility.IsOpenWorldBloomEvent(/* … */);
        if (w0 == 0) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B10;
        if (x21 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B47;
        if (w8 == 0) goto B48;

    B42:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        goto B51;

    B10:
        if (x8 == 0) goto B30;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B21;
        if (x0 == 0) goto B30;
        EventRankingPageViewModel.GetOwnRanking(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B29;
        goto B30;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B49:
        if (x0 == 0) goto B30;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);

    B51:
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
        if (x21 != 0) goto B53;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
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
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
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
        if (x20 != 0) goto B12;
        goto B8;

    B3:
        if (x20 == 0) goto B8;

    B12:
        EventRanking.EventRankingPage.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupTab()
    {
        // Generated implementations: 3, 336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B54;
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

    B54:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        goto B98;

    B17:
        if (x0 == 0) goto B48;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B48;

    B98:
        // cmp w9, #3
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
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
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B53;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B52;
        goto B36;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B105;
        UnresolvedCall();

    B105:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:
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
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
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
        if ((w8 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();

    B113:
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
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x1 != 0) goto B70;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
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
