// Sekai.UIPartsCardSmallStill
namespace Sekai;

class UIPartsCardSmallStill
{
    public UIPartsCardSmallStill()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideThumbnail()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void PreloadSwitchTarget(CardViewDataBase viewData, bool beforeSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        _ = CardViewDataBase.CanSwitchIllust;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMemberSmallName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        UIPartsCardSmallStill.ReleasePreload(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        // cmp w19, #0
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void ReleasePreload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.DisposeImmediate(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void SetActiveAttribute(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveAttribute);

    B5:
        UnresolvedCall();
    }

    public void SetActiveFrame(bool active)
    {
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (x0 == 0) goto B9;
        TailCall(Sekai.CardFrameView.SetActiveFrame);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetActiveMasterLv(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveMasterLv);

    B5:
        UnresolvedCall();
    }

    public void SetActiveRarity(bool active, CardRarityType rarity, bool isSpecialTrainig)
    {
        if (x0 == 0) goto B5;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (w22 == 0) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.RefreshRarity);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(AnotherUserCard leaderCardData, bool beforeSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B10;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMemberSmallName(/* … */);
        if (x23 == 0) goto B10;
        // cmp w21, #0
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UIPartsCardInfoView.Refresh(/* … */);
        TailCall(Sekai.UIPartsCardSmallStill.UpdateMasterLevel);

    B10:
        UnresolvedCall();
    }

    public void Setup(CardViewDataBase viewData)
    {
        if (x1 == 0) goto B2;
        _ = CardViewDataBase.ShouldShowAfterTrainingView;
        TailCall(Sekai.UIPartsCardSmallStill.Setup);

    B2:
        UnresolvedCall();
    }

    public void Setup(CardViewDataBase viewData, bool beforeSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberSmallName(/* … */);
        if (x22 == 0) goto B9;
        // cmp w21, #0
        CallIndirect(x9);
        UIPartsCardSmallStill.PreloadSwitchTarget(/* … */);
        if (x0 == 0) goto B9;
        UIPartsCardInfoView.Refresh(/* … */);
        TailCall(Sekai.UIPartsCardSmallStill.UpdateMasterLevel);

    B9:
        UnresolvedCall();
    }

    public void Setup(UserCard leaderCardData, bool beforeSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B10;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMemberSmallName(/* … */);
        if (x23 == 0) goto B10;
        // cmp w21, #0
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UIPartsCardInfoView.Refresh(/* … */);
        TailCall(Sekai.UIPartsCardSmallStill.UpdateMasterLevel);

    B10:
        UnresolvedCall();
    }

    public void ShowThumbnail()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Unload()
    {
        if (x0 == 0) goto B8;
        UIPartsThumbnail.Unload(/* … */);
        TailCall(Sekai.UIPartsCardSmallStill.ReleasePreload);

    B8:
        UnresolvedCall();
    }

    public void UpdateMasterLevel(CardViewDataBase viewData)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.UIPartsCardSmallStill.UpdateMasterLevel);

    B5:
        UnresolvedCall();
    }

    public void UpdateMasterLevel(int masterRank)
    {
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsMasterLevel.Setup);

    B9:
        UnresolvedCall();
    }

    public bool get_IsThumbnailLoading()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B17;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x0 == 0) goto B18;
        _ = UIPartsThumbnail.LoadStatus;
        // cmp w0, #5
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        goto B6;

    B18:
        UnresolvedCall();
    }

    public CustomRawImage get_ThumbnailImage()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
