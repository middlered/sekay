// Sekai.Mysekai.ScreenLayerMysekaiVisitTop
namespace Sekai.Mysekai;

class ScreenLayerMysekaiVisitTop
{
    public ScreenLayerMysekaiVisitTop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTaskVoid DestroyAvatar()
    {
        // Async MoveNext: 956 bytes, 58 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UIParts3DViewerBase.HideModelTexture x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Dispose()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Kill(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.Dispose(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private UniTask<bool> ExecuteGetModuleMaintenance(bool throughMultiMaintenance = false)
    {
        // Async MoveNext: 1212 bytes, 60 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.ExecuteGetModuleMaintenance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask GoToModelRoom()
    {
        // Async MoveNext: 1028 bytes, 47 blocks, 17 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiVisitTop.ExecuteGetModuleMaintenance x1
        // Async call: Sekai.Mysekai.VisitModelRoomSelectDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 5, 1628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask GoToOtherMysekai()
    {
        // Async MoveNext: 860 bytes, 40 blocks, 15 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowJoinRandomMysekaiVisitDialog x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiVisitTop.ExecuteGetModuleMaintenance x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 880 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        ScreenLayer.OnBoot(/* … */);
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ScreenLayerMysekaiVisitTop.Dispose(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        TailCall(Sekai.ScreenLayer.OnExited);
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B9:
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
    }

    private void OnMatchingSuccess(bool showsWarpEffect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B10:
        UnresolvedCall();
    }

    private void OnTapButton(ButtonActionType buttonActionType)
    {
        // cmp w1, #5
        if (ArmCondition.HI) goto B12;
        TailJumpIndirect(x10);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B11;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.ShowMysekaiHousingCompetition);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B12:
        return;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.ShowMysekaiHousingCompetitionBackNumber);
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.ChangeActiveMultiPlayUI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.ChangeActiveMultiPlayUI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;

    B6:
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        TailCall(Sekai.ScreenLayer.OnWillExit);

    B14:
        UnresolvedCall();
    }

    private UniTask SetupAsync()
    {
        // Async MoveNext: 2540 bytes, 126 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.DOTween.To x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x2
        // Async call: Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ChangeActiveMultiPlayUI x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiVisitTop.SetupNewArrivalBackNumberNoticeBalloon x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.TutorialUtility.ShowTutorialSlideByType x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 6, 2900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupAvatar()
    {
        // Async MoveNext: 1740 bytes, 113 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UIParts3DAvatarViewer.PlayMotion x1
        // Async call: Sekai.UIParts3DAvatarViewer.SetupCurrentAvatar x1
        // Async call: Sekai.UIParts3DViewerBase.HideModelTexture x1
        // Async call: Sekai.UIParts3DViewerBase.Initialize x1
        // Async call: Sekai.UIParts3DViewerBase.RotateX x1
        // Async call: Sekai.UIParts3DViewerBase.SetCameraCullingMask x1
        // Async call: Sekai.UIParts3DViewerBase.ShowModelTexture x1
        // Async call: Sekai.UIParts3DViewerBase.set_VisibleShadow x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: UnityEngine.LayerMask.op_Implicit x1
        // Generated implementations: 4, 1772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupBG()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x23 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B11;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B6;

    B9:
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetLoops<object>);

    B11:
        UnresolvedCall();
    }

    private void SetupNewArrivalBackNumberNoticeBalloon()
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

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B5:
        if (w8 == 0) goto B28;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        _ = Mysekai.Notification.NotificationStore.Instance;
        if (x0 == 0) goto B33;
        Mysekai.Notification.NotificationStore.PeekOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.DateTime.ToString(/* … */);
        if (x21 == 0) goto B33;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B20:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B33;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B33;
        goto B32;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B30:
        if (x20 == 0) goto B33;

    B32:
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask SetupPlayerViewerAsync()
    {
        // Async MoveNext: 1240 bytes, 71 blocks, 30 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiVisitTop.SetupBG x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 1252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowFindPlayerIdDialog()
    {
        // Async MoveNext: 972 bytes, 48 blocks, 17 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiVisitTop.ExecuteGetModuleMaintenance x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 1444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowMysekaiHousingCompetition()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.ShowMysekaiHousingCompetition);
    }

    private void ShowMysekaiHousingCompetitionBackNumber()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.ShowMysekaiHousingCompetitionBackNumber);
    }

    public UniTask ShowVisitListDialog()
    {
        // Async MoveNext: 860 bytes, 46 blocks, 17 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiVisitListDialog.Setup x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiVisitTop.ExecuteGetModuleMaintenance x1
        // Async call: Sekai.ScreenManager.InstantiateDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 872 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
