// Sekai.UIPartsItemThumbnail
namespace Sekai;

class UIPartsItemThumbnail
{
    public UIPartsItemThumbnail()
    {
        TailCall(Sekai.UIPartsThumbnail..ctor);
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void DisableTap()
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void EnableTap()
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    protected void OnLongPress()
    {
        TailCall(Sekai.UIPartsItemThumbnail.OpenDetailDialog);
    }

    private void OpenDetailDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UserResource.ResourceType;
        // cmp w0, #0x27
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #0x25
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #8
        if (ArmCondition.NE) goto B14;

    B6:
        TailCall(Sekai.UIPartsItemThumbnail.OpenFixtureDescriptionDialog);

    B7:
        if (x8 == 0) goto B15;
        TailCall(Sekai.UIPartsItemThumbnail.OpenResourceBoxDetailDialog);

    B9:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        TailCall(Sekai.ScreenManager.AddScreen);

    B14:
        TailCall(Sekai.UIPartsItemThumbnail.OpenItemDetailDialog);

    B15:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();
    }

    private void OpenFixtureDescriptionDialog()
    {
        // Generated implementations: 1, 156 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterFixture(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B49;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B10:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B51;

    B12:
        _ = Mysekai.UIPartsFixtureThumbnail.CardId;
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B14:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if ((w28 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) == 0) goto B20;

    B52:
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B19:
        _ = Mysekai.UIPartsFixtureThumbnail.IsSpecialTraining;
        if ((w9 & (1UL << 0)) != 0) goto B52;

    B20:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B49;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(/* … */);
        if (x0 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel>(/* … */);
        if (w22 == 0) goto B56;

    B26:
        // cmp w8, #7
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterCard(/* … */);
        if (x25 == 0) goto B49;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterCardMysekaiCanvasBonus(/* … */);
        if (x0 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 != 0) goto B59;
        goto B49;

    B35:
        if (w22 != 0) goto B26;

    B56:
        if ((w28 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B38:
        if (x20 == 0) goto B49;
        Mysekai.FixtureDescriptionDialog.Setup(/* … */);
        goto B48;

    B40:
        _ = Mysekai.UIPartsFixtureThumbnail.TextureId;

    B41:
        if (x20 == 0) goto B49;
        Mysekai.FixtureDescriptionDialog.Setup(/* … */);
        goto B48;

    B58:
        if (x26 == 0) goto B49;

    B59:
        _ = MasterGameCharacter.FullName;
        if (x25 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x20 == 0) goto B49;
        Mysekai.FixtureDescriptionDialog.SetupCanvas(/* … */);

    B48:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B49:
        UnresolvedCall();
    }

    private void OpenItemDetailDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.ResourceBoxUtility.GetResourceDescription(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B20;
        _ = UserResource.ResourceType;
        // cmp w0, #0x29
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B20;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.ItemDetailDialog.Setup);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.MaterialItemDetailDialog.Setup);

    B20:
        UnresolvedCall();
    }

    private void OpenResourceBoxDetailDialog()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B10;
        Common1ButtonDialog.Initialize(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        TailCall(Sekai.ItemDetailListDialog.Setup);

    B10:
        UnresolvedCall();
    }

    public void RegisterCallbackOnClickThumbnail(Action onClick)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetButtonSE(SeType seType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetClickDetectorRaycastPaddng(Vector4 raycastPadding)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetEnableLongPress(bool isEnable)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void SetHashTagSE(SeType seType)
    {
        if (x0 == 0) goto B5;
        _ = UserResource.ResourceType;
        // cmp w0, #0x27
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B6;
        _ = UserResource.ResourceType;
        // cmp w0, #8
        if (ArmCondition.NE) goto B5;

    B4:

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetInnerColor(Color color)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void SetSeName(string seName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.ChangeOtherSE);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterCostume3DModel costume3DModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetCostumeThumbnailName(/* … */);
        AssetBundleNames.GetCostumeThumbnailFileName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterResourceBox resourceBox, bool isTapToDetail = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetResourceBoxThumbnailName(/* … */);
        if (x21 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetResourceBoxThumbnailName(/* … */);
        if (x21 == 0) goto B12;

    B6:
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1013;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1013:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B380;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B380;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B380;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B1064;
        _ = UserResource.ResourceType;
        // cmp w0, #0x3e2
        if (ArmCondition.GT) goto B857;
        // cmp w0, #0x32
        if (ArmCondition.HI) goto B526;
        TailJumpIndirect(x10);
        if (x8 == 0) goto B416;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B1066;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B1066;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B1066;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;

    B857:
        // cmp w0, #0x3e5
        if (ArmCondition.GT) goto B867;
        // cmp w0, #0x3e3
        if (ArmCondition.EQ) goto B871;
        // cmp w0, #0x3e4
        if (ArmCondition.EQ) goto B1021;
        // cmp w0, #0x3e5
        if (ArmCondition.NE) goto B526;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B429;
        if (x0 == 0) goto B454;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (w8 != 0) goto B865;
        UnresolvedCall();

    B865:
        AssetBundleNames.GetMaterialThumbnailName(/* … */);
        if (x24 == 0) goto B493;
        UnresolvedCall();
        System.String.Format(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B517;
        UIPartsThumbnail.SetQuantity(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsItemThumbnail.set_VisibleFrame(/* … */);
        goto B379;

    B867:
        // cmp w0, #0x3e6
        if (ArmCondition.EQ) goto B335;
        // cmp w0, #0x3e7
        if (ArmCondition.EQ) goto B1024;
        // cmp w0, #0x3e9
        if (ArmCondition.NE) goto B526;
        if (w8 != 0) goto B338;
        UnresolvedCall();

    B338:
        AssetBundleNames.GetAnother3DMVCutInThumbnailBundleName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsItemThumbnail.set_VisibleFrame(/* … */);
        goto B379;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B347;

    B22:

    B23:
        UIPartsItemThumbnail.SetupMysekaiFixture(/* … */);
        goto B379;
        if (w8 != 0) goto B1017;
        UnresolvedCall();

    B1017:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B1065;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B1065;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B1065;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B430;
        if (x0 == 0) goto B453;
        MasterDataManager.GetSerialCodeItem(/* … */);
        if (w8 != 0) goto B272;
        UnresolvedCall();

    B272:
        AssetBundleNames.GetSerialCodeItemThumbnailName(/* … */);
        if (x22 == 0) goto B492;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B391;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B391;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B391;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (w8 != 0) goto B264;
        UnresolvedCall();

    B264:
        AssetBundleNames.GetCharacterRankExpThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B382;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B382;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B382;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B417;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x22 == 0) goto B474;
        PlayerFrameModel.GetThumbnailAssetBundleName(/* … */);
        PlayerFrameModel.GetThumbnailAssetName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B390;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B390;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B390;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B431;
        if (x0 == 0) goto B455;
        MasterDataManager.GetMasterEventItem(/* … */);
        if (x0 == 0) goto B482;
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        AssetBundleNames.GetCommonEventThumbnailName(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B509;
        UIPartsThumbnail.SetQuantity(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B401;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B401;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B401;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;

    B1021:
        if (x8 == 0) goto B418;
        UIPartsThumbnail.SetQuantity(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B475;
        if (x0 == 0) goto B483;
        MasterDataManager.GetMasterBoostPresent(/* … */);
        if (w8 != 0) goto B323;
        UnresolvedCall();

    B323:
        AssetBundleNames.GetBoostPresentBundleName(/* … */);
        if (x22 == 0) goto B510;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsItemThumbnail.set_VisibleFrame(/* … */);
        goto B379;

    B1024:
        if (w8 != 0) goto B334;
        UnresolvedCall();

    B334:
        AssetBundleNames.GetTotalPowerThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsItemThumbnail.set_VisibleFrame(/* … */);
        goto B379;

    B871:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        AssetBundleNames.GetInGameVoiceFileName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsItemThumbnail.set_VisibleFrame(/* … */);
        goto B379;

    B335:
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsItemThumbnail.set_VisibleFrame(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B432;
        if (x0 == 0) goto B456;
        MasterDataManager.GetMasterVirtualItem(/* … */);
        if (x0 == 0) goto B379;
        if (w8 != 0) goto B1031;
        UnresolvedCall();

    B1031:
        AssetBundleNames.GetVirtualLiveItemThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsItemThumbnail.set_VisibleFrame(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B433;
        if (x0 == 0) goto B457;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B484;
        _ = MasterBondsHonor.Rarity;
        if (w8 != 0) goto B875;
        UnresolvedCall();

    B875:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B406;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B406;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B406;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B419;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B141;
        UnresolvedCall();

    B141:
        AssetBundleNames.GetBoostItemBundleName(/* … */);
        if (x8 == 0) goto B479;
        UnresolvedCall();
        System.String.Format(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B392;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B392;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B392;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (w8 != 0) goto B878;
        UnresolvedCall();

    B878:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B383;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B383;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B383;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B434;
        if (x0 == 0) goto B458;
        MasterDataManager.GetStreamingLiveTicket(/* … */);
        if (w8 != 0) goto B286;
        UnresolvedCall();

    B286:
        AssetBundleNames.GetStreamingLiveItemThumbnailName(/* … */);
        if (x23 == 0) goto B494;
        CallIndirect(x9);
        if (x8 == 0) goto B511;
        UIPartsThumbnail.SetQuantity(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B402;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B402;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B402;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B435;
        if (x0 == 0) goto B459;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B485;
        _ = MasterHonor.Rarity;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B893;
        UnresolvedCall();

    B893:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B412;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B412;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B412;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B420;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B190;
        UnresolvedCall();

    B190:
        AssetBundleNames.GetPracticeTicketThumbnailName(/* … */);
        if (x8 == 0) goto B480;
        UnresolvedCall();
        System.String.Format(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B393;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B393;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B393;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B421;
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (w8 != 0) goto B258;
        UnresolvedCall();

    B258:
        AssetBundleNames.GetCostumeThumbnailName(/* … */);
        AssetBundleNames.GetCostumeThumbnailFileName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B389;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B389;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B389;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B436;
        if (x0 == 0) goto B460;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B491;
        if (x0 == 0) goto B503;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (w8 != 0) goto B1037;
        UnresolvedCall();

    B1037:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (x22 == 0) goto B518;
        if (x8 == 0) goto B523;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B414;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B414;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B414;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B437;
        if (x0 == 0) goto B461;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (w8 != 0) goto B1047;
        UnresolvedCall();

    B1047:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (x22 == 0) goto B495;
        if (x8 == 0) goto B507;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B399;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B399;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B399;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B438;
        if (x0 == 0) goto B462;
        MasterDataManager.GetMasterAreaItem(/* … */);
        if (w8 != 0) goto B150;
        UnresolvedCall();

    B150:
        AssetBundleNames.GetAreaitemThumbnailName(/* … */);
        if (x23 == 0) goto B496;
        CallIndirect(x9);
        if (x8 == 0) goto B512;
        UIPartsThumbnail.SetQuantity(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B403;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B403;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B403;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B422;
        // cmp w8, #0
        if (ArmCondition.LE) goto B348;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B527;
        if (x0 == 0) goto B530;
        MasterDataManager.GetMasterAvatarCostume(/* … */);
        goto B349;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B439;
        if (x0 == 0) goto B463;
        MasterDataManager.GetMasterStamp(/* … */);
        if (x0 == 0) goto B486;
        if (w8 != 0) goto B178;
        UnresolvedCall();

    B178:
        AssetBundleNames.GetStampBundleName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B394;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B394;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B394;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B440;
        if (x0 == 0) goto B464;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (w8 != 0) goto B160;
        UnresolvedCall();

    B160:
        AssetBundleNames.GetMaterialThumbnailName(/* … */);
        if (x24 == 0) goto B497;
        UnresolvedCall();
        System.String.Format(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B519;
        UIPartsThumbnail.SetQuantity(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B413;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B413;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B413;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B423;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B169;
        UnresolvedCall();

    B169:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B384;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B384;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B384;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B424;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B1063;
        UnresolvedCall();

    B1063:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B385;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B385;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B385;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B441;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B476;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (w8 != 0) goto B928;
        UnresolvedCall();

    B928:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (x22 == 0) goto B508;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B400;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B400;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B400;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B442;
        if (x0 == 0) goto B465;
        MasterDataManager.GetGachaTicket(/* … */);
        if (x8 == 0) goto B487;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        AssetBundleNames.GetGachaTicketThumbnailName(/* … */);
        if (x23 == 0) goto B513;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B404;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B404;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B404;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B443;
        if (x0 == 0) goto B466;
        MasterDataManager.GetMasterVirtualLivePamphlet(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleNames.GetVirtualLivePamphletThumbnailName(/* … */);
        if (x23 == 0) goto B498;
        CallIndirect(x9);
        if (x8 == 0) goto B514;
        UIPartsThumbnail.SetQuantity(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B405;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B405;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B405;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B444;
        if (x0 == 0) goto B467;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (w8 != 0) goto B250;
        UnresolvedCall();

    B250:
        AssetBundleNames.GetAvatarMotionThumbnailName(/* … */);
        if (x22 == 0) goto B499;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B395;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B395;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B395;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B425;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B209;
        UnresolvedCall();

    B209:
        AssetBundleNames.GetSkillPracticeTicketThumbnailName(/* … */);
        if (x8 == 0) goto B481;
        UnresolvedCall();
        System.String.Format(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B396;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B396;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B396;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        if (x8 == 0) goto B426;
        // cmp w8, #0
        if (ArmCondition.LE) goto B353;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B528;
        if (x0 == 0) goto B531;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        goto B354;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B445;
        if (x0 == 0) goto B468;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x23 == 0) goto B500;
        System.String.Concat(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B515;
        UIPartsThumbnail.SetQuantity(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B407;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B407;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B407;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B446;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B477;
        _ = UserColorfulPassV2.HasColorfulPass;
        if ((w0 & (1UL << 0)) == 0) goto B339;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B533;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B534;
        if (x23 == 0) goto B535;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x0 == 0) goto B536;
        goto B340;
        if (x8 == 0) goto B427;
        // cmp w8, #0
        if (ArmCondition.LE) goto B360;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B529;
        if (x0 == 0) goto B532;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        goto B361;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B447;
        if (x0 == 0) goto B469;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x8 == 0) goto B488;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x23 == 0) goto B504;
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:
        AssetBundleNames.GetMysekaiMaterialThumbnail(/* … */);
        // cmp x8, #0
        CallIndirect(x9);
        if (x8 == 0) goto B520;
        // cmp w8, #0
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B408;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B408;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B408;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B448;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B478;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        AssetBundleNames.GetCustomProfileCollectionThumbnailName(/* … */);
        if (x22 == 0) goto B372;
        goto B373;
        if (x8 == 0) goto B428;
        UIPartsItemThumbnail.SetupMysekaiBlueprintThumbnail(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B381;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B381;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B381;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B449;
        if (x0 == 0) goto B470;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x8 == 0) goto B489;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x23 == 0) goto B505;
        if (w8 != 0) goto B201;
        UnresolvedCall();

    B201:
        AssetBundleNames.GetMysekaiItemThumbnail(/* … */);
        // cmp x8, #0
        CallIndirect(x9);
        if (x8 == 0) goto B521;
        // cmp w8, #0
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B410;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B410;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B410;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B450;
        if (x0 == 0) goto B471;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        AssetBundleNames.GetPenglitThumbnailName(/* … */);
        if (x22 == 0) goto B501;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B397;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B397;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B397;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B451;
        if (x0 == 0) goto B472;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x8 == 0) goto B490;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x23 == 0) goto B506;
        if (w8 != 0) goto B220;
        UnresolvedCall();

    B220:
        AssetBundleNames.GetMysekaiToolThumbnail(/* … */);
        // cmp x8, #0
        CallIndirect(x9);
        if (x8 == 0) goto B522;
        // cmp w8, #0
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B411;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B411;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B411;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B452;
        if (x0 == 0) goto B473;
        MasterDataManager.GetMasterVirtualLiveTransitionItem(/* … */);
        if (w8 != 0) goto B241;
        UnresolvedCall();

    B241:
        AssetBundleNames.GetVirtualLiveTransitionItemAssetBundleName(/* … */);
        if (x22 == 0) goto B502;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B398;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B398;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B398;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;

    B339:

    B340:
        if (x9 == 0) goto B516;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (w8 != 0) goto B343;
        UnresolvedCall();

    B343:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B415;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B415;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B415;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;

    B347:
        _ = Mysekai.UIPartsFixtureThumbnail.TextureId;
        goto B23;

    B348:

    B349:
        if (w8 != 0) goto B351;
        UnresolvedCall();

    B351:
        AssetBundleNames.GetAvatarCostumeThumbnailName(/* … */);
        if (x22 == 0) goto B367;
        goto B368;

    B353:

    B354:
        if (w8 != 0) goto B363;
        UnresolvedCall();

    B363:
        AssetBundleNames.GetAvatarCoordinateThumbnailName(/* … */);
        // cmp x22, #0
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B387;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B387;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B387;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;

    B360:

    B361:
        if (w8 != 0) goto B356;
        UnresolvedCall();

    B356:
        AssetBundleNames.GetAvatarAccessoryThumbnailName(/* … */);
        // cmp x22, #0
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B388;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B388;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B388;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;

    B367:

    B368:
        // cmp x8, #0
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B386;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B386;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B386;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B379;

    B372:

    B373:
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B409;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B409;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B409;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B524;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B525;
        UnityEngine.GameObject.SetActive(/* … */);

    B379:
        return;

    B380:
        UnresolvedCall();

    B1064:
        UnresolvedCall();
        goto B852;

    B1065:
        UnresolvedCall();
        goto B852;

    B1066:
        UnresolvedCall();
        goto B852;

    B381:
        UnresolvedCall();
        goto B852;

    B382:
        UnresolvedCall();
        goto B852;

    B383:
        UnresolvedCall();
        goto B852;

    B384:
        UnresolvedCall();
        goto B852;

    B385:
        UnresolvedCall();
        goto B852;

    B386:
        UnresolvedCall();
        goto B852;

    B387:
        UnresolvedCall();
        goto B852;

    B388:
        UnresolvedCall();
        goto B852;

    B389:
        UnresolvedCall();
        goto B852;

    B390:
        UnresolvedCall();
        goto B852;

    B391:
        UnresolvedCall();
        goto B852;

    B392:
        UnresolvedCall();
        goto B852;

    B393:
        UnresolvedCall();
        goto B852;

    B394:
        UnresolvedCall();
        goto B852;

    B395:
        UnresolvedCall();
        goto B852;

    B396:
        UnresolvedCall();
        goto B852;

    B397:
        UnresolvedCall();
        goto B852;

    B398:
        UnresolvedCall();
        goto B852;

    B399:
        UnresolvedCall();
        goto B852;

    B400:
        UnresolvedCall();
        goto B852;

    B401:
        UnresolvedCall();
        goto B852;

    B402:
        UnresolvedCall();
        goto B852;

    B403:
        UnresolvedCall();
        goto B852;

    B404:
        UnresolvedCall();
        goto B852;

    B405:
        UnresolvedCall();
        goto B852;

    B406:
        UnresolvedCall();
        goto B852;

    B407:
        UnresolvedCall();
        goto B852;

    B408:
        UnresolvedCall();
        goto B852;

    B409:
        UnresolvedCall();
        goto B852;

    B410:
        UnresolvedCall();
        goto B852;

    B411:
        UnresolvedCall();
        goto B852;

    B412:
        UnresolvedCall();
        goto B852;

    B413:
        UnresolvedCall();
        goto B852;

    B414:
        UnresolvedCall();
        goto B852;

    B415:
        UnresolvedCall();
        goto B852;

    B416:
        UnresolvedCall();
        goto B852;

    B417:
        UnresolvedCall();
        goto B852;

    B418:
        UnresolvedCall();
        goto B852;

    B419:
        UnresolvedCall();
        goto B852;

    B420:
        UnresolvedCall();
        goto B852;

    B421:
        UnresolvedCall();
        goto B852;

    B422:
        UnresolvedCall();
        goto B852;

    B423:
        UnresolvedCall();
        goto B852;

    B424:
        UnresolvedCall();
        goto B852;

    B425:
        UnresolvedCall();
        goto B852;

    B426:
        UnresolvedCall();
        goto B852;

    B427:
        UnresolvedCall();
        goto B852;

    B428:
        UnresolvedCall();
        goto B852;

    B429:
        UnresolvedCall();
        goto B852;

    B430:
        UnresolvedCall();
        goto B852;

    B431:
        UnresolvedCall();
        goto B852;

    B432:
        UnresolvedCall();
        goto B852;

    B433:
        UnresolvedCall();
        goto B852;

    B434:
        UnresolvedCall();
        goto B852;

    B435:
        UnresolvedCall();
        goto B852;

    B436:
        UnresolvedCall();
        goto B852;

    B437:
        UnresolvedCall();
        goto B852;

    B438:
        UnresolvedCall();
        goto B852;

    B439:
        UnresolvedCall();
        goto B852;

    B440:
        UnresolvedCall();
        goto B852;

    B441:
        UnresolvedCall();
        goto B852;

    B442:
        UnresolvedCall();
        goto B852;

    B443:
        UnresolvedCall();
        goto B852;

    B444:
        UnresolvedCall();
        goto B852;

    B445:
        UnresolvedCall();
        goto B852;

    B446:
        UnresolvedCall();
        goto B852;

    B447:
        UnresolvedCall();
        goto B852;

    B448:
        UnresolvedCall();
        goto B852;

    B449:
        UnresolvedCall();
        goto B852;

    B450:
        UnresolvedCall();
        goto B852;

    B451:
        UnresolvedCall();
        goto B852;

    B452:
        UnresolvedCall();
        goto B852;

    B453:
        UnresolvedCall();
        goto B852;

    B454:
        UnresolvedCall();
        goto B852;

    B455:
        UnresolvedCall();
        goto B852;

    B456:
        UnresolvedCall();
        goto B852;

    B457:
        UnresolvedCall();
        goto B852;

    B458:
        UnresolvedCall();
        goto B852;

    B459:
        UnresolvedCall();
        goto B852;

    B460:
        UnresolvedCall();
        goto B852;

    B461:
        UnresolvedCall();
        goto B852;

    B462:
        UnresolvedCall();
        goto B852;

    B463:
        UnresolvedCall();
        goto B852;

    B464:
        UnresolvedCall();
        goto B852;

    B465:
        UnresolvedCall();
        goto B852;

    B466:
        UnresolvedCall();
        goto B852;

    B467:
        UnresolvedCall();
        goto B852;

    B468:
        UnresolvedCall();
        goto B852;

    B469:
        UnresolvedCall();
        goto B852;

    B470:
        UnresolvedCall();
        goto B852;

    B471:
        UnresolvedCall();
        goto B852;

    B472:
        UnresolvedCall();
        goto B852;

    B473:
        UnresolvedCall();
        goto B852;

    B474:
        UnresolvedCall();
        goto B852;

    B475:
        UnresolvedCall();
        goto B852;

    B476:
        UnresolvedCall();
        goto B852;

    B477:
        UnresolvedCall();
        goto B852;

    B478:
        UnresolvedCall();
        goto B852;

    B479:
        UnresolvedCall();
        goto B852;

    B480:
        UnresolvedCall();
        goto B852;

    B481:
        UnresolvedCall();
        goto B852;

    B482:
        UnresolvedCall();
        goto B852;

    B483:
        UnresolvedCall();
        goto B852;

    B484:
        UnresolvedCall();
        goto B852;

    B485:
        UnresolvedCall();
        goto B852;

    B486:
        UnresolvedCall();
        goto B852;

    B487:
        UnresolvedCall();
        goto B852;

    B488:
        UnresolvedCall();
        goto B852;

    B489:
        UnresolvedCall();
        goto B852;

    B490:
        UnresolvedCall();
        goto B852;

    B491:
        UnresolvedCall();
        goto B852;

    B492:
        UnresolvedCall();
        goto B852;

    B493:
        UnresolvedCall();
        goto B852;

    B494:
        UnresolvedCall();
        goto B852;

    B495:
        UnresolvedCall();
        goto B852;

    B496:
        UnresolvedCall();
        goto B852;

    B497:
        UnresolvedCall();
        goto B852;

    B498:
        UnresolvedCall();
        goto B852;

    B499:
        UnresolvedCall();
        goto B852;

    B500:
        UnresolvedCall();
        goto B852;

    B501:
        UnresolvedCall();
        goto B852;

    B502:
        UnresolvedCall();
        goto B852;

    B503:
        UnresolvedCall();
        goto B852;

    B504:
        UnresolvedCall();
        goto B852;

    B505:
        UnresolvedCall();
        goto B852;

    B506:
        UnresolvedCall();
        goto B852;

    B507:
        UnresolvedCall();
        goto B852;

    B508:
        UnresolvedCall();
        goto B852;

    B509:
        UnresolvedCall();
        goto B852;

    B510:
        UnresolvedCall();
        goto B852;

    B511:
        UnresolvedCall();
        goto B852;

    B512:
        UnresolvedCall();
        goto B852;

    B513:
        UnresolvedCall();
        goto B852;

    B514:
        UnresolvedCall();
        goto B852;

    B515:
        UnresolvedCall();
        goto B852;

    B516:
        UnresolvedCall();
        goto B852;

    B517:
        UnresolvedCall();
        goto B852;

    B518:
        UnresolvedCall();
        goto B852;

    B519:
        UnresolvedCall();
        goto B852;

    B520:
        UnresolvedCall();
        goto B852;

    B521:
        UnresolvedCall();
        goto B852;

    B522:
        UnresolvedCall();
        goto B852;

    B523:
        UnresolvedCall();
        goto B852;

    B524:
        UnresolvedCall();
        goto B852;

    B525:
        UnresolvedCall();
        goto B852;

    B526:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B852;

    B527:
        UnresolvedCall();
        goto B852;

    B528:
        UnresolvedCall();
        goto B852;

    B529:
        UnresolvedCall();
        goto B852;

    B530:
        UnresolvedCall();
        goto B852;

    B531:
        UnresolvedCall();
        goto B852;

    B532:
        UnresolvedCall();
        goto B852;

    B533:
        UnresolvedCall();
        goto B852;

    B534:
        UnresolvedCall();
        goto B852;

    B535:
        UnresolvedCall();
        goto B852;

    B536:
        UnresolvedCall();
        goto B852;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;
        goto B846;

    B846:
        // cmp w1, #1
        if (ArmCondition.NE) goto B853;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B851;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B850;
        UnresolvedCall();

    B850:
        CP.LogUtility.LogException(/* … */);
        return;

    B851:
        UnresolvedCall();
        UnresolvedCall();

    B852:
        UnresolvedCall();

    B853:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError, Action<UserResource> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B6;
        // cmp x21, #0
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B6;
        // cmp x21, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, bool isTapToDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B8;
        if (x21 == 0) goto B18;
        _ = UserResource.ResourceType;
        // cmp w0, #0x25
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B19;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B9:
        UnresolvedCall();

    B19:
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B12:
        if (w20 == 0) goto B17;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B15:
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 != 0) goto B13;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void Setup(string assetBundleName, string fileName, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

    public void Setup(string assetBundleName, string fileName, bool isTapToDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(string assetbundleName, Action<AssetManager.BundleElement> onSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetResourceBoxThumbnailName(/* … */);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void SetupCountText(int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B4;
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetupInnerTextFontAsset()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontDB);

    B2:
        UnresolvedCall();
    }

    protected void SetupMysekaiBlueprintThumbnail(int blueprintId, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B37;

    B6:
        if (x23 == 0) goto B38;

    B7:
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B17;
        if (w0 != 0) goto B23;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B38;
        if (w8 == 0) goto B28;
        Mysekai.MysekaiFixtureUtility.IsFloorAppearance(/* … */);
        if (w0 == 0) goto B29;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetMysekaiSurfaceAppearanceThumbnail(/* … */);
        UnresolvedCall();
        goto B34;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B38;
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        AssetBundleNames.GetMysekaiToolThumbnail(/* … */);
        if (x21 == 0) goto B38;
        // cmp x8, #0
        TailJumpIndirect(x7);

    B23:
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B28:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFloorAppearance(/* … */);
        if (w0 != 0) goto B14;

    B29:
        if (w8 == 0) goto B47;
        Mysekai.MysekaiFixtureUtility.IsWallAppearance(/* … */);
        if (w0 == 0) goto B48;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetMysekaiSurfaceAppearanceThumbnail(/* … */);
        UnresolvedCall();

    B34:
        System.String.Format(/* … */);

    B35:

    B36:
        CallIndirect(x9);
        goto B46;

    B37:
        _ = Mysekai.UIPartsFixtureThumbnail.TextureId;
        if (x23 != 0) goto B7;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B40:
        if (w8 == 0) goto B26;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsWallAppearance(/* … */);
        if (w0 != 0) goto B31;

    B48:
        // cmp w8, #2
        if (ArmCondition.NE) goto B52;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        AssetBundleNames.GetMysekaiFixturePlantThumbnail(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B35;

    B52:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        AssetBundleNames.GetMysekaiFixtureThumbnail(/* … */);
        goto B36;
    }

    private void SetupMysekaiFixture(int textureId, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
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

    B2:
        if (x8 == 0) goto B31;
        UIPartsThumbnail.SetQuantity(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 == 0) goto B37;
        Mysekai.MysekaiFixtureUtility.IsFloorAppearance(/* … */);
        if (w0 == 0) goto B38;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleNames.GetMysekaiSurfaceAppearanceThumbnail(/* … */);
        UnresolvedCall();
        goto B17;

    B37:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFloorAppearance(/* … */);
        if (w0 != 0) goto B34;

    B38:
        if (w9 == 0) goto B43;
        Mysekai.MysekaiFixtureUtility.IsWallAppearance(/* … */);
        if (w0 == 0) goto B24;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleNames.GetMysekaiSurfaceAppearanceThumbnail(/* … */);
        UnresolvedCall();

    B17:
        System.String.Format(/* … */);

    B18:

    B19:
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B43:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsWallAppearance(/* … */);
        if (w0 != 0) goto B40;

    B24:
        // cmp w8, #2
        if (ArmCondition.NE) goto B28;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        AssetBundleNames.GetMysekaiFixturePlantThumbnail(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B18;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        AssetBundleNames.GetMysekaiFixtureThumbnail(/* … */);
        goto B19;

    B31:
        UnresolvedCall();
    }

    public void SetupMysekaiFixture(UserResource userResource, int textureId, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsItemThumbnail.SetupMysekaiFixture(/* … */);
        return;

    B3:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(CP.LogUtility.LogException);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ShowInnerText(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B5:
        UnresolvedCall();
    }

    public Mask get_FrameMask()
    {
        return Result();
    }

    public bool get_Interactable()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_VisibleFrame()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public bool get_VisibleZoomIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void set_Interactable(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void set_VisibleFrame(bool value)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

    public void set_VisibleMask(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_VisibleZoomIcon(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
