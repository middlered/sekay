// Sekai.UIPartsWorldBloomEventTopGroupViewModel
namespace Sekai;

class UIPartsWorldBloomEventTopGroupViewModel
{
    public UIPartsWorldBloomEventTopGroupViewModel(long totalRank, bool isTotalRankingAggregate, UserWorldBloomRanking[] userWorldBloomChapterRankings, DateTime screenEnterAt, DateTime totalRankingAggregateAt, DateTime totalRankingRankingAnnounceAt, UserRankingStatus totalUserRankingStatus)
    {
        // Generated implementations: 2, 80 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        EventUtility.GetMasterEventStandbyScreenDisplayInSession(/* … */);
        if (x27 == 0) goto B28;
        UnresolvedCall();
        WorldBloomChapterUtility.CollectOpenWorldBloomMasters(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B31:
        UIPartsWorldBloomEventTopGroupViewModel.CreateDetailPanelViewDataByChapter(/* … */);
        UnresolvedCall();
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x0 == 0) goto B8;
        goto B32;

    B8:

    B32:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UIPartsWorldBloomEventTopGroupViewModel.CreateChapterCellViewDataList(/* … */);
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B28;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B35;
        goto B28;

    B34:
        WorldBloomChapterUtility.GetWorldBloomUnitType(/* … */);
        goto B38;

    B16:
        CallIndirect(x8);
        if (x0 == 0) goto B28;

    B35:
        if (x23 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B28;
        // cmp x19, #0
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B38:
        if (w8 == 0) goto B40;
        if (x1 != 0) goto B42;
        goto B24;

    B40:
        UnresolvedCall();
        if (x1 != 0) goto B42;

    B24:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        UIPartsWorldBloomEventTopGroupViewModel.GetChapterCountType(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    private UIPartsWorldBloomChapterCell.ViewData[] CreateChapterCellViewDataList(Nullable<int> holdingChapterNo, MasterWorldBloom[] worldBloomChapterMasters)
    {
        // Generated implementations: 1, 560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private UIPartsChapterDetailPanel.ViewData[] CreateDetailPanelViewDataByChapter(MasterWorldBloom[] worldBloomChapterMasters, UserWorldBloomRanking[] userWorldBloomChapterRankings, DateTime screenEnterAt)
    {
        // Generated implementations: 2, 1100 bytes total.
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
        if (x20 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (w8 == 0) goto B9;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterEvent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private UIPartsWorldBloomEventTopGroupViewModel.ChapterCountType GetChapterCountType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.LO) goto B4;
        goto B13;

    B12:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.LO) goto B4;

    B13:
        if (x19 == 0) goto B32;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B32:
        UnresolvedCall();
    }

    private string GetSDCharacterSpriteName(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.GetSDCharacterSpriteName(/* … */);
        // cmp w19, #0x15
        if (ArmCondition.NE) goto B4;
        TailCall(System.String.Concat);

    B4:
        return Result();
    }

    public IReadOnlyList<UIPartsWorldBloomChapterCell.ViewData> get_ChapterCellViewDataList()
    {
        return Result();
    }

    public UIPartsWorldBloomEventTopGroupViewModel.ChapterCountType get_ChapterCount()
    {
        return Result();
    }

    public IReadOnlyList<UIPartsChapterDetailPanel.ViewData> get_ChapterDetailViewDataList()
    {
        return Result();
    }

    public bool get_IsFinale()
    {
        return Result();
    }

    public bool get_IsTotalRankingAggregate()
    {
        return Result();
    }

    public DateTime get_ScreenEnterAt()
    {
        return Result();
    }

    public long get_TotalRank()
    {
        return Result();
    }

    public DateTime get_TotalRankingAggregateAt()
    {
        return Result();
    }

    public DateTime get_TotalRankingRankingAnnounceAt()
    {
        return Result();
    }

    public UserRankingStatus get_TotalUserRankingStatus()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

}
