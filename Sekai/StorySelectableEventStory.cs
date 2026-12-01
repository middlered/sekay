// Sekai.StorySelectableEventStory
namespace Sekai;

class StorySelectableEventStory
{
    private StorySelectableEventStory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.StorySelectableBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public StorySelectableEventStory(MasterEvent masterEvent, ScreenLayerEventStorySelect.Mode storyMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<StorySelectableBase<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        goto B31;

    B12:
        UnresolvedCall();
        goto B31;

    B13:
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override List<StorySelectCell.ViewData> CreateStoryList()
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B65;
        if (x21 == 0) goto B58;
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B105;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B105;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B105:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B106;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B106:
        UnresolvedCall();
        goto B107;

    B17:

    B107:
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        goto B21;

    B20:
        if (x22 == 0) goto B59;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x22 == 0) goto B60;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B61;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w24, #1
        if (ArmCondition.NE) goto B41;
        if (x0 == 0) goto B62;
        UserDataManager.GetArchiveEventEpisodeStatusByEpisodeId(/* … */);
        goto B43;

    B41:
        if (x0 == 0) goto B62;
        UserDataManager.GetUserEventEpisodeStatus(/* … */);

    B43:
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<StorySelectCell.ViewData>(/* … */);
        if (x23 == 0) goto B63;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B64;
        UnresolvedCall();
        goto B20;

    B49:
        if (x21 == 0) goto B57;

    B50:
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);

    B57:
        if (x20 != 0) goto B67;

    B58:
        return Result();

    B59:
        UnresolvedCall();
        goto B103;

    B60:
        UnresolvedCall();
        goto B103;

    B61:
        UnresolvedCall();
        goto B103;

    B62:
        UnresolvedCall();
        goto B103;

    B63:
        UnresolvedCall();
        goto B103;

    B64:
        UnresolvedCall();
        goto B103;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        goto B103;

    B67:
        UnresolvedCall();
        goto B103;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        goto B97;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w20, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B50;
        goto B57;

    B96:
        UnresolvedCall();

    B97:
        // cmp w20, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        CP.LogUtility.LogException(/* … */);
        goto B58;

    B102:
        UnresolvedCall();
        UnresolvedCall();

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetAssetBundles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IUserEpisodeStatus GetEpisodeStatusByMode(int episodeId, ScreenLayerEventStorySelect.Mode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UserDataManager.GetArchiveEventEpisodeStatusByEpisodeId);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UserDataManager.GetUserEventEpisodeStatus);

    B7:
        UnresolvedCall();
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        UnresolvedCall();
    }

    public override string get_BackgroundImageBundleName()
    {
        return Result();
    }

    public bool get_IsValid()
    {
        return Result();
    }

    public override ScreenLayerStorySelect.StorySelectType get_StorySelectType()
    {
        return Result();
    }

    public override string get_TitleImageBundleName()
    {
        return Result();
    }

    protected void set_IsValid(bool value)
    {
        return;
    }

}
