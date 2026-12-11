// Sekai.ScreenLayerCardDetail
namespace Sekai;

class ScreenLayerCardDetail
{
    public ScreenLayerCardDetail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CardIllustZoomAnimator>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ApplyMemorializedDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B7;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        ScreenLayerCardDetail.RefreshIllustSmall(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<CardDetailMemorialViewData>(/* … */);
        UnresolvedCall();
        ScreenLayerCardDetail.UpdateMemorialButtons(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.RequestMemorialAnimationTransition);

    B7:
        UnresolvedCall();
    }

    private void ChangeMemorialAnimationState(bool isAnimated)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B24;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B12:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B24;
        CardDetailMemorialViewData.SetAnimated(/* … */);
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;

    B17:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;

    B20:
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        goto B22;

    B21:

    B22:
        ScreenLayerCardDetail.RequestMemorialAnimationTransition(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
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

    private void CheckAndExecuteMemorialAnimationToggleAPI(Action onFinished)
    {
        // Generated implementations: 1, 60 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w23, w8
        if (ArmCondition.NE) goto B11;

    B10:
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B11:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        CallConstructor<ApiData.UserCardMemorializationAnimationRequest>(/* … */);
        if (x21 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<Api.PutUserCardMemorializationAnimationApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private CardDetailMemorialViewData CreateCardDetailMemorialViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<CardDetailMemorialViewData>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B10;
        CardDetailMemorialViewData.SetAnimated(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private CardMemorialMoviePlayerData CreateMemorialAnimationMovieData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.CardMemorialMovieDataCreator.Create);

    B7:
        return Result();

    B8:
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

    private void ExecuteMemorializationAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        CardMemorialUtility.HasEnoughStorageForMemorialAnimation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<Api.PostUserCardMemorializationApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B9:
        TailCall(Sekai.CardMemorialUtility.ShowStorageShortageDialog);

    B10:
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
        if (ArmCondition.NE) goto B123;
        if ((w8 & (1UL << 0)) != 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B119:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerCardDetail.LoadIllustSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustNormal(/* … */);
        if (x8 == 0) goto B95;
        // cmp w8, #1
        if (ArmCondition.NE) goto B129;
        if ((w8 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B122:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerCardDetail.LoadIllustSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustAfterTraining(/* … */);
        goto B129;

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

    B123:
        if ((w8 & (1UL << 0)) != 0) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B125:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerCardDetail.LoadIllustSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustAfterTraining(/* … */);
        if (x0 == 0) goto B95;
        _ = CardViewDataBase.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B129;
        if ((w8 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B128:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerCardDetail.LoadIllustSmall(/* … */);
        ScreenLayerCardDetail.LoadIllustNormal(/* … */);

    B129:
        ScreenLayerCardDetail.RefreshIllustSmall(/* … */);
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
        if (x0 == 0) goto B95;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B95;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B95;
        UI.CardUnitInfo.Setup(/* … */);
        if (x0 == 0) goto B95;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x8 == 0) goto B95;
        if (x1 == 0) goto B135;
        if (w9 != 0) goto B134;
        UnresolvedCall();

    B134:
        CardUtility.GetTotalPowerBy(/* … */);
        if (x8 == 0) goto B95;
        CardUtility.GetTotalPowerBy(/* … */);
        if (x8 == 0) goto B95;
        CardUtility.GetTotalPowerBy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B74;
        goto B95;

    B135:
        if (w9 != 0) goto B137;
        UnresolvedCall();

    B137:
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

    private void InitializeMemorializationModel()
    {
        ScreenLayerCardDetail.CreateCardDetailMemorialViewData(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerCardDetail.UpdateMemorialButtons);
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
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.LoadIllustSmall);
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
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.LoadIllustSmall);
    }

    private void LoadIllustSmall(string resourceName, Action<Texture2D> onLoaded)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetMemberSmallName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B13:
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
        ScreenLayerCardDetail.RefreshIllustSmall(/* … */);
        if (x0 == 0) goto B8;
        CardSkillInfo.Setup(/* … */);
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        CardDetailMemorialViewData.RefreshAnimatedState(/* … */);

    B14:
        ScreenLayerCardDetail.UpdateMemorialButtons(/* … */);
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;

    B18:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B21:
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.RequestMemorialAnimationTransition);

    B22:
        return;

    B23:
        TailCall(Sekai.ScreenLayerCardDetail.RequestMemorialAnimationTransition);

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
        ScreenLayerCardDetail.RefreshIllustSmall(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.TweenZoom);

    B13:
        UnresolvedCall();
    }

    public void OnClickIllustZoomOut()
    {
        // Generated implementations: 1, 372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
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

    B4:
        return;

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

    private void OnClickMemorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.CardMemorialMissionListDialog.Show);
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

    private void OnCloseEventPointEarnedDialog()
    {
        TailCall(Sekai.ScreenLayerCardDetail.ShowMemorializationNoti);
    }

    private void OnCloseMemorializeResultDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        EventPointEarnedSubWindowDialog.Setup(/* … */);
        return;

    B8:
        TailCall(Sekai.ScreenLayerCardDetail.ShowMemorializationNoti);

    B9:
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
        // Async MoveNext: 2456 bytes, 161 blocks, 59 conditional branches.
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
        // Async call: Sekai.ScreenLayerCardDetail.CreateCardDetailMemorialViewData x1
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
        // Generated implementations: 4, 2604 bytes total.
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
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        ScreenLayerCardDetail.RequestMemorialAnimationTransition(/* … */);
        ScreenLayerCardDetail.UnloadNextScreen(/* … */);
        if (w0 == 0) goto B5;
        ScreenLayerCardDetail.Unload(/* … */);

    B5:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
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
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B15:
        ScreenLayerCardDetail.RefreshIllustSmall(/* … */);
        if (x0 == 0) goto B11;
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
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B15:
        ScreenLayerCardDetail.RefreshIllustSmall(/* … */);
        if (x0 == 0) goto B11;
        _ = CardViewDataBase.CanSwitchIllust;
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishMemorialAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        CardViewDataBase.SetupUserCardData(/* … */);
        ScreenLayerCardDetail.InitializeDisplay(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.CardMemorializeResultSubWindowDialog.Setup);

    B9:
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

    private void OnFinishedMemorialAnimationToggleAPI(APICore<UserCardMemorializationAnimationRequest, SuiteUser> apiCore, Action onFinished)
    {
        if (x1 == 0) goto B4;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B3;

    B3:
        TailCall(CP.SystemUtility.SafeCallback);

    B4:
        UnresolvedCall();
    }

    private void OnFinishedMemorializationAPI(APICore<EmptyRequest, UserCardMemorializationResponse> apiCore)
    {
        // Generated implementations: 1, 284 bytes total.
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
        if (x20 == 0) goto B19;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x21 == 0) goto B19;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        HomeMemberIllustConstants.AddNewMemorialIllusts(/* … */);
        HomeMemberIllustConstants.RefreshHeaderMenuBadge(/* … */);
        if (x0 == 0) goto B19;
        MemorialButton.HideEventPointBalloon(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CardMemorialUtility.PlayCardMemorialAnimationAsync(/* … */);
        if (w8 == 0) goto B14;
        if (x2 != 0) goto B18;
        goto B15;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.CardMemorialMissionListDialog.Show);

    B14:
        UnresolvedCall();
        if (x2 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B19:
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
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x1 == 0) goto B38;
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
        if (ArmCondition.EQ) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;

    B17:
        if (x1 == 0) goto B29;
        if (x0 == 0) goto B29;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B17;
        goto B38;

    B22:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B39;
        ScreenLayerHeader.HeaderSwap(/* … */);

    B39:
        ScreenLayerCardDetail.CreateViewData(/* … */);
        ScreenLayerCardDetail.InitializeDisplay(/* … */);
        ScreenLayerCardDetail.CreateCardDetailMemorialViewData(/* … */);
        UnresolvedCall();
        ScreenLayerCardDetail.UpdateMemorialButtons(/* … */);
        ScreenLayerCardDetail.SetButtonCallback(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.SetupMemorialAnimation);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void OnMemorialAnimationToggleOff()
    {
        TailCall(Sekai.ScreenLayerCardDetail.ChangeMemorialAnimationState);
    }

    private void OnMemorialAnimationToggleOn()
    {
        TailCall(Sekai.ScreenLayerCardDetail.ChangeMemorialAnimationState);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 3332 bytes, 194 blocks, 77 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x2
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: Sekai.ScreenLayerCardDetail.CheckAndExecuteDefaultImageAPI x1
        // Async call: Sekai.ScreenLayerCardDetail.CheckAndExecuteMemorialAnimationToggleAPI x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Async call: System.String.Format x1
        // Generated implementations: 4, 3400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    private UniTask PlayMemorialAnimationAsync()
    {
        // Async MoveNext: 3648 bytes, 246 blocks, 96 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer..ctor x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.SetMoviePlayer x1
        // Async call: Sekai.ScreenLayerCardDetail.CreateMemorialAnimationMovieData x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Deactivate x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.RefreshRenderLayout x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Setup x1
        // Async call: Sekai.UIPartsCardSmallStill.HideThumbnail x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 3688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    private void RefreshIllustSmall()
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
        if (x8 == 0) goto B16;
        // cmp w8, #0
        if (x0 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);

    B14:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    private void RefreshMemorialAnimationPlayState()
    {
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;

    B4:
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B7:
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        TailCall(Sekai.ScreenLayerCardDetail.RequestMemorialAnimationTransition);

    B8:
        return;

    B9:
        TailCall(Sekai.ScreenLayerCardDetail.RequestMemorialAnimationTransition);

    B10:
        UnresolvedCall();
    }

    private void RequestMemorialAnimationTransition(ScreenLayerCardDetail.MemorialAnimationRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 != 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void SetButtonCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UIPartsZoomButton.SetOnClick(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Selectable.set_targetGraphic(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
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
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        goto B20;

    B7:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        MemorialButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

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

    private void SetupMemorialAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B6:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsCardIllustMemorialAnimation.Deactivate);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        TailCall(Sekai.ScreenLayerCardDetail.RequestMemorialAnimationTransition);

    B13:
        UnresolvedCall();
    }

    private void SetupMemorialAnimationToggleState()
    {
        if (x8 == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B3:

    B4:
        if (x0 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    private bool ShouldHideCardOnZoomOut()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // fcmp s3, #0.0
        if (ArmCondition.LS) goto B6;

    B5:
        return Result();

    B6:
        return Result();

    B7:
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

    private void ShowMemorializationNoti()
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
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B8:
        UnresolvedCall();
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

    private UniTask StopMemorialAnimation(bool isDispose)
    {
        // Async MoveNext: 3492 bytes, 223 blocks, 90 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.Detach x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.HideAsync x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: Sekai.UIPartsCardSmallStill.ShowThumbnail x2
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Async call: System.String.Format x2
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Inequality x3
        // Generated implementations: 2, 3504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask StopMemorialAnimationBeforeExitAsync()
    {
        // Async MoveNext: 1220 bytes, 67 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.ScreenLayerCardDetail.RequestMemorialAnimationTransition x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 3, 1248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    private UniTask TransitionMemorialAnimationAsync(ScreenLayerCardDetail.MemorialAnimationRequest request)
    {
        // Async MoveNext: 2268 bytes, 145 blocks, 59 conditional branches.
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TweenZoom(bool isZoomIn, TweenCallback onComplete)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B24;
        CardIllustZoomAnimator.TweenFrontAlpha(/* … */);
        if (x8 == 0) goto B24;
        // cmp w8, #0
        if (w8 == 0) goto B38;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;
        goto B42;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;

    B9:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B41;
        // cmp x10, x9
        goto B42;

    B41:

    B42:
        // cmp w20, #0
        CardIllustZoomAnimator.TweenAnchoredPosition(/* … */);
        CardIllustZoomAnimator.TweenSizeDelta(/* … */);
        if (w8 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;

    B44:
        if (x21 == 0) goto B24;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B48;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B47:

    B48:
        if (x0 == 0) goto B24;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w20 & (1UL << 0)) != 0) goto B50;

    B50:
        CardIllustZoomAnimator.TweenSizeDelta(/* … */);
        if (w9 == 0) goto B56;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B57;

    B52:
        if (x0 == 0) goto B17;

    B16:
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B17:
        if ((w20 & (1UL << 0)) == 0) goto B21;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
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

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B57:
        if (x21 == 0) goto B24;
        _ = UIPartsCardIllustMemorialAnimation.ShrinkScale;
        CardIllustZoomAnimator.TweenMemorialMovie(/* … */);
        if (x0 != 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    private void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleNames.GetMemberSmallName(/* … */);
        if (x20 == 0) goto B19;
        AssetManager.DisposeImmediate(/* … */);
        // cmp w8, #0
        if (ArmCondition.GT) goto B25;

    B30:
        if (x0 == 0) goto B19;
        UIPartsCardSmallStill.Unload(/* … */);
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
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetMemberStillName(/* … */);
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

    private void UpdateMemorialButtons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B34;
        _ = CardDetailMemorialViewData.IsMemorialButtonVisible;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B34;
        _ = CardDetailMemorialViewData.IsMemorialButtonInteractable;
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B34;
        MemorialButton.Show(/* … */);
        if (x0 == 0) goto B34;
        MemorialButton.PlayAnimation(/* … */);
        goto B14;

    B9:
        if (x0 == 0) goto B34;
        MemorialButton.Hide(/* … */);
        if (x0 != 0) goto B21;
        goto B34;

    B12:
        if (x0 == 0) goto B34;
        MemorialButton.ShowAsGrayOut(/* … */);

    B14:
        if (x8 == 0) goto B34;
        if (w21 == 0) goto B20;
        if (x0 == 0) goto B34;
        // cmp w8, #0
        CallIndirect(x9);
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B25;

    B20:
        if (x0 == 0) goto B34;

    B21:
        TailCall(Sekai.UIPartsToggleBase.Hide);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B23:
        if (x0 == 0) goto B34;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);

    B25:
        if (x0 == 0) goto B34;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B32;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B30:
        if (x20 == 0) goto B34;
        // cmp w21, #1
        UnityEngine.Behaviour.set_enabled(/* … */);

    B32:
        if (x0 == 0) goto B34;
        UIPartsToggleBase.Show(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    private ScreenLayerCardDetail.MemorialAnimationRequest get_CurrentMemorialAnimationState()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private bool get_IsPlayingMemorialAnimation()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    private bool get_ShouldPlayMemorialAnimation()
    {
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B6;

    B4:
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

}
