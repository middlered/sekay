// Sekai.CrystalShop.LiveMissionPathCell
namespace Sekai.CrystalShop;

class LiveMissionPathCell
{
    public LiveMissionPathCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void CharacterSetup(int characterId, UnitType unitType)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void Destroy()
    {
        // Async MoveNext: 824 bytes, 47 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void HideModelTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIParts3DViewerBase.HideModelTexture);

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

    private void OnChangeButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        if (x0 == 0) goto B24;
        ScreenLayerNetworkIndicator.ShowCover(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x12 == 0) goto B24;
        goto B17;

    B13:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x12 == 0) goto B24;

    B17:
        CrystalShop.LiveMissionPathCell.CharacterSetup(/* … */);
        if (x0 != 0) goto B20;
        goto B24;

    B19:
        CrystalShop.LiveMissionPathCell.CharacterSetup(/* … */);
        if (x0 == 0) goto B24;

    B20:
        UIParts3DCharacterViewer.SetupCurrentEquipCostume(/* … */);
        ScreenLayerNetworkIndicator.HideCover(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        TailCall(Sekai.ScreenManager.ReleaseNetworkIndicatorScreen);

    B24:
        UnresolvedCall();
    }

    private void OnClickDetailButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public UniTask Setup(LiveMissionPassItemDataSettings data, Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton)
    {
        // Async MoveNext: 3004 bytes, 204 blocks, 64 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetCostumeThumbnailName x2
        // Async call: Sekai.CrystalShop.LiveMissionPathCell.CharacterSetup x1
        // Async call: Sekai.CrystalShop.LiveMissionPathCell.SetupButtons x1
        // Async call: Sekai.CrystalShop.ShopBaseCell.LoadAsset x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.LiveMissionPassItemDataSettings.get_IsReleasedMysekaiMissionPass x2
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItem x1
        // Async call: Sekai.PaletteUtility.GetColorCode x1
        // Async call: Sekai.SetPurchaseView.Initialize x1
        // Async call: Sekai.SetPurchaseView.SetActive x1
        // Async call: Sekai.UI.UITextureLoader.Load x2
        // Async call: Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume x1
        // Async call: Sekai.UIParts3DViewerBase.Initialize x1
        // Async call: Sekai.UIParts3DViewerBase.ShowModelTexture x1
        // Async call: Sekai.UIParts3DViewerBase.set_VisibleShadow x1
        // Async call: Sekai.UIPartsBalloon.set_Enable x2
        // Async call: Sekai.UIPartsBalloon.set_MessageText x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 4, 3196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupAlreadyPurchasedView(LiveMissionPassItemDataSettings data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x0 == 0) goto B29;

    B6:
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B29;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B10:
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (x0 == 0) goto B29;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B29;
        UIPartsDiscountableBuyButton.Initialize(/* … */);
        if (x0 == 0) goto B29;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        if (x0 == 0) goto B29;
        TailCall(Sekai.UIPartsDiscountableBuyButton.SetEnable);

    B21:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B23:
        if (w8 == 0) goto B32;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B6;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;
    }

    private void SetupButtons(Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton, LiveMissionPassItemDataSettings data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w3, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w3, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w3, #1
        if (ArmCondition.NE) goto B8;

    B6:
        CrystalShop.LiveMissionPathCell.SetupAlreadyPurchasedView(/* … */);
        goto B9;

    B7:
        CrystalShop.LiveMissionPathCell.SetupDiscountView(/* … */);
        goto B9;

    B8:
        CrystalShop.LiveMissionPathCell.SetupNormalView(/* … */);

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        UnresolvedCall();
    }

    private void SetupDiscountView(LiveMissionPassItemDataSettings data, Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton, UserLiveMissionModel.LiveMissionPurchaseStatusDefine purchaseStatus)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B15;
        UIPartsDiscountableBuyButton.Initialize(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        TailCall(Sekai.CrystalShop.LiveMissionPathCell.SetupProductStatus);

    B15:
        UnresolvedCall();
    }

    private void SetupNormalView(LiveMissionPassItemDataSettings data, Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton, UserLiveMissionModel.LiveMissionPurchaseStatusDefine purchaseStatus)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B8;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void SetupProductStatus(UserLiveMissionModel.LiveMissionPurchaseStatusDefine purchaseStatus, BillingProductStatusEnum productStatus)
    {
        // cmp w8, #1
        if (ArmCondition.HI) goto B4;
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B7;
        goto B10;

    B4:
        if (x0 == 0) goto B10;
        // cmp w1, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B10;

    B7:
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B10:
        UnresolvedCall();
    }

}
