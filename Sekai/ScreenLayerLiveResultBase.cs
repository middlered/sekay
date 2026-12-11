// Sekai.ScreenLayerLiveResultBase
namespace Sekai;

class ScreenLayerLiveResultBase
{
    protected ScreenLayerLiveResultBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChangeLiveResult()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B38;

    B4:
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
        if (x0 == 0) goto B38;

    B6:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x34
        if (ArmCondition.LE) goto B13;
        // cmp w0, #0x4b
        if (ArmCondition.EQ) goto B25;
        // cmp w0, #0x7a
        if (ArmCondition.EQ) goto B22;
        // cmp w0, #0xfb
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 != 0) goto B27;
        goto B38;

    B13:
        // cmp w0, #0x1c
        if (ArmCondition.EQ) goto B19;
        // cmp w0, #0x34
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 != 0) goto B27;
        goto B38;

    B18:
        goto B28;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 != 0) goto B27;
        goto B38;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 != 0) goto B27;
        goto B38;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B38;

    B27:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetResultBackGroundBundleName(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        AssetBundleNames.GetResultBackGroundFileName(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;
        ScreenManager.ShowBackgroundSync(/* … */);

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    protected void CheckFinishedScreenBootDone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected void ForceTransitionToHome()
    {
        // Generated implementations: 2, 268 bytes total.
        ScreenLayer.ScreenBootDone(/* … */);
        ScreenLayer.StartAnimationDone(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private LiveMusicData GetBootLiveMusicData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.LE) goto B25;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 != 0) goto B27;
        goto B20;

    B25:
        if (w8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 != 0) goto B27;
        goto B20;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 != 0) goto B27;
        goto B20;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 != 0) goto B27;
        goto B20;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;

    B27:

    B28:
        return Result();

    B20:
        UnresolvedCall();
    }

    protected UserMusicAchievement[] GetDiffMusicAchievements(UserMusicAchievement[] before, UserMusicAchievement[] after)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x21 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;
        if (x20 == 0) goto B27;
        if (x19 == 0) goto B16;
        goto B32;

    B7:

    B8:
        UnresolvedCall();

    B31:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B2;

    B32:
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;

    B33:
        if (x11 == 0) goto B27;
        if (x1 == 0) goto B27;
        // cmp w11, w12
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B33;
        goto B8;

    B16:
        // cmp w9, #1
        if (ArmCondition.LT) goto B27;
        goto B36;

    B18:
        // cmp w10, w8
        if (ArmCondition.GE) goto B2;

    B36:

    B37:
        if (x13 == 0) goto B27;
        if (x14 == 0) goto B27;
        // cmp w13, w14
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B37;

    B27:
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B27;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);
    }

    public void HideResultTitle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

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

    protected virtual APIErrorHandleActionAssign LiveResultAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B13;
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B14;
        TailJumpIndirect(x3);

    B10:
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    protected virtual APIErrorHandleActionAssign LiveResultAlreadyEndErrorHandler()
    {
        // Generated implementations: 2, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MultiLive.MultiLiveRoomMatchingController.Exist;
        if (w0 == 0) goto B6;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B7;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerLiveResultBase.ShowLiveAlreadyEndDialog(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    protected virtual APIErrorHandleActionAssign LiveResultInvalidLiveErrorHandler(string errorCode)
    {
        // Generated implementations: 1, 88 bytes total.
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

    B2:
        _ = MultiLive.MultiLiveRoomMatchingController.Exist;
        if (w0 == 0) goto B6;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B12;
        if (x24 == 0) goto B13;

    B10:
        if (x20 == 0) goto B16;

    B11:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if (x24 != 0) goto B10;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B16:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ScreenLayerLiveResultBase.GetBootLiveMusicData(/* … */);
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x20 == 0) goto B33;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        EventUtility.GetMasterEventInSession(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B33;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B33;
        ScreenShotCameraController.Setup(/* … */);
        if (x0 == 0) goto B33;
        ScreenShotCameraController.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;
        ScreenManager.ActiveArea(/* … */);
        UnresolvedCall();
        CallConstructor<Service.HonorMissionDataService>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B33;
        OutGameController.PlayBgm(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UserDataManager.GetMusicAchievementsOf(/* … */);
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;
        ScreenManager.ShowLoadingScreen(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    private void OnClickMusicAchievement()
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
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UserDataManager.GetMusicAchievementsOf(/* … */);
        if (x21 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        ScreenLayerLiveResultBase.GetBootLiveMusicData(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B16;
        TailCall(Sekai.MusicAchievementsDialog.SetUp);

    B16:
        UnresolvedCall();
    }

    protected virtual void OnEndScreenShot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B12;

    B7:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B14;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        if (x0 == 0) goto B14;
        ScreenLayerStamp.set_VisibleOpenButton(/* … */);
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B13:
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B14:
        UnresolvedCall();
    }

    public void OnExecuteBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.Events.UnityEvent.Invoke);

    B17:
        return;

    B18:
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
        // Async MoveNext: 1008 bytes, 74 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.OutGameController.PlayBgm x1
        // Async call: Sekai.ScreenLayerLiveResultBase.StopMemorialMovies x1
        // Async call: Sekai.ScreenManager.GetLoadingScreenHoldingCount x1
        // Async call: Sekai.ScreenManager.GetNextUIScreenType x1
        // Async call: Sekai.ScreenManager.ReleaseLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.Service.HonorMissionDataService.StampUseHistory x1
        // Async call: System.Action..ctor x1
        // Async call: System.Delegate.Remove x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected virtual void OnFinishAllScreen()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionEventResult);

    B16:
        if (w8 == 0) goto B19;
        if (x20 == 0) goto B20;

    B18:
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionToHomeWithLoadingCover);

    B19:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionToHomeWithLoadingCover);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w9 == 0) goto B23;

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B22:
        UnresolvedCall();
        if (w9 != 0) goto B21;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    protected virtual void OnProgressEvent()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B10:
        if (x20 == 0) goto B15;

    B11:
        if (x19 == 0) goto B8;

    B12:
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionToHomeWithLoadingCover);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B12;

    B8:
        UnresolvedCall();
    }

    protected void OnPushedOpenProfileButton(long userId)
    {
        // Generated implementations: 4, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B48;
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

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w9 == 0) goto B37;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B10:
        if (w8 == 0) goto B18;

    B11:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B38;
        goto B33;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B14:
        if (x0 == 0) goto B33;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x21 == 0) goto B33;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;

    B38:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B27;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B23:
        if (x0 == 0) goto B33;
        ScreenLayerStamp.set_VisibleOpenButton(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);

    B27:
        if (x0 == 0) goto B33;
        ScreenShotCameraController.SetActive(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        return;

    B33:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected virtual void OnStartScreenShot()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B6:
        ScreenManager.DisableTapScreen(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (x0 == 0) goto B25;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UI.CustomButton.SetActive(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B12:
        if (w8 == 0) goto B18;

    B13:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B26;
        goto B25;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B16:
        if (x20 == 0) goto B25;
        ScreenLayerTouchEffect.EndAllEffect(/* … */);
        if (w8 != 0) goto B13;

    B18:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B26:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B21:
        if (x0 == 0) goto B25;
        TailCall(Sekai.ScreenLayerStamp.set_VisibleOpenButton);

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void SetActiveMusicAchievementButton(bool isActive)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B18;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        if (w20 == 0) goto B16;
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        return;

    B16:
        if (x21 == 0) goto B18;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void SetActiveOverlayButton(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomButton.SetActive);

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

    public void SetActiveProgressButton(bool isActive)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w20 == 0) goto B12;
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        return;

    B12:
        if (x21 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void SetActiveScreenShotButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenShotCameraController.SetActiveScreenShotButton);

    B5:
        UnresolvedCall();
    }

    protected void SetHasActiveEvent(Nullable<int> worldBloomChapterNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;

    B7:
        if (x0 == 0) goto B12;
        MasterEvent.IsPlayableEvent(/* … */);
        goto B9;

    B15:

    B9:

    B10:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetOverlayButtonEvent(Action action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetProgressButtonEvent(Action action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    protected virtual void SetScreenData()
    {
        return;
    }

    public UniTask ShowBondsRankUpDialog()
    {
        // Async MoveNext: 3800 bytes, 243 blocks, 89 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.BondsUtility.GetMasterHonors x1
        // Async call: Sekai.CardUtility.GetMasterCard x1
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacterUnit x2
        // Async call: Sekai.ResultUtility.ShowBondsRankUpDialog x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: System.Action..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Equals x1
        // Generated implementations: 7, 3980 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowDialogIfEventBreakPointMaxed(bool isMaxPointBeforeLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) == 0) goto B4;
        goto B6;

    B4:
        EventBreakTimeUtility.IsEventBreakPointOverMaxValue(/* … */);
        if (w0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B10;
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B11;

    B8:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B12;

    B9:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B9;

    B12:
        UnresolvedCall();

    B13:
        return;
    }

    public UniTask ShowDifficultyUnlockSubWindow()
    {
        // Async MoveNext: 1080 bytes, 59 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ResultUtility.ShowDifficultyUnlockSubWindow x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowInheritLimitStartDialog()
    {
        // Async MoveNext: 1264 bytes, 76 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.EventUtility.ShowInheritLimitStartDialog x1
        // Async call: Sekai.InheritLimitData.Remove x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void ShowLiveAlreadyEndDialog(Action onClick)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public UniTask ShowMusicAchievementsDialog()
    {
        // Async MoveNext: 1568 bytes, 93 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MusicAchievementsDialog.SetUp x1
        // Async call: Sekai.ScreenLayerLiveResultBase.GetBootLiveMusicData x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UserDataManager.GetMusicAchievementsOf x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowNewMusicAchievementsDialog()
    {
        // Async MoveNext: 1356 bytes, 83 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.ResultUtility.CheckNewUserAchievements x1
        // Async call: Sekai.ScreenLayerLiveResultBase.GetBootLiveMusicData x1
        // Async call: Sekai.ScreenLayerLiveResultBase.GetDiffMusicAchievements x1
        // Async call: Sekai.UserDataManager.GetMusicAchievementsOf x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowPlayerRankUpRewardDialog()
    {
        // Async MoveNext: 1312 bytes, 69 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowRankUpSubWindow()
    {
        // Async MoveNext: 1964 bytes, 124 blocks, 50 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ResultUtility.ShowRankUpDialog x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowResultTitle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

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

    public UniTask ShowRewardDialog()
    {
        // Async MoveNext: 1292 bytes, 66 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowUnlockChallengeLiveDialog()
    {
        // Async MoveNext: 1176 bytes, 62 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UIUtility.ShowNewReleaseConditionDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void StopMemorialMovies()
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B24;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B6:
        if (x19 == 0) goto B25;
        _ = Result.ExpReward.DeckCardExpCells;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B13;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B12:
        // cmp x25, x8
        if (ArmCondition.GE) goto B24;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B17:
        if (x20 == 0) goto B25;
        Result.DeckCardExpCell.StopMemorialMovieAsync(/* … */);
        if (w8 == 0) goto B21;
        if (x22 != 0) goto B11;
        goto B22;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B22:
        if (w9 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    protected void TransitionEventResult()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.AddScreen);

    B8:
        UnresolvedCall();
    }

    protected void TransitionToHomeWithLoadingCover(Action transition)
    {
        // Generated implementations: 1, 164 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void UpdateProgressButtonText(string wordKey)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public bool get_HasActiveEvent()
    {
        return Result();
    }

    protected bool get_IsEvent()
    {
        return Result();
    }

    public bool get_IsEventMaintenance()
    {
        return Result();
    }

    protected bool get_IsFreeLive()
    {
        return Result();
    }

    public GameObject get_ResultTitle()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Component.get_gameObject);

    B5:
        UnresolvedCall();
    }

    protected void set_IsEvent(bool value)
    {
        return;
    }

    protected void set_IsEventMaintenance(bool value)
    {
        return;
    }

    protected void set_IsFreeLive(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
