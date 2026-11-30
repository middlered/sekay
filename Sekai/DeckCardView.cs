// Sekai.DeckCardView
namespace Sekai;

class DeckCardView
{
    public DeckCardView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickCostumeSelect(MasterGameCharacter masterGameCharacter, CostumePartType partType, bool isMVOnlyDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerLiveCostumeSelect.BootData>(/* … */);
        if (x23 == 0) goto B19;
        if (x19 == 0) goto B19;
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (w20 == 0) goto B8;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(/* … */);
        goto B13;

    B8:
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        if (x0 == 0) goto B19;
        _ = UserCharacterCostume3D.UnitType;

    B13:
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B19:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 != 0) goto B8;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;

    B8:
        TailCall(UnityEngine.GameObject.SetActive);
    }

    public void SetActiveAttribute(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveAttribute);

    B2:
        UnresolvedCall();
    }

    public void SetActiveCostume(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveCostume);

    B2:
        UnresolvedCall();
    }

    public void SetActiveFrame(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveFrame);

    B10:
        UnresolvedCall();
    }

    public void SetActiveFrameMask(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActiveLv(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveParamText);

    B2:
        UnresolvedCall();
    }

    public void SetActiveMasterLv(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveMasterLv);

    B2:
        UnresolvedCall();
    }

    public void SetActiveRarity(bool active)
    {
        if (x0 == 0) goto B7;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (w20 == 0) goto B6;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsCardInfoView.RefreshRarity);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetActiveSelectFrame(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveFrame);

    B2:
        UnresolvedCall();
    }

    public void SetDisplayThumbnailType(bool isCostume)
    {
        if (x0 == 0) goto B5;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x0 == 0) goto B5;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        if (x0 == 0) goto B5;
        CardViewDataBase.ExistsCard(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveCostume);

    B5:
        UnresolvedCall();
    }

    public override void Setup(CardDeckCutOutViewDataBase data, Action<CardDeckCutOutViewDataBase> onClick, Action<CardDeckCutOutViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        DeckCardViewBase.SetView(/* … */);
        if (x0 == 0) goto B25;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B16;
        DeckCardView.SetupCardImage(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.Refresh(/* … */);
        DeckCardView.UpdateLvDisplay(/* … */);
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.RefreshRarity(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B20:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCardImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x20 == 0) goto B20;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B20;
        if (x21 == 0) goto B11;
        if (w9 == 0) goto B15;

    B11:
        // cmp w8, #0
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        goto B18;

    B14:
        return;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);

    B18:
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        if (x19 == 0) goto B20;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B20:
        UnresolvedCall();
    }

    public void SetupCostumeInfo(bool isMVOnlyDeck)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallConstructor<DeckCostumeCell.CellData>(/* … */);
        if (w8 == 0) goto B10;
        if (x22 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        if (x21 != 0) goto B11;
        goto B14;

    B10:
        if (x21 == 0) goto B14;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsCardInfoView.SetThumbnails);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void UpdateLvDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B13;
        System.Text.StringBuilder.Append(/* … */);
        // cmp w21, #9
        if (ArmCondition.GT) goto B9;
        System.Text.StringBuilder.Append(/* … */);

    B9:
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B13;
        UIPartsCardInfoView.RefreshParamText(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveParamText);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public GameObject get_DeckObject()
    {
        return Result();
    }

    public bool get_IgnoreUserCardOnInitializeImage()
    {
        return Result();
    }

    public void set_IgnoreUserCardOnInitializeImage(bool value)
    {
        return;
    }

}
