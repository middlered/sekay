// Sekai.StorySelectEventCell
namespace Sekai;

class StorySelectEventCell
{
    public StorySelectEventCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    protected override void SetEpisodeNoLabel(StorySelectCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        if (x20 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x21 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B45;
        // cmp x10, x9
        if (ArmCondition.NE) goto B45;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B28;

    B44:
        if (x21 == 0) goto B10;

    B45:
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B49;

    B10:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B48;

    B18:

    B48:
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B4:
        return;

    B49:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B10;
        WorldBloomPairUtility.GetPairName(/* … */);
        if (x20 == 0) goto B31;
        goto B29;

    B27:

    B28:
        CallIndirect(x8);
        WorldBloomChapterUtility.GetChapterEpisodeTitle(/* … */);
        if (x0 == 0) goto B31;

    B29:
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B31:
        UnresolvedCall();
    }

    public override void Setup(StorySelectCell.ViewData viewData, TweenRotation newIconMaster)
    {
        // Generated implementations: 1, 508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        StorySelectEventCell.SetupAsVirtualLiveCell(/* … */);
        goto B9;

    B21:
        StorySelectEventCell.SetupAsEventStoryCell(/* … */);

    B9:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w0, #1
        if (ArmCondition.LT) goto B16;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        ColorUtility.GetCharacterColor(/* … */);
        if (x20 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B16:
        if (x20 == 0) goto B18;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B18:
        UnresolvedCall();
    }

    private void SetupAsEventStoryCell(TweenRotation newIconMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B59;
        if (x21 == 0) goto B59;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B11;
        goto B59;

    B10:
        CallIndirect(x8);
        if (x20 == 0) goto B59;

    B11:
        CallIndirect(x9);
        if (x8 == 0) goto B59;
        // cmp w9, #5
        // ccmp w9, #2, #4, ne
        if (ArmCondition.NE) goto B62;
        if (x22 == 0) goto B59;
        if (x9 == 0) goto B27;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B16;
        goto B27;

    B62:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        AssetBundleNames.GetStoryEpisodeImageName(/* … */);
        if (x8 == 0) goto B59;
        if (x22 == 0) goto B59;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B30;
        goto B59;

    B29:
        CallIndirect(x8);
        if (x20 == 0) goto B59;

    B30:
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B59;
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w8, #2
        if (ArmCondition.LO) goto B49;

    B37:
        if (w0 == 0) goto B52;
        // cmp w0, #3
        if (ArmCondition.NE) goto B56;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B59;
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B58;

    B48:
        CallIndirect(x8);
        // cmp w8, #2
        if (ArmCondition.HS) goto B37;

    B49:
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        goto B55;

    B52:
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;

    B55:
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.StorySelectCell.SetActiveSkipRibbon);

    B56:
        return;

    B57:

    B58:
        CallIndirect(x8);
        TailCall(Sekai.StorySelectCell.SetActiveSkipRibbon);

    B59:
        UnresolvedCall();
    }

    private void SetupAsVirtualLiveCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetVirtualLiveBannerBundleName(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

}
