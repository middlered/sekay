// Sekai.UIPartsWorldBloomEventTopGroupViewModel
namespace Sekai;

class UIPartsWorldBloomEventTopGroupViewModel
{
    public UIPartsWorldBloomEventTopGroupViewModel(long totalRank, bool isTotalRankingAggregate, UserWorldBloomRanking[] userWorldBloomChapterRankings, DateTime screenEnterAt, DateTime totalRankingAggregateAt, DateTime totalRankingRankingAnnounceAt, UserRankingStatus totalUserRankingStatus)
    {
        // Generated implementations: 2, 84 bytes total.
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
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        UIPartsWorldBloomEventTopGroupViewModel.CreateDetailPanelViewDataByChapter(/* … */);
        UnresolvedCall();
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x0 == 0) goto B8;
        goto B9;

    B8:

    B9:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UIPartsWorldBloomEventTopGroupViewModel.CreateChapterCellViewDataList(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B28;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B17;
        goto B28;

    B16:
        CallIndirect(x8);
        if (x0 == 0) goto B28;

    B17:
        if (x22 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B28;
        if (x21 == 0) goto B28;
        // cmp w8, #5
        if (w8 == 0) goto B23;
        if (x20 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    private UIPartsWorldBloomChapterCell.ViewData[] CreateChapterCellViewDataList(Nullable<int> holdingChapterNo, MasterWorldBloom[] worldBloomChapterMasters)
    {
        // Generated implementations: 1, 572 bytes total.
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
        // Generated implementations: 2, 1104 bytes total.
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

    public bool get_IsWideView()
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
