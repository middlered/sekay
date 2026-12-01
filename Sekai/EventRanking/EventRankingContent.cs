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
        if (x0 == 0) goto B11;
        TailCall(Sekai.EventRanking.EventRankingPage.GetCharacterTabCurrentCharacterId);

    B11:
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
        // Async MoveNext: 2372 bytes, 138 blocks, 52 conditional branches.
        // Async call: Sekai.EventRanking.EventRankingContent.GetWorldBloomRankingPageViewModel x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetOwnRankingAndNearFirstIndex x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupButton x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupCharacterTabCellViewDataList x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupCharacterTabGroup x1
        // Async call: Sekai.EventRanking.EventRankingContent.SetupTab x1
        // Async call: Sekai.EventRanking.EventRankingPage.SetPosition x4
        // Async call: Sekai.EventRanking.EventRankingPage.Setup x4
        // Async call: Sekai.EventRanking.EventRankingPage.UpdateFinaleChapterListView x1
        // Async call: Sekai.WorldBloomChapterUtility.IsOpenWorldBloomEvent x2
        // Generated implementations: 2, 2384 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B93:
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
        if (ArmCondition.NE) goto B55;
        if (x8 == 0) goto B55;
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
        if (w0 != 0) goto B78;
        goto B64;

    B77:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B78:
        if (x0 != 0) goto B92;
        goto B69;

    B80:
        if (x3 == 0) goto B55;
        if (x8 == 0) goto B33;
        if (x20 != 0) goto B83;
        goto B69;

    B28:
        if (x3 == 0) goto B55;
        if (x8 == 0) goto B35;
        goto B36;

    B33:
        if (x20 != 0) goto B83;
        goto B69;

    B35:

    B36:
        if (x20 == 0) goto B69;

    B83:
        EventRanking.EventRankingPage.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        EventRanking.EventRankingPage.SetPosition(/* … */);

    B41:
        if (x0 == 0) goto B69;
        goto B88;

    B43:

    B85:
        if (x20 == 0) goto B69;
        EventRanking.EventRankingPage.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        EventRanking.EventRankingPage.SetPosition(/* … */);

    B51:
        if (x0 == 0) goto B69;

    B88:
        EventRanking.EventRankingPage.SetPosition(/* … */);

    B55:
        if (x0 == 0) goto B69;
        EventRanking.EventRankingPage.SetActive(/* … */);
        if (x0 == 0) goto B69;
        EventRanking.EventRankingPage.SetActive(/* … */);
        if (x0 == 0) goto B69;
        EventRanking.EventRankingPage.SetActive(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B58;

    B64:
        return;

    B58:
        if (x0 == 0) goto B69;

    B92:
        TailCall(Sekai.EventRanking.EventRankingPage.SetActive);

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
        if (x0 == 0) goto B30;
        EventRanking.EventRankingPage.GetCharacterTabCurrentCharacterId(/* … */);
        if (x0 == 0) goto B30;
        EventRankingPageViewModel.GetUserRankings(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B21;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 != 0) goto B34;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B38;

    B10:
        if (x8 == 0) goto B30;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B36;

    B21:
        TailCall(Unresolved);

    B36:
        if (x0 == 0) goto B30;
        EventRankingPageViewModel.GetOwnRanking(/* … */);

    B38:
        UnresolvedCall();
        if (x8 == 0) goto B30;
        // cmp x8, #5
        return;

    B30:
        UnresolvedCall();
    }

    private void SetupButton(Action<EventRankingContent.PageType, bool, int> onClickReward)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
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
        // Generated implementations: 1, 112 bytes total.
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

    B15:
        TailCall(Sekai.EventRanking.EventRankingPage.SetupCharacterTabGroup);

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        goto B15;

    B13:
        UnresolvedCall();
    }

    private void SetupPage(EventRankingPage page, EventRankingPageViewModel pageViewModel, int firstIndex, UserRankingStatus userRankingStatus)
    {
        if (x8 == 0) goto B1;
        if (x20 == 0) goto B8;

    B9:
        EventRanking.EventRankingPage.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.EventRanking.EventRankingPage.SetPosition);

    B7:
        return;

    B1:
        if (x20 != 0) goto B9;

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
        goto B71;

    B17:
        if (x0 == 0) goto B48;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B48;

    B71:
        // cmp w9, #3
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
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
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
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
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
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
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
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
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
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
