// Sekai.EventStorySelectCellData
namespace Sekai;

class EventStorySelectCellData
{
    public EventStorySelectCellData(MasterEventStory masterEventStory, bool showsInHolding, Action onDecideCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterEvent(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterEventStoryUnitByStoryId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B13;
        _ = MasterEventStoryUnit.IsMainRelation;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = MasterEventStoryUnit.UnitType;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public override UniTask<List<EpisodeCharacterCell.ViewData>> GetScenarioCharacters()
    {
        // Async MoveNext: 944 bytes, 41 blocks, 13 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetEventStoryScenarioName x1
        // Async call: Sekai.ScenarioUtility.GetScenarioCharacters x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1036 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x0 == 0) goto B6;
        TailCall(System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public override bool IsFiltered(UnitType unitType)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        // cmp w20, #7
        if (ArmCondition.EQ) goto B15;
        if (w20 != 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        MasterDataManager.GetMasterEventStoryUnitByStoryId(/* … */);
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B22;
        goto B19;

    B15:
        return Result();

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterEventStoryIdsByUnit(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
    }

    public override string get_BackgroundBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetEventStoryScreenImageName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetEventStoryScreenImageName);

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
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B13;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B5;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 == 0) goto B16;

    B14:
        TailCall(Sekai.AssetBundleNames.GetEventStoryScreenImageName);

    B15:
        CallIndirect(x8);
        if (w9 != 0) goto B14;

    B16:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetEventStoryScreenImageName);

    B12:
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
        if (x8 == 0) goto B5;
        TailCall(Sekai.EventUtility.ConvertEventSoundBundleName);

    B5:
        UnresolvedCall();
    }

    public override string get_BgmName()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.EventUtility.ConvertEventSoundName);

    B5:
        UnresolvedCall();
    }

    public override string get_CharaAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetEventStoryScreenImageName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetEventStoryScreenImageName);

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
        TailCall(Sekai.AssetBundleNames.GetEventLogoBundleName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetEventLogoBundleName);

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

    public MasterEvent get_MasterEvent()
    {
        return Result();
    }

    public override bool get_NeedsCheckUnread()
    {
        return Result();
    }

    public override int get_StoryId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public override string get_Summary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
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
        TailCall(CP.Extensions.StringExtensions.ChangeNonBreakingSpace);

    B10:
        UnresolvedCall();
    }

}
