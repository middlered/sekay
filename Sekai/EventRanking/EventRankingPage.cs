// Sekai.EventRanking.EventRankingPage
namespace Sekai.EventRanking;

class EventRankingPage
{
    public EventRankingPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool ExistsRankings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B13;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B13;
        EventRankingPageViewModel.ExistsWorldBloomRankings(/* … */);
        return Result();

    B9:
        if (x0 == 0) goto B13;
        TailCall(Sekai.EventRankingPageViewModel.ExistsCommonRanking);

    B11:
        if (x19 == 0) goto B13;
        EventRankingPageViewModel.ExistsCommonRanking(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public Nullable<int> GetCharacterTabCurrentCharacterId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsCharacterTabGroup.GetCurrentCharacterId);

    B8:
        UnresolvedCall();
    }

    private int GetCurrentChapterOwnScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B16;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UserDataManager.GetUserWorldBloomByEventIdAndCharacterId(/* … */);
        if (x0 == 0) goto B4;
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private string GetNoneRankingWordingText(bool existsCommonRanking, UserRankingStatus userRankingStatus, GameEventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w22, #1
        if (ArmCondition.NE) goto B6;
        // cmp w20, #3
        return Result();

    B5:
        return Result();

    B6:
        if ((w21 & (1UL << 0)) != 0) goto B8;
        EventRanking.EventRankingPage.IsAggregate(/* … */);
        if (w0 == 0) goto B9;

    B8:
        return Result();

    B9:
        return Result();
    }

    private bool IsAggregate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B13;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B13;
        EventRankingPageViewModel.IsAggregateWorldBloomChapter(/* … */);
        return Result();

    B9:
        if (x8 == 0) goto B13;
        return Result();

    B11:
        if (x19 == 0) goto B13;
        return Result();

    B13:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        // cmp w10, w9
        if (ArmCondition.LO) goto B21;
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B28;
        if (x0 == 0) goto B20;
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w9, w10
        if (ArmCondition.LO) goto B32;
        goto B22;

    B28:
        if (x0 == 0) goto B20;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if (x21 == 0) goto B20;
        EventRankingPageViewModel.GetUserRankings(/* … */);
        if (x19 == 0) goto B20;
        if (x0 == 0) goto B20;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B20;

    B32:
        _ = EventRankingPageViewModel.ShouldShowOwnFrame;
        TailCall(Sekai.EventRanking.EventRankingCell.Setup);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w10, w9
        if (ArmCondition.LO) goto B13;
        // cmp x8, x1
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B19:
        return;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B22:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsCardThumbnail.SetReferenceTween);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void OnSelectCharacterTab(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B33;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        EventRankingPageViewModel.GetUserRankings(/* … */);
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B8;
        goto B33;

    B7:
        if (x0 == 0) goto B33;

    B8:
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B33;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        EventRanking.EventRankingPage.GetCurrentChapterOwnScore(/* … */);
        if (x0 == 0) goto B33;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B33;
        EventRankingPageViewModel.GetWorldBloomRankingByCharacterId(/* … */);
        if (x0 == 0) goto B33;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        EventRanking.EventRankingPage.SetNoneRankingText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        EventRanking.EventRankingPage.SetupCounting(/* … */);
        EventRanking.EventRankingPage.SetOwnPointTitleText(/* … */);
        if (x8 != 0) goto B25;
        goto B26;

    B18:
        if (x0 == 0) goto B33;
        EventRankingPageViewModel.ExistsCommonRanking(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B33;
        EventRanking.EventRankingPage.SetNoneRankingText(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UI.ListView.Show(/* … */);
        EventRanking.EventRankingPage.SetOwnPointTitleText(/* … */);
        if (x8 == 0) goto B26;

    B25:
        CallIndirect(x9);

    B26:
        return;

    B27:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        EventRanking.EventRankingPage.SetOwnPointTitleText(/* … */);
        if (x8 != 0) goto B25;
        goto B26;

    B33:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        if (w1 == 0) goto B4;
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B7:
        UnresolvedCall();
    }

    private void SetNoneRankingText(bool existsCommonRanking, UserRankingStatus userRankingStatus, GameEventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w22, #1
        if (ArmCondition.NE) goto B8;
        // cmp w21, #3
        if (x0 != 0) goto B20;
        goto B19;

    B6:
        if (x0 != 0) goto B20;
        goto B19;

    B8:
        if ((w20 & (1UL << 0)) != 0) goto B10;
        EventRanking.EventRankingPage.IsAggregate(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x0 != 0) goto B20;
        goto B19;

    B12:
        if (x0 == 0) goto B19;

    B20:
        _ = UnityEngine.Component.gameObject;
        if ((w20 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B21:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);

    B22:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B19:
        UnresolvedCall();
    }

    private void SetOwnPointTitleText(GameEventType eventType)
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
        // cmp w20, #3
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterEvent(/* … */);
        // cmp w20, #4
        if (ArmCondition.NE) goto B7;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B29;
        TailJumpIndirect(x3);

    B11:
        if (x0 == 0) goto B29;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B29;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B29;
        EventRankingPageViewModel.GetWorldBloomRankingByCharacterId(/* … */);
        if (x0 == 0) goto B29;
        WorldBloomChapterUtility.GetChapterByEventIdAndGameCharacterId(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 != 0) goto B22;

    B29:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B29;

    B22:
        CallIndirect(x9);
        return;
    }

    public void SetPosition(int firstIndex)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B5:
        UnresolvedCall();
    }

    public void Setup(int ownScore, int eventId, EventRankingPageViewModel pageViewModel, UserRankingStatus userRankingStatus, GameEventType eventType)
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
        EventRanking.EventRankingPage.SetOwnPointTitleText(/* … */);
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B80;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B5;
        UIPartsMasterLevel.SetupTween(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B80;
        UnresolvedCall();
        // cmp w21, #4
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B80;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if (x23 == 0) goto B80;
        EventRankingPageViewModel.GetUserRankings(/* … */);
        if (x8 == 0) goto B22;
        if (x0 != 0) goto B23;
        goto B80;

    B13:
        if (x23 == 0) goto B80;
        EventRankingPageViewModel.ExistsCommonRanking(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        EventRanking.EventRankingPage.SetNoneRankingText(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        EventRankingPageViewModel.GetUserRankings(/* … */);
        if (x8 == 0) goto B82;
        if (x0 != 0) goto B33;
        goto B80;

    B22:
        if (x0 == 0) goto B80;

    B23:
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B80;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (x0 == 0) goto B80;
        UI.UIPartsCharacterTabGroup.GetCurrentCharacterId(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B80;
        EventRankingPageViewModel.GetWorldBloomRankingByCharacterId(/* … */);
        if (x0 == 0) goto B80;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        EventRanking.EventRankingPage.SetNoneRankingText(/* … */);
        EventRanking.EventRankingPage.GetCurrentChapterOwnScore(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B80;
        UI.CustomTextMesh.SetText(/* … */);
        goto B83;

    B34:
        if (x21 == 0) goto B80;
        EventRankingPageViewModel.ExistsCommonRanking(/* … */);
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B39;
        if (x0 != 0) goto B40;
        goto B80;

    B82:
        if (x0 == 0) goto B80;

    B33:
        UI.ListView.CreateViewItem(/* … */);
        goto B83;

    B39:
        if (x0 == 0) goto B80;

    B40:
        UI.ListView.CreateViewItem(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B80;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B80;
        EventRanking.EventRankingPage.SetNoneRankingText(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        UI.ListView.Show(/* … */);

    B83:
        RankMatchUtility.GetUserRankMatchSeasonInSession(/* … */);
        if (w9 == 0) goto B85;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;
        goto B79;

    B85:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B79;

    B50:
        if (x20 == 0) goto B79;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        RankMatchUtility.GetSeasonJoinStatusOf(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B62;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        MasterDataManager.GetMasterRankMatchTier(/* … */);
        RankMatchUtility.GetMasterRankMatchClass(/* … */);
        if (x0 == 0) goto B80;
        RankLive.UIPartsRankLiveTierIcon.Refresh(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        if (w0 == 0) goto B70;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B80;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        goto B77;

    B62:
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B78;
        goto B80;

    B70:
        if (x21 == 0) goto B80;
        if (x0 == 0) goto B80;
        UIPartsRankLiveClass.SetData(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;

    B77:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;

    B78:
        UnityEngine.GameObject.SetActive(/* … */);

    B79:
        EventRanking.EventRankingPage.UpdateListView(/* … */);
        return;

    B80:
        UnresolvedCall();
    }

    public void SetupCharacterTabGroup(List<UIPartsCharacterSelectorCell.ViewData> viewDataList, Action onSelectCharacterTab, bool initialize)
    {
        // Generated implementations: 1, 552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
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

    B31:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x24 == 0) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        System.Math.Max(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 != 0) goto B27;
        goto B29;

    B24:
        if (x22 == 0) goto B29;
        if (x21 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B27:
        UI.UIPartsFlexibleTabGroup<object>.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    public void SetupCounting(int ownScore)
    {
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        UIPartsMasterLevel.SetupTween(/* … */);

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void SetupTween()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UIPartsMasterLevel.SetupTween(/* … */);

    B4:
        if (w8 == 0) goto B8;
        if (x20 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public void UpdateFinaleChapterListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        // cmp w0, #0
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B4:
        if (w8 == 0) goto B14;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B6:
        if (w8 == 0) goto B17;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B25:
        if (w9 == 0) goto B28;

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B23;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x20 == 0) goto B24;
        _ = UnityEngine.RectTransform.offsetMax;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B15:
        if (x20 == 0) goto B24;
        _ = UnityEngine.RectTransform.offsetMax;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B18:
        if (x20 == 0) goto B24;
        _ = UnityEngine.RectTransform.offsetMax;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        if (w9 != 0) goto B26;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B21:
        if (x20 == 0) goto B24;
        _ = UnityEngine.RectTransform.offsetMax;
        UnityEngine.RectTransform.set_offsetMax(/* … */);

    B23:
        TailCall(Sekai.EventRanking.EventRankingPage.UpdateListView);

    B24:
        UnresolvedCall();
    }

    private void UpdateListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B7;
        TailCall(Sekai.EventRanking.EventRankingPage.UpdateListView);

    B23:
        TailCall(Sekai.EventRanking.EventRankingPage.UpdateListView);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private void UpdateListView(bool isRankingBorder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #0
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B4:
        if (w8 == 0) goto B18;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B6:
        if (w8 == 0) goto B21;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B31:
        if (w9 == 0) goto B36;

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B33:
        if (w9 == 0) goto B38;

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B12:
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B30;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B16:
        if (x21 == 0) goto B30;
        _ = UnityEngine.RectTransform.offsetMin;
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if (w8 != 0) goto B5;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B19:
        if (x21 == 0) goto B30;
        _ = UnityEngine.RectTransform.offsetMin;
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if (w8 != 0) goto B7;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B22:
        if (x21 == 0) goto B30;
        _ = UnityEngine.Transform.localPosition;
        // cmp w19, #0
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w9 != 0) goto B32;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B25:
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B34;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B29:
        return;

    B30:
        UnresolvedCall();
    }

}
