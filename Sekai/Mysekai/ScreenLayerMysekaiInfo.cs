// Sekai.Mysekai.ScreenLayerMysekaiInfo
namespace Sekai.Mysekai;

class ScreenLayerMysekaiInfo
{
    static ScreenLayerMysekaiInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public ScreenLayerMysekaiInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask ChangePage(int index)
    {
        // Async MoveNext: 2008 bytes, 113 blocks, 49 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfo.RefreshTab x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 2020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeInPage(int index, CancellationToken ct)
    {
        // Async MoveNext: 1016 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeInAsync x1
        // Generated implementations: 2, 1028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeOutPage(int index, CancellationToken ct)
    {
        // Async MoveNext: 1016 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeOutAsync x1
        // Generated implementations: 2, 1028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private float GetMovePageInterval()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.ParticleSystem.duration;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private UniTask LoadAssetBundle()
    {
        // Async MoveNext: 868 bytes, 38 blocks, 14 conditional branches.
        // Async call: Sekai.AssetBundleUtility.LoadOrDownload_Old x1
        // Generated implementations: 2, 880 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void MoveNextPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w9, w8
        if (ArmCondition.GE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.PlaySEOneShot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B12:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask MoveNextPageAsync(int prevIndex, int nextIndex, CancellationToken ct)
    {
        // Async MoveNext: 1528 bytes, 96 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x3
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeInOnNextAsync x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeOutOnNextAsync x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.ParticleSystem.get_duration x1
        // Generated implementations: 2, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void MovePrevPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        if (ArmCondition.LE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PlaySEOneShot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask MovePrevPageAsync(int prevIndex, int nextIndex, CancellationToken ct)
    {
        // Async MoveNext: 1528 bytes, 96 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x3
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeInOnPrevAsync x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeOutOnPrevAsync x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.ParticleSystem.get_duration x1
        // Generated implementations: 2, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetMysekaiRoomAcceptUserType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask OnBootAsync(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnChangeFpsToggle(int quality)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiQualitySettings.SetFpsQuality);

    B5:
        UnresolvedCall();
    }

    private void OnChangeImageQualityToggle(int quality)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiQualitySettings.SetImageQuality);

    B5:
        UnresolvedCall();
    }

    private void OnChangeMysekaiConvertFixtureNotificationTypeToggle(int MysekaiConvertFxitureNotificationType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnChangeVisitSettingToggle(int mysekaiRoomAcceptUserType)
    {
        return;
    }

    private void OnClickBulkHarvestTargetSettingButton()
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B2;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        TailCall(Sekai.Mysekai.BulkHarvestTargetSettingDialog.Show);

    B2:
        UnresolvedCall();
    }

    private void OnClickRankInfoButton()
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
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiRankListDialog.Setup);

    B8:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        ScreenLayer.OnExitStart(/* … */);
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiMultiplayController.ChangeVisitType(/* … */);
        TailCall(Sekai.ScreenLayer.OnExited);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.OnFinishStartAnimation(/* … */);
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnFlick(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B6;
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B3;
        Mysekai.ScreenLayerMysekaiInfo.MoveNextPage(/* … */);

    B3:
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInfo.MovePrevPage);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInfo.Setup);
    }

    private void OnNoteTabSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask PlayNextPageParticleAsync(CancellationToken ct)
    {
        // Async MoveNext: 788 bytes, 36 blocks, 13 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.UIParticleExtensions.PlayAsync x1
        // Generated implementations: 2, 800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayPrevPageParticleAsync(CancellationToken ct)
    {
        // Async MoveNext: 788 bytes, 36 blocks, 13 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.UIParticleExtensions.PlayAsync x1
        // Generated implementations: 2, 800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshArrowButton()
    {
        if (x0 == 0) goto B4;
        // cmp w8, #0
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        // cmp w9, w8
        TailCall(Sekai.UI.CustomButton.SetActive);

    B4:
        UnresolvedCall();
    }

    private void RefreshTab()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    private void Setup()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiInfo.SetupTexture(/* … */);
        Mysekai.ScreenLayerMysekaiInfo.SetupParticle(/* … */);
        Mysekai.ScreenLayerMysekaiInfo.SetupPageFlick(/* … */);
        Mysekai.ScreenLayerMysekaiInfo.SetupTab(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Mysekai.ScreenLayerMysekaiInfo.SetupArrowButton(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInfo.SetupPage);

    B4:
        UnresolvedCall();
    }

    private void SetupArrowButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x0 == 0) goto B6;
        // cmp w8, #0
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        // cmp w9, w8
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        UnresolvedCall();
    }

    private void SetupBootData(ScreenLayerMysekaiInfoBootData bootData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void SetupPage()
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
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.MysekaiInfoRankPage.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UserDataManager.GetMysekaiRoomAcceptUserType(/* … */);
        if (x20 == 0) goto B15;
        Mysekai.MysekaiInfoOption1Page.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        Mysekai.MysekaiInfoOption1Page.SetupImageQualityToogle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        Mysekai.MysekaiInfoOption1Page.SetupMysekaiFpsQualityToogle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        Mysekai.MysekaiInfoOption1Page.SetupConvertFixtureNotificationToogle(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        Mysekai.MysekaiInfoOption1Page.SetupBulkHarvestTargetSetting(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiInfoOption1Page.SetVoiceDLButtonState);

    B15:
        UnresolvedCall();
    }

    private void SetupPageFlick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B7:
        UnresolvedCall();
    }

    private void SetupParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        Coffee.UIExtensions.UIParticle.Stop(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallIndirect(x8);
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        Coffee.UIExtensions.UIParticle.Stop(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupRankInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInfo.RefreshTab);

    B4:
        UnresolvedCall();
    }

    private void SetupTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B12;

    B6:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B12;
        Mysekai.MysekaiInfoRankPage.SetupFilmImage(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiInfoRankPage.SetupTapeImage);

    B12:
        UnresolvedCall();
    }

    private bool get_IsAbleToMoveNextPage()
    {
        if (x8 == 0) goto B5;
        // cmp w9, w8
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool get_IsAbleToMovePrevPage()
    {
        // cmp w8, #0
        return Result();
    }

}
