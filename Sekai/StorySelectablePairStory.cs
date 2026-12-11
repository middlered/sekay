// Sekai.StorySelectablePairStory
namespace Sekai;

class StorySelectablePairStory
{
    public StorySelectablePairStory(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<StorySelectableBase<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        UnresolvedCall();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public override List<StorySelectCell.ViewData> CreateStoryList()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterPairStoryEpisodesByEventStoryId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        if (x21 == 0) goto B55;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        goto B16;

    B15:
        if (x21 == 0) goto B48;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B49;
        if (x0 == 0) goto B51;
        UserDataManager.GetUserPairEpisodeStatus(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<StorySelectCell.ViewData>(/* … */);
        if (x21 == 0) goto B52;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B53;
        UnresolvedCall();
        goto B15;

    B38:
        if (x21 == 0) goto B46;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x20 != 0) goto B56;

    B47:
        return Result();

    B48:
        UnresolvedCall();
        goto B54;

    B49:
        UnresolvedCall();
        goto B54;

    B50:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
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
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B39;
        goto B46;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Unload()
    {
        return;
    }

    public override string get_BackgroundImageBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private void set_IsValid(bool value)
    {
        return;
    }

}
