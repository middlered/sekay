// Sekai.UIPartsCardSmallStill
namespace Sekai;

class UIPartsCardSmallStill
{
    public UIPartsCardSmallStill()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    public void Unload()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B5:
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

}
