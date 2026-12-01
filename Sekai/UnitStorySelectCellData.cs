// Sekai.UnitStorySelectCellData
namespace Sekai;

class UnitStorySelectCellData
{
    public UnitStorySelectCellData(MasterUnitStoryChapter unitStoryChapter, MasterUnitStoryEpisodeGroup unitStoryEpisodeGroup, Action onDecideCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B6;
        _ = MasterUnitStoryEpisodeGroup.IsKeyStory;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        return Result();

    B6:
        UnresolvedCall();
    }

    protected override bool EqualsProcess(IStorySelectCellData other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B5:
        return Result();

    B6:
        // cmp x10, x9
        if (ArmCondition.EQ) goto B8;

    B7:
        return Result();

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B15;
        goto B25;

    B14:
        CallIndirect(x8);
        if (x21 == 0) goto B25;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B5;
        goto B22;

    B21:
        CallIndirect(x8);
        if (w0 == 0) goto B5;

    B22:
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        // cmp w8, w9
        return Result();

    B25:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        return Result();

    B3:
        UnresolvedCall();
    }

    public override UniTask<List<EpisodeCharacterCell.ViewData>> GetScenarioCharacters()
    {
        // Async MoveNext: 844 bytes, 34 blocks, 10 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetEventStoryScenarioName x1
        // Async call: Sekai.ScenarioUtility.GetScenarioCharacters x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 936 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override IEnumerable<IMasterStoryEpisode> GetStoryEpisodes()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MasterUnitStoryChapter.GetEpisodeListByGroupId);

    B3:
        UnresolvedCall();
    }

    public override bool IsFiltered(UnitType unitType)
    {
        if (w1 == 0) goto B10;
        // cmp w1, #7
        if (ArmCondition.NE) goto B11;
        return Result();

    B10:
        return Result();

    B11:
        // cmp w8, w1
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        if (x0 == 0) goto B6;
        _ = MasterUnitStoryEpisodeGroup.EpisodeCategoryToUnitType;
        // cmp w0, w19
        return Result();

    B6:
        UnresolvedCall();
    }

    public override string get_BackgroundBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetStoryBackgroundName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetStoryBackgroundName);

    B6:
        UnresolvedCall();
    }

    public override string get_BackgroundFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public override string get_BannerAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetUnitStoryScreenImageName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetUnitStoryScreenImageName);

    B6:
        UnresolvedCall();
    }

    public override string get_BannerFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public override string get_BgmBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetUnitStoryBGMAssetBundleName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetUnitStoryBGMAssetBundleName);

    B6:
        UnresolvedCall();
    }

    public override string get_BgmName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.AssetBundleNames.GetUnitStoryBGMName);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetUnitStoryBGMName);
    }

    public override string get_CharaAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetStoryTitleImageName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetStoryTitleImageName);

    B6:
        UnresolvedCall();
    }

    public override string get_CharaFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public override string get_LogoAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetUnitStoryScreenImageName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetUnitStoryScreenImageName);

    B6:
        UnresolvedCall();
    }

    public override string get_LogoFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public override bool get_NeedsCheckUnread()
    {
        return Result();
    }

    public override int get_StoryId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public override string get_Summary()
    {
        if (x8 == 0) goto B5;
        TailCall(CP.Extensions.StringExtensions.ChangeNonBreakingSpace);

    B5:
        UnresolvedCall();
    }

    public MasterUnitStoryChapter get_UnitStoryChapter()
    {
        return Result();
    }

    public MasterUnitStoryEpisodeGroup get_UnitStoryEpisodeGroup()
    {
        return Result();
    }

}
