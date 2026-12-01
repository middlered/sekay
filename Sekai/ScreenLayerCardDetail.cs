// Sekai.ScreenLayerCardDetail
namespace Sekai;

class ScreenLayerCardDetail
{
    public ScreenLayerCardDetail()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CheckAndExecuteDefaultImageAPI(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        // cmp w9, w8
        if (ArmCondition.NE) goto B4;
        TailCall(CP.SystemUtility.SafeCallback);

    B4:
        UnresolvedCall();
        CallConstructor<UserCardDefaultImageRequest>(/* … */);
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        // cmp w8, #0
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<PutUserCardDefaultImageAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void CreateViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<CardDetailViewDataBase>(/* … */);
        goto B8;

    B5:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<CardDetailViewDataBase>(/* … */);

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void ExecuteEpisodeAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B5;
        _ = MasterCardEpisodeModel.Id;
        UnresolvedCall();
        CallConstructor<PostUserStoryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    private void ExecuteEpisodeCostAPI(string releaseType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserStoryRequest>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B6;
        _ = MasterCardEpisodeModel.Id;
        UnresolvedCall();
        CallConstructor<PostUserStoryCostAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void FadeInScreen()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B7:
        UnresolvedCall();
    }

    private void FadeOutScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B7:
        UnresolvedCall();
    }

    public override object GetStackObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private void InitializeDisplay()
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x8 == 0) goto B95;
        if (x9 == 0) goto B10;
        if (x9 == 0) goto B18;
        if (x9 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B101;
        ScreenLayerCardDetail.LoadIllustNormalSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustNormal(/* … */);
        if (x8 == 0) goto B95;
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        ScreenLayerCardDetail.LoadIllustAfterTrainingSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustAfterTraining(/* … */);
        goto B49;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B95;
        UnresolvedCall();
        if (x20 == 0) goto B95;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B97;

    B14:
        if (w8 == 0) goto B96;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B44;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B95;
        UnresolvedCall();
        if (x20 == 0) goto B95;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B97;

    B22:
        if (w8 == 0) goto B96;
        UnresolvedCall();
        if (x8 == 0) goto B95;
        if (x8 == 0) goto B95;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B97;

    B27:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B96;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        goto B44;

    B31:
        UnresolvedCall();
        if (x8 == 0) goto B95;
        UnresolvedCall();
        if (x20 == 0) goto B95;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B97;

    B35:
        if (w8 == 0) goto B96;
        UnresolvedCall();
        if (x8 == 0) goto B95;
        if (x8 == 0) goto B95;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B97;

    B40:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B96;
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:

    B44:
        CP.LogUtility.LogError(/* … */);

    B45:
        return;

    B101:
        ScreenLayerCardDetail.LoadIllustAfterTrainingSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustAfterTraining(/* … */);
        if (x0 == 0) goto B95;
        _ = CardViewDataBase.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B49;
        ScreenLayerCardDetail.LoadIllustNormalSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustNormal(/* … */);

    B49:
        if (x0 == 0) goto B95;
        _ = CardViewDataBase.CanSwitchIllust;
        if (x20 == 0) goto B95;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B95;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B95;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B95;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B95;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B95;
        if (x0 == 0) goto B95;
        CallIndirect(x9);
        if (x0 == 0) goto B95;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B95;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B95;
        UI.CardUnitInfo.Setup(/* … */);
        if (x0 == 0) goto B95;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x8 == 0) goto B95;
        if (x21 == 0) goto B69;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        CardUtility.GetTotalPowerBy(/* … */);
        if (x8 == 0) goto B95;
        CardUtility.GetTotalPowerBy(/* … */);
        if (x8 == 0) goto B95;
        CardUtility.GetTotalPowerBy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B74;
        goto B95;

    B69:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        CardUtility.GetDefaultParameterBy(/* … */);
        if (x8 == 0) goto B95;
        CardUtility.GetDefaultParameterBy(/* … */);
        if (x8 == 0) goto B95;
        CardUtility.GetDefaultParameterBy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B95;

    B74:
        if (x23 == 0) goto B76;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B76:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B95;
        CallIndirect(x9);
        if (x0 == 0) goto B95;
        UIPartsCanvasBonusIcon.Initialize(/* … */);
        ScreenLayerCardDetail.SetupLevelInfo(/* … */);
        ScreenLayerCardDetail.SetSkillInfo(/* … */);
        ScreenLayerCardDetail.SetMasterLv(/* … */);
        if (x8 == 0) goto B95;
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        if (x8 == 0) goto B95;
        goto B106;

    B105:

    B106:
        if (x0 == 0) goto B95;
        UI.UIPartsEpisodeButton.SetActive(/* … */);
        if (x8 == 0) goto B95;
        // cmp w1, #1
        if (ArmCondition.NE) goto B111;
        if (x8 == 0) goto B95;
        goto B112;

    B111:

    B112:
        if (x0 == 0) goto B95;
        UI.UIPartsEpisodeButton.SetActive(/* … */);
        if (x8 == 0) goto B95;
        if (x0 == 0) goto B95;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B95;
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        ScreenLayerCardDetail.UpdateEpisodeButton(/* … */);
        return;

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadIllustAfterTraining()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberStillName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B8:
        UnresolvedCall();
    }

    private void LoadIllustAfterTrainingSmall()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberSmallName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B8:
        UnresolvedCall();
    }

    private void LoadIllustNormal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberStillName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B8:
        UnresolvedCall();
    }

    private void LoadIllustNormalSmall()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberSmallName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B8:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x19 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B24;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B25;

    B24:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B25:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickAnother3dmvCutInDetailButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        ScreenLayerCardDetail.ShowAnother3dmvCutInDetailDialog(/* … */);
        return;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;

    B17:
        UnresolvedCall();
    }

    private void OnClickDoubleSkillInfo(CardViewDataBase cardViewData)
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
        ScreenManager.ShowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.DoubleSkillInfoDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickEpisodeFirst()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerCardDetail.PlayEpisodeCheck);

    B5:
        UnresolvedCall();
    }

    private void OnClickEpisodeLast()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerCardDetail.PlayEpisodeCheck);

    B5:
        UnresolvedCall();
    }

    private void OnClickEpisodeReadConfirmDialogPlayExistVoice()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        ScreenLayerCardDetail.ExecuteEpisodeAPI(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.CheckAndExecuteDefaultImageAPI);
    }

    private void OnClickEpisodeReadConfirmDialogPlayNoneVoice()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        ScreenLayerCardDetail.ExecuteEpisodeAPI(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.CheckAndExecuteDefaultImageAPI);
    }

    public void OnClickIllustChange()
    {
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w8, #0
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w8, #0
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardSkillInfo.Setup);

    B8:
        UnresolvedCall();
    }

    public void OnClickIllustZoomIn()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerHeader.HideScreen(/* … */);

    B8:
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.TweenZoom);

    B13:
        UnresolvedCall();
    }

    public void OnClickIllustZoomOut()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        ScreenLayerHeader.ShowScreen(/* … */);

    B10:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.TweenZoom);

    B13:
        UnresolvedCall();
    }

    private void OnClickInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void OnClickLockedSkillPractice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.FacilityUtility.GenerateReleaseConditionsDialog);
    }

    private void OnClickOKEpisodeUnlockConfirmDialog(string releaseType)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.CheckAndExecuteDefaultImageAPI);

    B4:
        UnresolvedCall();
    }

    private void OnClickPracticeOrTraining()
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

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B17;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<ScreenLayerPracticeItemSelect.BootArgs>(/* … */);
        if (x20 == 0) goto B24;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B11:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B24;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        SpecialTrainingConfirmDialog.Setup(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.CheckAndExecuteDefaultImageAPI);

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B20:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickSkillPractice()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B12:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B16;
        goto B4;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B4;

    B16:
        UnresolvedCall();
        CallConstructor<ScreenLayerSkillPracticeItemSelect.BootArgs>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
    }

    private void OnCloseSpecialTrainingDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B17:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnExecutedSpecialTraining()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.ScreenLayerNewSpecialTrainingAnimation.Setup);

    B10:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    private void OnExitStartScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private UniTaskVoid OnExitStartScenarioCore()
    {
        // Async MoveNext: 2424 bytes, 160 blocks, 59 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CardThumbnailViewDataBase..ctor x1
        // Async call: Sekai.CardTotalPowerChangeSubWindowDialog.SetEnableThumbnailLongTap x1
        // Async call: Sekai.CardTotalPowerChangeSubWindowDialog.Setup x1
        // Async call: Sekai.CardUtility.GetEpisodeReadBonus x1
        // Async call: Sekai.CardUtility.GetTotalPower x2
        // Async call: Sekai.CardViewDataBase.SetupUserCardData x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Power1BonusFixed x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Power2BonusFixed x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Power3BonusFixed x1
        // Async call: Sekai.ScreenLayerCardDetail.FadeInScreen x1
        // Async call: Sekai.ScreenLayerCardDetail.InitializeDisplay x1
        // Async call: Sekai.ScreenLayerCardDetail.OnFinishedSideStory x1
        // Async call: Sekai.ScreenLayerCardDetail.ShowReadEpisodeRewardDialog x1
        // Async call: Sekai.ScreenManager.ActiveArea x1
        // Async call: Sekai.ScreenManager.FadeInLayer x1
        // Async call: Sekai.ScreenManager.ShowBackground x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 4, 2572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnExited()
    {
        ScreenLayerCardDetail.UnloadNextScreen(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerCardDetail.Unload);

    B2:
        return;
    }

    private void OnExitedScenario()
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

    private void OnExitedScenarioCore()
    {
        // Async MoveNext: 760 bytes, 52 blocks, 17 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.APIManager.IsExecutingAPI x1
        // Async call: Sekai.ScreenLayerInsertNoti.Execute x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.StoryDataService.get_IsFinishedAPI x1
        // Generated implementations: 2, 772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinishLoadAssetBundleIllustAfterTraining(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #8
        if (ArmCondition.NE) goto B10;
        AssetManager.BundleElement.GetLoadedResource<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;

    B8:
        _ = CardViewDataBase.CanSwitchIllust;
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishLoadAssetBundleIllustAfterTrainingSmall(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #8
        if (ArmCondition.NE) goto B10;
        AssetManager.BundleElement.GetLoadedResource<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;

    B8:
        _ = CardViewDataBase.CanSwitchIllust;
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishLoadAssetBundleIllustNormal(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #8
        if (ArmCondition.NE) goto B10;
        AssetManager.BundleElement.GetLoadedResource<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;

    B8:
        _ = CardViewDataBase.CanSwitchIllust;
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishLoadAssetBundleIllustNormalSmall(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #8
        if (ArmCondition.NE) goto B10;
        AssetManager.BundleElement.GetLoadedResource<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;

    B8:
        _ = CardViewDataBase.CanSwitchIllust;
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishPutUserCardDefaultImageAPI(APICore<UserCardDefaultImageRequest, SuiteUserCommonResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, #0x12
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B14;
        goto B15;

    B7:
        if (x8 == 0) goto B14;

    B15:
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B14;
        goto B13;

    B11:
        if (x0 == 0) goto B14;

    B13:
        UnresolvedCall();
        TailCall(CP.SystemUtility.SafeCallback);

    B14:
        UnresolvedCall();
    }

    private void OnFinishSpecialTrainingAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        CardViewDataBase.SetupUserCardData(/* … */);
        ScreenLayerCardDetail.InitializeDisplay(/* … */);
        if (x9 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<SpecialTrainingResultSubWindowDialog.DataShip>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B16;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        PracticeResultDialogBase<object>.Setup(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B16:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishedCardTotalPowerBonusDialog()
    {
        TailCall(Sekai.ScreenLayerCardDetail.ShowReadEpisodeRewardDialog);
    }

    private void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnFinishedEpisodeCostAPI(APICore<UserStoryRequest, UserStoryCostResponse> apiCore)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B8;
        CardViewDataBase.SetupUserCardData(/* … */);
        ScreenLayerCardDetail.InitializeDisplay(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B4:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnFinishedSideStory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UserCardModel>(/* … */);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UserCardEpisodeModel.IsSkipped;
        if (x21 == 0) goto B13;
        UI.UIPartsEpisodeButton.SetActiveSkipBalloon(/* … */);
        if (x0 == 0) goto B13;
        _ = UserCardEpisodeModel.IsSkipped;
        if (x20 == 0) goto B13;
        UI.UIPartsEpisodeButton.SetActiveSkipBalloon(/* … */);
        ScreenLayerCardDetail.FadeInScreen(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.ShowBackground(/* … */);
        TailCall(Sekai.HeaderUtility.ShowHeader);

    B13:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x1 == 0) goto B23;
        // cmp w11, w9
        if (ArmCondition.LO) goto B30;
        // cmp x10, x8
        if (ArmCondition.NE) goto B30;
        // cmp w11, w9
        if (ArmCondition.LO) goto B30;
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x33
        if (ArmCondition.EQ) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B17:
        if (x1 == 0) goto B29;
        if (x0 == 0) goto B29;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B17;
        goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<Service.HonorMissionDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B28;
        ScreenLayerHeader.HeaderSwap(/* … */);

    B28:
        ScreenLayerCardDetail.CreateViewData(/* … */);
        ScreenLayerCardDetail.InitializeDisplay(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.SetButtonCallback);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.CheckAndExecuteDefaultImageAPI);
    }

    private void PlayEpisodeCheck(MasterCardEpisodeModel masterCardEpisode, UserCardEpisodeModel userCardEpisode, bool isLockEpisode, bool isUnreadEpisode)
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
        UnresolvedCall();
        if (w23 == 0) goto B82;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B34;
        _ = MasterCardEpisodeModel.ReleaseConditionId;
        if (x22 == 0) goto B35;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B20;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = MasterCardEpisodeModel.CardEpisodePartType;
        if (x23 == 0) goto B37;
        StoryUnlockConfirmDialog.SetWordingEpisodeUnlockConfirmText(/* … */);
        _ = MasterCardEpisodeModel.Id;
        _ = MasterCardEpisodeModel.ScenarioId;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetCardStoryScenarioBundleName(/* … */);
        _ = MasterCardEpisodeModel.Costs;
        if (x21 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        StoryUnlockConfirmDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B33;

    B82:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        goto B33;

    B20:
        UnresolvedCall();
        _ = MasterCardEpisodeModel.CardId;
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B23:
        if (w8 == 0) goto B42;
        UnresolvedCall();
        _ = MasterCardEpisodeModel.Id;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B26:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B43;
        UnresolvedCall();
        _ = MasterCardEpisodeModel.ReleaseConditionId;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B29:
        // cmp w8, #2
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
        goto B80;

    B35:
        UnresolvedCall();
        goto B80;

    B36:
        UnresolvedCall();
        goto B80;

    B37:
        UnresolvedCall();
        goto B80;

    B38:
        UnresolvedCall();
        goto B80;

    B39:
        UnresolvedCall();
        goto B80;

    B40:
        UnresolvedCall();
        goto B80;

    B41:
        UnresolvedCall();
        goto B80;

    B42:
        UnresolvedCall();
        goto B80;

    B43:
        UnresolvedCall();
        goto B80;

    B44:
        UnresolvedCall();
        goto B80;

    B45:
        UnresolvedCall();
        UnresolvedCall();
        goto B80;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        goto B80;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        goto B80;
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
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        CP.LogUtility.LogException(/* … */);
        goto B33;

    B79:
        UnresolvedCall();
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void PlayScenario(bool existsVoice)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B42;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;

    B6:
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B9:
        if (w8 == 0) goto B15;

    B10:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B16;
        goto B42;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B13:
        if (x21 == 0) goto B42;
        ScreenLayerHeader.HideScreen(/* … */);
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;

    B16:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B27;
        ScreenLayerCardDetail.FadeOutScreen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B42;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B42;
        _ = MasterCardEpisodeModel.ScenarioId;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (w8 == 0) goto B36;
        AssetBundleNames.GetCardStoryScenarioBundleName(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B37;

    B32:
        if (x0 == 0) goto B42;
        _ = MasterCardEpisodeModel.ScenarioId;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        AssetBundleNames.GetCardStoryVoiceBundleName(/* … */);
        goto B38;

    B36:
        UnresolvedCall();
        AssetBundleNames.GetCardStoryScenarioBundleName(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B32;

    B37:

    B38:
        if (x22 == 0) goto B42;
        ScreenLayerScenario.SetupScenario(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        if (x8 == 0) goto B42;
        return;

    B42:
        UnresolvedCall();
    }

    private void PushMasterLessonScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B12:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B16;
        goto B4;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B4;

    B16:
        UnresolvedCall();
        CallConstructor<ScreenLayerMasterLesson.BootArgs>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
    }

    private void SetButtonCallback()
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B10;
        _ = CardDetailViewDataBase.HasAnother3dmvCutin;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    private void SetMasterLv()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        UIPartsMasterLevel.Setup(/* … */);
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B8;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        CardUtility.IsMasterLvMax(/* … */);
        goto B18;

    B17:

    B18:
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private void SetSkillInfo()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetSkillLvMax(/* … */);
        if (x0 == 0) goto B18;
        CardSkillInfo.Setup(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B18;
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        ScreenLayerCardDetail.LvGauge.Setup(/* … */);
        FacilityUtility.CheckReleased(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B18;
        // cmp w8, w20
        if (x0 != 0) goto B20;

    B18:
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B18;

    B20:
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    private void SetupLevelInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B40;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        ScreenLayerCardDetail.LvGauge.Setup(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        _ = MasterCardRarity.ValidSpecialTraining;
        if (w0 == 0) goto B17;
        if (x9 == 0) goto B40;
        // cmp w20, w8
        if (ArmCondition.NE) goto B13;
        if ((w9 & (1UL << 0)) == 0) goto B34;

    B13:
        if (x9 == 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w8, w20
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        goto B37;

    B17:
        if (x8 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        if (x8 == 0) goto B40;
        // cmp w8, w20
        goto B50;

    B49:

    B50:
        if (x0 == 0) goto B40;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B37;

    B22:
        if (w8 != 0) goto B25;
        if (x0 == 0) goto B40;
        goto B39;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B28:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);
        return;

    B34:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B37:
        if (x0 == 0) goto B40;

    B39:
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowAnother3dmvCutInDetailDialog(MasterAnother3dmvCutIn another3dmvCutIn)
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
        TailCall(Sekai.Another3dmvCutInDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void ShowEpisodeReadConfirmDialog(bool justUnlock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        return;
    }

    private void ShowEpisodeReadConfirmDialogCore(bool justUnlock)
    {
        // Async MoveNext: 1324 bytes, 75 blocks, 24 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetCardStoryScenarioBundleName x1
        // Async call: Sekai.AssetBundleNames.GetCardStoryVoiceBundleName x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Id x1
        // Async call: Sekai.MasterCardEpisodeModel.get_ScenarioId x2
        // Async call: Sekai.ScreenLayerCardDetail.OnClickEpisodeReadConfirmDialogPlayExistVoice x1
        // Async call: Sekai.ScreenLayerCardDetail.OnClickEpisodeReadConfirmDialogPlayNoneVoice x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
        // Generated implementations: 2, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ShowReadEpisodeRewardDialog()
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UIUtility.ShowRewardDialog(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void StoryEndLogCallBack(UserStoryLogSetting setting)
    {
        // Async MoveNext: 976 bytes, 52 blocks, 20 conditional branches.
        // Async call: Sekai.Service.StoryDataService.SendLog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void TweenZoom(bool isZoomIn, TweenCallback onComplete)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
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

    B31:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.Kill(/* … */);
        // cmp w20, #0
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B9;
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);

    B9:
        if (x8 == 0) goto B24;
        // cmp w8, #0
        // cmp w20, #0
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w20 & (1UL << 0)) == 0) goto B14;
        if (x22 == 0) goto B24;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B28;

    B14:

    B28:
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x0 == 0) goto B17;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B17:
        if ((w20 & (1UL << 0)) == 0) goto B21;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.Join);

    B21:
        if (x0 == 0) goto B24;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B24:
        UnresolvedCall();
    }

    private void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x20 == 0) goto B19;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        AssetBundleNames.GetMemberSmallName(/* … */);
        if (x20 == 0) goto B19;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x20 == 0) goto B19;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        AssetBundleNames.GetMemberSmallName(/* … */);
        if (x20 == 0) goto B19;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B19:
        UnresolvedCall();
    }

    private bool UnloadNextScreen()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w9, #2
        if (ArmCondition.LO) goto B15;
        // cmp w8, #0x2d
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #0x4a
        if (ArmCondition.NE) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B39;

    B18:
        UnresolvedCall();
        goto B39;

    B19:
        UnresolvedCall();
        goto B39;

    B20:
        UnresolvedCall();
        goto B39;

    B21:
        UnresolvedCall();
        goto B39;

    B22:
        UnresolvedCall();
        goto B39;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogException(/* … */);

    B37:
        return Result();

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateEpisodeButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UserCardEpisodeModel.IsSkipped;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsEpisodeButton.ViewData>(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsEpisodeButton.Setup(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UserCardEpisodeModel.IsSkipped;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B22;

    B11:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsEpisodeButton.ViewData>(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsEpisodeButton.Setup(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B22:
        CallConstructor<UI.UIPartsEpisodeButton.ViewData>(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.UIPartsEpisodeButton.Setup);

    B16:
        UnresolvedCall();
    }

    private void UpdateIllustChangeButton()
    {
        if (x0 == 0) goto B3;
        _ = CardViewDataBase.CanSwitchIllust;
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

}
