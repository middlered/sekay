// Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter
namespace Sekai.Mysekai;

class ScreenLayerMysekaiPhotoShotPresenter
{
    public ScreenLayerMysekaiPhotoShotPresenter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeView(ScreenLayerMysekaiPhotoShotPresenter.ViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        // cmp w19, #1
        if (ArmCondition.EQ) goto B9;
        if (w19 != 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        return;

    B9:
        Mysekai.ScreenLayerMysekaiPhotoShotPresenter.OnBackUIScreenOverrideInFrameSelect(/* … */);
        return;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x20 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B15;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiPhotoShotView.Dispose(/* … */);

    B24:
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B15;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiPhotoShotAnimation.Dispose(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotView.Dispose);

    B15:
        UnresolvedCall();
    }

    private void DisposeAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
    }

    private void HideAll()
    {
        if (x0 == 0) goto B9;
        Mysekai.MysekaiPhotoShotView.Hide(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B9:
        UnresolvedCall();
    }

    public UniTask HidePhotoSaveAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 860 bytes, 48 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.MysekaiPhotoSaveAnimation.Dispose x1
        // Async call: Sekai.Mysekai.MysekaiPhotoSaveAnimation.HideAsync x1
        // Generated implementations: 2, 872 bytes total.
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

    public UniTask InitializeAsync(Action<int> onSelectAvatarMotion, Action onShowSelectPhotoEffectDialog, Action<float> onAdjustDof, Action<int, string> onSavePhoto)
    {
        // Async MoveNext: 1148 bytes, 66 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.HideAll x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.LoadAssetBundle x1
        // Generated implementations: 2, 1160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void LoadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnAdjustDof(float value)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnBackUIScreenOverrideInFrameSelect()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnOpenPhotoAlbum()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumUtility.TryShowPhotoAlbumScreen);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumUtility.TryShowPhotoAlbumScreen);
    }

    private void OnPhotoShot(Texture2D texture)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.ChangeView);

    B3:
        UnresolvedCall();
    }

    private void OnSavePhoto(int photoFilmId, string encodePhotoTexture)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnSelectAvatarMotion(int motionId)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnShowSelectPhotoEffectDialog()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public UniTask PlayPhotoSaveAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 3708 bytes, 243 blocks, 119 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Sekai.Mysekai.MysekaiPhotoSaveAnimation.Hide x1
        // Async call: Sekai.Mysekai.MysekaiPhotoSaveAnimation.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoSaveAnimation.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoSaveAnimation.ShowAsync x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Generated implementations: 2, 3720 bytes total.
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

    public void Setup()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.ChangeView);
    }

    private UniTask SetupViewStateMachineAsync()
    {
        // Async MoveNext: 1796 bytes, 77 blocks, 28 conditional branches.
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Add x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiPhotoFrameSelectState..ctor x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotState..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSelectFrameView.SetupAsync x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x3
        // Generated implementations: 2, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowCallCharacterTutorialGuideIfNeeded()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B3;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B3:
        return;

    B10:
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotView.ShowCallCharacterTutorialGuide);

    B7:
        UnresolvedCall();
    }

    public UniTask ShowPhotoShotSaveCompleteDialogAsync(CancellationToken ct)
    {
        // Async MoveNext: 1208 bytes, 51 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowUnSaveDialog()
    {
        // Generated implementations: 1, 160 bytes total.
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
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.DialogBase.add_OnClose);

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        return;
    }

}
