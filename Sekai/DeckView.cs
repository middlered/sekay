// Sekai.DeckView
namespace Sekai;

class DeckView
{
    public DeckView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public DeckCardView[] GetDeckCardViews()
    {
        return Result();
    }

    private void OnClickOpenBondRankDialogButton(DeckView.DeckData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        BondExpDialog.CreateBondExpDialogViewData(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.BondExpDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickTotalPowerInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.TotalPowerDetailDialog.Initialize);

    B8:
        UnresolvedCall();
    }

    public void SetCardViews()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    private void SetDisplayThumbnailsType(bool dispCostumeInfo)
    {
        if (w1 == 0) goto B6;
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B12;
        DeckCardView.SetupCostumeInfo(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B4;

    B6:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B12;
        DeckCardView.SetDisplayThumbnailType(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetName(DeckView.DeckData data)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void SetTotalPowerData(TotalPowerDataModel totalPowerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (x0 == 0) goto B11;

    B4:
        if (x19 == 0) goto B12;
        TailCall(Sekai.TotalPowerDataModel.UpdateTotalPower);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x19 == 0) goto B12;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x21 == 0) goto B12;
        DeckTotalPowerView.Setup(/* … */);
        if (x0 != 0) goto B4;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(DeckView.DeckData data, Action<CardDeckCutOutViewDataBase> onClick, Action<CardDeckCutOutViewDataBase> onLongPress, bool isAvailableCostumeSelection = false, bool isSelfData = true, bool isMusicVideo = false, bool isMVOnlyDeck = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B89;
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

    B89:
        if ((w21 & (1UL << 0)) == 0) goto B19;
        if (x20 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B39;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B23;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B39;
        UnresolvedCall();
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B88;

    B11:
        if (w8 == 0) goto B87;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B88;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B87;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        goto B86;

    B19:
        if (x20 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B39;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;

    B23:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B25:
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x8 != 0) goto B29;
        goto B39;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B28:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x8 == 0) goto B39;

    B29:

    B90:
        // cmp x22, x9
        if (ArmCondition.GE) goto B34;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x8 != 0) goto B90;
        goto B39;

    B34:
        if (w25 == 0) goto B92;

    B91:
        // cmp x22, x9
        if (ArmCondition.GE) goto B92;
        if (x0 == 0) goto B39;
        CardViewDataBase.SetupUserCardData(/* … */);
        if (x8 != 0) goto B91;

    B39:
        UnresolvedCall();

    B92:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x8 == 0) goto B39;
        goto B95;

    B94:
        System.Enum.ToString(/* … */);
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B39;

    B95:
        // cmp w22, w9
        if (ArmCondition.GE) goto B74;
        if (x9 == 0) goto B39;
        // cmp w22, w10
        if (ArmCondition.HS) goto B87;
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x8 == 0) goto B39;
        // cmp w22, w9
        if (ArmCondition.HS) goto B87;
        if (x0 == 0) goto B39;
        DeckCardViewBase.UpdateLeaderDisplay(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x8 == 0) goto B39;
        // cmp w22, w9
        if (ArmCondition.HS) goto B87;
        if (x0 == 0) goto B39;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B44;
        if (x25 == 0) goto B39;
        if (x8 == 0) goto B39;
        // cmp w22, w9
        if (ArmCondition.HS) goto B87;
        if (x27 == 0) goto B39;
        if (w8 == 0) goto B63;
        if (w8 != 0) goto B44;

    B63:
        if (x8 == 0) goto B39;
        // cmp w22, w9
        if (ArmCondition.HS) goto B87;
        if (x8 == 0) goto B39;
        MVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        // cmp w22, w9
        if (ArmCondition.HS) goto B87;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        UserDataManager.GetCharacterCostume3D(/* … */);
        if (x0 == 0) goto B39;
        _ = UserCharacterCostume3D.UnitType;
        if ((w8 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();
        goto B94;

    B74:
        DeckView.DeckData.GetTotalPower(/* … */);
        DeckView.DeckData.GetAreaItemPower(/* … */);
        DeckView.DeckData.GetCharacterRankBonusPower(/* … */);
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        HonorUtility.GetTotalPowerBuff(/* … */);
        DeckView.DeckData.GetGateBonusPower(/* … */);
        DeckView.DeckData.GetFixtureBonusPower(/* … */);
        DeckView.SetDisplayThumbnailsType(/* … */);
        if (x23 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B108;

    B106:
        if (x22 == 0) goto B39;
        if (x0 == 0) goto B39;
        UIPartsCardInfoView.SetActiveAttribute(/* … */);
        DeckCardView.SetActiveFrame(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B106;

    B108:
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B87;
        if (x8 == 0) goto B39;
        // cmp w8, #0
        DeckView.SetupOpenBondRankDialogButton(/* … */);
        if (x0 == 0) goto B39;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        if (w8 == 0) goto B115;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B80;
        goto B118;

    B115:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B118;

    B80:
        if (x0 == 0) goto B39;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x20 == 0) goto B39;
        DeckTotalPowerView.Setup(/* … */);

    B118:
        if (x0 == 0) goto B39;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerDetailDialog.ViewData>(/* … */);
        UnresolvedCall();

    B86:
        return;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupCostumeInfo()
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        DeckCardView.SetupCostumeInfo(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetupOpenBondRankDialogButton(bool isActive, bool isEnabled, DeckView.DeckData data)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetupTotalPowerData(TotalPowerDataModel totalPowerData)
    {
        UnresolvedCall();
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        TailCall(Unresolved);
    }

    private void ShowCardAttribute(bool showsCardAttribute)
    {
        if (x21 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        UIPartsCardInfoView.SetActiveAttribute(/* … */);
        DeckCardView.SetActiveFrame(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public DeckView.DeckData get_CurrentData()
    {
        return Result();
    }

    public DeckCardView get_MvDeckCardView()
    {
        if (x8 == 0) goto B8;
        // cmp w9, #6
        if (ArmCondition.GE) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void set_EnableTouch(bool value)
    {
        if (x8 == 0) goto B13;
        goto B4;

    B3:
        if (x8 == 0) goto B13;

    B4:
        // cmp w23, w9
        if (ArmCondition.GE) goto B14;
        if (x26 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B15;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B15:
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B3;

    B14:
        return;

    B13:
        UnresolvedCall();
    }

}
