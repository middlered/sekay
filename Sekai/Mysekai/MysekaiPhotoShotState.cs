// Sekai.Mysekai.MysekaiPhotoShotState
namespace Sekai.Mysekai;

class MysekaiPhotoShotState
{
    public MysekaiPhotoShotState(MysekaiPhotoShotView photoShotView, AssetBundleLoader assetBundleLoader, Action<int> onSelectAvatarMotion, Action onShowSelectPhotoEffectDialog, Action onShowPhotoAlbum, Action<float> onAdjustDof, Action<Texture2D> onPhotoShot, bool enableCallCharacterTutorialGuide)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (x26 == 0) goto B9;
        Mysekai.MysekaiPhotoShotState.SetupPhotoShotEditStateMachine(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B11;
        // cmp w20, #1
        Mysekai.MysekaiPhotoShotView.Setup(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        goto B10;

    B9:
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotView.Dispose);

    B5:
        UnresolvedCall();
    }

    private void HidePlayerHUD()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        Mysekai.MysekaiPhotoShotState.RefreshPhotoShotEditState(/* … */);
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        _ = Rendering.Mysekai.MysekaiCameraCaptureBridge.DofIntensity;
        if (x20 != 0) goto B7;
        goto B13;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        _ = Rendering.Mysekai.MysekaiCameraCaptureBridge.DofIntensity;
        if (x20 == 0) goto B13;

    B7:
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiPhotoShotView.UpdateRemainFilmCount(/* … */);
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B13:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    private void OnSwitchEditMode(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B5;
        if (w8 == 0) goto B9;
        Mysekai.MysekaiPhotoShotUtility.IsValidToTripodMode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x20 == 0) goto B15;
        Mysekai.MysekaiPhotoShotState.RefreshPhotoShotEditState(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
        Mysekai.MysekaiPhotoShotUtility.IsValidToTripodMode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (w8 == 0) goto B14;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.ShowInvalidToTripodModeDialog);

    B14:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.ShowInvalidToTripodModeDialog);

    B15:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        UnresolvedCall();
    }

    private void RefreshPhotoShotEditState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B14;

    B11:
        if (x0 == 0) goto B15;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B13:

    B14:
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
    }

    private void SetupPhotoShotEditStateMachine()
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
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void ShowCallCharacterTutorialGuide()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotView.ShowCallCharacterTutorialGuide);

    B2:
        UnresolvedCall();
    }

    private void ShowPlayerHUD()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

}
