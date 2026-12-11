// Sekai.StoryViewUtility
namespace Sekai;

class StoryViewUtility
{
    private static StorySelectCellGroupView.ViewData CreateCellGroupViewData(int characterId, int chapterNo, IEnumerable<EventStoryEpisode> episodes, bool isMemorialStory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Story.UI.StorySelectCellGroupView.ViewData>(/* … */);
        if (x23 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        StoryViewUtility.CreateCellViewDataList(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private static StorySelectCell.ViewData CreateCellViewData(EventStoryEpisode masterStoryEpisode, int characterId, Nullable<int> chapterNo, bool isWorldBloomEvent = false, bool isMemorialStory = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B14;
        if (x0 == 0) goto B14;
        UserDataManager.GetUserEventEpisodeStatus(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetArchiveEventEpisodeStatusByEpisodeId(/* … */);
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterEventStory(/* … */);
        UnresolvedCall();
        CallConstructor<StorySelectCell.ViewData>(/* … */);
        if (x27 == 0) goto B14;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        if (x26 == 0) goto B14;
        UnresolvedCall();
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StorySelectCell.ViewData.StoryExtension>(/* … */);
        if (x23 == 0) goto B14;
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #0
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private static StorySelectCell.ViewData[] CreateCellViewDataList(int characterId, int chapterNo, IEnumerable<EventStoryEpisode> episodes, bool isMemorialStory)
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B62;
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

    B62:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B49;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B45;
        goto B12;

    B11:
        if (x23 == 0) goto B45;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x23 == 0) goto B46;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        StoryViewUtility.CreateCellViewData(/* … */);
        if (x1 == 0) goto B11;
        if (x19 == 0) goto B47;
        UnresolvedCall();
        goto B11;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B50;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x1 != 0) goto B65;
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static StorySelectCellGroupView.ViewData CreateChapterEDCellViewData(int eventId, bool isMemorialStory)
    {
        // Generated implementations: 3, 236 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B56;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterEventStoryEpisodesByEventStoryId(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x1 != 0) goto B62;
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x1 != 0) goto B65;
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B56;
        if (x25 == 0) goto B30;
        // cmp w8, #1
        if (x20 == 0) goto B38;
        if (ArmCondition.LT) goto B48;
        goto B23;

    B68:
        // cmp w26, w8
        if (ArmCondition.GE) goto B48;

    B23:
        if (x22 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B68;
        // cmp w8, w9
        if (ArmCondition.LE) goto B68;
        StoryViewUtility.CreateCellViewData(/* … */);
        if (x0 == 0) goto B68;
        UnresolvedCall();
        goto B68;

    B30:
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B32:
        if (x25 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B56;
        // cmp w19, w8
        if (ArmCondition.LT) goto B32;
        goto B48;

    B38:
        if (ArmCondition.LT) goto B48;
        goto B41;

    B73:
        // cmp w26, w8
        if (ArmCondition.GE) goto B48;

    B41:
        if (x22 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B73;
        // cmp w8, w9
        if (ArmCondition.LE) goto B73;
        StoryViewUtility.CreateCellViewData(/* … */);
        if (x0 == 0) goto B73;
        goto B56;

    B48:
        UnresolvedCall();
        CallConstructor<Story.UI.StorySelectCellGroupView.ViewData>(/* … */);
        if (x19 == 0) goto B56;
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x1 != 0) goto B77;
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B77:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B56:
        UnresolvedCall();
    }

    private static StorySelectCellGroupView.ViewData CreateChapterOPCellViewData(int eventId, bool isMemorialStory)
    {
        // Generated implementations: 3, 236 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B56;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterEventStoryEpisodesByEventStoryId(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x1 != 0) goto B62;
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x1 != 0) goto B65;
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B56;
        if (x25 == 0) goto B30;
        // cmp w8, #1
        if (x20 == 0) goto B38;
        if (ArmCondition.LT) goto B48;
        goto B23;

    B68:
        // cmp w26, w8
        if (ArmCondition.GE) goto B48;

    B23:
        if (x22 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B68;
        // cmp w8, w9
        if (ArmCondition.GE) goto B68;
        StoryViewUtility.CreateCellViewData(/* … */);
        if (x0 == 0) goto B68;
        UnresolvedCall();
        goto B68;

    B30:
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B32:
        if (x25 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B56;
        // cmp w19, w8
        if (ArmCondition.LT) goto B32;
        goto B48;

    B38:
        if (ArmCondition.LT) goto B48;
        goto B41;

    B73:
        // cmp w26, w8
        if (ArmCondition.GE) goto B48;

    B41:
        if (x22 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B73;
        // cmp w8, w9
        if (ArmCondition.GE) goto B73;
        StoryViewUtility.CreateCellViewData(/* … */);
        if (x0 == 0) goto B73;
        goto B56;

    B48:
        UnresolvedCall();
        CallConstructor<Story.UI.StorySelectCellGroupView.ViewData>(/* … */);
        if (x19 == 0) goto B56;
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x1 != 0) goto B77;
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B77:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B56:
        UnresolvedCall();
    }

    public static int GetCompleteEventStoryCount()
    {
        // Generated implementations: 2, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B72;
        MasterDataManager.GetMasterEventStories(/* … */);
        if (x0 == 0) goto B72;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;
        goto B87;

    B85:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B86:
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B97;

    B87:
        if (x24 == 0) goto B72;
        if (w8 == 0) goto B90;
        if (x22 != 0) goto B92;
        goto B37;

    B90:
        UnresolvedCall();
        if (x22 != 0) goto B92;

    B37:
        if (w9 != 0) goto B91;
        UnresolvedCall();

    B91:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B92:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        StoryViewUtility.GetPairStoryEpisodesForCount(/* … */);
        if (w8 == 0) goto B95;
        if (x23 != 0) goto B86;
        goto B96;

    B95:
        UnresolvedCall();
        if (x23 != 0) goto B86;

    B96:
        if (w9 != 0) goto B85;
        UnresolvedCall();
        goto B85;

    B53:

    B97:
        return Result();

    B72:
        UnresolvedCall();
    }

    public static int GetCompleteUnitStoryCount()
    {
        // Generated implementations: 2, 168 bytes total.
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
        if (x0 == 0) goto B72;
        MasterDataManager.GetMasterUnitStoryEpisodeAll(/* … */);
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B70;

    B5:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B72;

    B68:
        if (x9 == 0) goto B69;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B8;

    B69:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B54;

    B18:

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x20 == 0) goto B52;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (w8 == 0) goto B36;
        if (x21 != 0) goto B40;
        goto B37;

    B36:
        UnresolvedCall();
        if (x21 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B19;

    B41:
        UnresolvedCall();
        goto B53;

    B42:
        if (x21 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B70:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B68;

    B72:
        UnresolvedCall();

    B73:
        CallIndirect(x9);
        if (x0 != 0) goto B18;

    B54:
        goto B41;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x20 != 0) goto B55;
        return Result();

    B52:
        UnresolvedCall();

    B53:

    B55:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B43;
        goto B50;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static IEnumerable<StorySelectCellGroupView.ViewData> GetGroupViewDataList(int eventId, bool isMemorialStory)
    {
        // Generated implementations: 7, 812 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B60;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B60;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B7;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (w8 == 0) goto B15;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B60;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterEventStoryEpisodesByEventStoryId(/* … */);
        StoryViewUtility.CreateChapterOPCellViewData(/* … */);
        StoryViewUtility.CreateChapterEDCellViewData(/* … */);
        if (w8 == 0) goto B63;
        if (x1 != 0) goto B65;
        goto B24;

    B63:
        UnresolvedCall();
        if (x1 != 0) goto B65;

    B24:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        if (x1 != 0) goto B70;
        goto B68;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B70;

    B68:
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B72;
        if (x1 != 0) goto B75;
        goto B73;

    B72:
        UnresolvedCall();
        if (x1 != 0) goto B75;

    B73:
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B77;
        if (x1 != 0) goto B80;
        goto B78;

    B77:
        UnresolvedCall();
        if (x1 != 0) goto B80;

    B78:
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B80:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        if (w8 == 0) goto B61;
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        if (w8 == 0) goto B61;
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B84;
        if (x1 != 0) goto B87;
        goto B85;

    B84:
        UnresolvedCall();
        if (x1 != 0) goto B87;

    B85:
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
    }

    private static IEnumerable<MasterPairStoryEpisode> GetPairStoryEpisodesForCount(int eventStoryId)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B18;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterPairStoryEpisodesByEventStoryId(/* … */);
        if (x0 == 0) goto B16;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x1 != 0) goto B15;
        if (w10 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B18:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B20:
        if (w8 == 0) goto B25;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B26:
        UnresolvedCall();
        return Result();

    B27:
        UnresolvedCall();
    }

    public static int[] GetPublishedADList(IReadOnlyList<MasterCard> viewDataList)
    {
        // Generated implementations: 2, 136 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private static bool GetSideStoryCard(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = MasterCard.ReleaseAtTime;
        if (w9 == 0) goto B22;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B18;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UserDataManager.GetCard(/* … */);
        if (x0 != 0) goto B16;
        _ = MasterCard.ArchiveDisplayType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B16;

    B11:
        return Result();

    B16:
        return Result();

    B22:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B5;

    B18:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static List<MasterCard> GetSideStoryCardList(int gameCharacterId)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetCharacterScenarioDataBundleName(/* … */);
        if (x20 != 0) goto B6;
        goto B23;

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
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetCharacterScenarioDataBundleName(/* … */);
        if (x20 == 0) goto B23;

    B6:
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, #3
        if (ArmCondition.NE) goto B25;
        return Result();

    B25:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B27:
        return Result();

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        AssetManager.DisposeWaitOfFrame(/* … */);
        if (x19 == 0) goto B23;
        if (w8 == 0) goto B30;
        if (x1 != 0) goto B32;
        goto B19;

    B30:
        UnresolvedCall();
        if (x1 != 0) goto B32;

    B19:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    public static List<SideStoryCell.ViewData> GetSideStoryList(int eventId)
    {
        // Generated implementations: 6, 404 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetEventCardListByEventId(/* … */);
        if (w8 == 0) goto B35;
        if (x20 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x20 != 0) goto B39;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B42;
        if (x20 != 0) goto B46;
        goto B43;

    B42:
        UnresolvedCall();
        if (x20 != 0) goto B46;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x20 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x20 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B31:
        UnresolvedCall();
    }

    public static int GetStartedEventStoryCount()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterEventStories(/* … */);
        if (w8 == 0) goto B85;
        if (x19 == 0) goto B86;

    B5:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B83:
        if (x9 == 0) goto B84;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B84:
        UnresolvedCall();
        goto B88;

    B85:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B86:
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B83;

    B15:
        UnresolvedCall();

    B16:

    B88:
        CallIndirect(x9);

    B18:
        if (x20 == 0) goto B53;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B94;

    B32:

    B94:
        CallIndirect(x8);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B59;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B57;
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x22, x0
        if (ArmCondition.GT) goto B18;
        if (x20 == 0) goto B61;
        StoryViewUtility.GetPairStoryEpisodesForCount(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        goto B18;

    B43:
        if (x21 == 0) goto B51;

    B99:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B60;
        return Result();

    B53:
        UnresolvedCall();
        goto B62;

    B54:
        UnresolvedCall();
        goto B62;

    B55:
        UnresolvedCall();
        goto B62;

    B56:
        UnresolvedCall();
        goto B62;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B99;
        goto B51;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetUnitStoryCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterUnitStoryMap(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B12:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B34;
        // cmp w25, w8
        if (ArmCondition.GE) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B37;
        // cmp w25, w9
        if (ArmCondition.HS) goto B39;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        goto B12;

    B31:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
        goto B40;

    B34:
        UnresolvedCall();
        goto B40;

    B35:
        UnresolvedCall();
        goto B40;

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<UnitStorySelectCellData> GetUnitStorySelectCellDataList()
    {
        // Generated implementations: 2, 396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterUnitStoryEpisodeGroupAll(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    public static IReadOnlyList<MasterCard> GetViewDataListByFilteredData(IReadOnlyList<MasterCard> viewDataList, SideStoryFilteredData filteredData)
    {
        // Generated implementations: 3, 600 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B15;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;

    B9:
        if (x0 == 0) goto B16;
        _ = PublishedFilteredData.IsAD;
        if (w0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B16;
        _ = Story.SideStory.SideStoryFilteredData.IsSelectedCharacterAll;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public static IReadOnlyList<MasterCard> GetViewDataListByFilteredSortData(IReadOnlyList<MasterCard> viewDataList, SideStoryFilteredData filteredData, SortData sortData)
    {
        StoryViewUtility.GetViewDataListByFilteredData(/* … */);
        TailCall(Sekai.StoryViewUtility.GetViewDataListBySortData);
    }

    public static IReadOnlyList<MasterCard> GetViewDataListBySortData(IReadOnlyList<MasterCard> viewDataList, SortData sortData)
    {
        // Generated implementations: 5, 348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B50;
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

    B50:
        if (x20 == 0) goto B7;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B51;
        goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B51;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B67;
        if (w8 != 0) goto B80;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x1 != 0) goto B59;
        if (w10 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B80;

    B23:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B73;
        if (w8 != 0) goto B80;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x19 != 0) goto B66;
        if (w10 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B80;

    B67:
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x19 != 0) goto B79;
        if (w10 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B29;

    B73:
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x19 != 0) goto B79;
        if (w10 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B29:
        UnresolvedCall();

    B79:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B80:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B49:
        UnresolvedCall();
    }

    public static bool HasPairStory(int eventId)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B17;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B17;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterPairStoryEpisodesByEventStoryId(/* … */);
        if (x0 == 0) goto B17;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x19 != 0) goto B16;
        if (w10 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static bool HasSideStory(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        StoryViewUtility.GetSideStoryList(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool HasSkippedPairEpisode(int eventStoryId)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        StoryViewUtility.GetPairStoryEpisodesForCount(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        StoryViewUtility.GetPairStoryEpisodesForCount(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);
    }

    public static bool HasUnreadArchivePairEpisode()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterEventStories(/* … */);
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B7;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B8;
        goto B22;

    B7:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B8:
        goto B12;

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B11:
        // cmp w25, w8
        if (ArmCondition.GE) goto B22;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B11;
        // cmp x20, x8
        if (ArmCondition.LT) goto B11;
        StoryViewUtility.GetPairStoryEpisodesForCount(/* … */);
        if (w8 == 0) goto B19;
        if (x22 != 0) goto B10;
        goto B20;

    B19:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B20:
        if (w9 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B22:

    B23:
        return Result();

    B24:
        goto B23;

    B25:
        UnresolvedCall();
    }

    public static bool HasUnreadPairEpisode(int eventStoryId, bool isArchive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        StoryViewUtility.GetPairStoryEpisodesForCount(/* … */);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B43;

    B9:
        CallIndirect(x9);
        if (x0 == 0) goto B43;

    B10:
        goto B12;

    B11:
        if (x20 == 0) goto B43;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x21 == 0) goto B44;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B45;
        if (x0 == 0) goto B46;
        UserDataManager.GetUserPairEpisodeStatus(/* … */);
        if (x0 == 0) goto B11;
        _ = UserPairEpisodeStatus.Status;
        // cmp w0, #0
        // cmp w0, #3
        if (ArmCondition.EQ) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x21 != 0) goto B34;
        goto B41;

    B33:
        if (x21 == 0) goto B41;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);

    B41:
        if (x19 != 0) goto B49;
        return Result();

    B43:
        UnresolvedCall();
        goto B47;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B34;
        goto B41;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsEventStoryComplete(int eventId)
    {
        // Generated implementations: 2, 288 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterEventStoryEpisodesByEventStoryId(/* … */);
        if (w8 == 0) goto B15;
        if (x1 == 0) goto B16;

    B21:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;

    B22:
        StoryViewUtility.GetPairStoryEpisodesForCount(/* … */);
        if (w8 == 0) goto B26;
        if (x1 != 0) goto B29;
        goto B27;

    B15:
        UnresolvedCall();
        if (x1 != 0) goto B21;

    B16:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B22;

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B29;

    B27:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    public static bool IsUnitStoryComplete(string unit, int storyId)
    {
        // Generated implementations: 2, 180 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B17;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if (x1 != 0) goto B22;
        goto B20;

    B19:
        UnresolvedCall();
        if (x1 != 0) goto B22;

    B20:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
