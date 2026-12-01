// Sekai.ScreenLayerStoryCategorySelect
namespace Sekai;

class ScreenLayerStoryCategorySelect
{
    public ScreenLayerStoryCategorySelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void OnApiCallBack(APICore<EmptyRequest, UserStoryRecommendResponse> apiCore)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x20 == 0) goto B28;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B29;
        goto B24;

    B23:
        StoryRecommendButton.Setup(/* … */);
        if (x8 == 0) goto B28;

    B24:
        // cmp x22, x9
        if (ArmCondition.GE) goto B30;
        // cmp x22, x9
        if (ArmCondition.GE) goto B26;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        // cmp x22, x9
        if (ArmCondition.HS) goto B31;
        if (x21 == 0) goto B28;
        _ = UserStoryRecommendResponse.UserStoryRecommend.StoryType;
        _ = UserStoryRecommendResponse.UserStoryRecommend.ReasonType;
        _ = UserStoryRecommendResponse.UserStoryRecommend.Category;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 != 0) goto B23;
        goto B28;

    B26:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B24;

    B28:
        UnresolvedCall();

    B29:
        // cmp w8, #0
        if (ArmCondition.GT) goto B28;

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 336 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B19:
        if (x0 != 0) goto B22;
        goto B16;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B22:
        OutGameController.PlayBgm(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        AssetManager.LoadAssetBundleAsync(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B25:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnClickMainAndEventStoryButton()
    {
        TailCall(Sekai.EventUtility.CheckMainAndEventStoryDownloadAndChangeScreen);
    }

    private void OnClickSideStoryButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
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

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnGetUserStoryRecommendAsync()
    {
        // Async MoveNext: 1140 bytes, 55 blocks, 20 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetUserStoryRecommendAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        StoryUtility.CheckUnreadUnitStory(/* … */);
        EventUtility.CheckNewArchiveEvent(/* … */);
        if (x8 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.CheckUnreadArchiveEventStory(/* … */);
        TailCall(Sekai.ScreenLayerStoryCategorySelect.SetButtonCallback);

    B9:
        UnresolvedCall();
    }

    private void OnRecommendStoryBannerClick(UIPartStoryBanner banner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UIPartStoryBanner.ViewData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        CallConstructor<LinkClickLogService>(/* … */);
        if (x0 == 0) goto B14;
        UIPartStoryBanner.ViewData.GetStoryType(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B14;
        UIPartStoryBanner.ViewData.GetStoryId(/* … */);
        if (x21 == 0) goto B14;
        LinkClickLogService.PostRecommendStoryLinkClickLog(/* … */);
        if (x8 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        ScreenLayerStoryCategorySelect.PushUnitScreen(/* … */);

    B11:
        return;

    B12:
        if (x8 == 0) goto B14;
        EventUtility.CheckEventDownloadAndChangeScreen(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PushUnitScreen(UIPartStoryBanner banner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B16;
        if (x21 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void SetButtonCallback()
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
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetNewBadge()
    {
        StoryUtility.CheckUnreadUnitStory(/* … */);
        EventUtility.CheckNewArchiveEvent(/* … */);
        if (x8 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
