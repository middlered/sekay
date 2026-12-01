// Sekai.LiveOutUIController
namespace Sekai;

class LiveOutUIController
{
    public LiveOutUIController()
    {
        TailCall(System.Object..ctor);
    }

    public void CloseMultiLiveWaitingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B13;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Initialize(LivePlayMode playMode, Camera baseCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void Instantiate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.SetBaseCamera(/* … */);
        return;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        goto B6;

    B11:
        UnresolvedCall();
    }

    public void InstantiateIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        TailCall(Sekai.LiveOutUIController.Instantiate);
    }

    public void PlayLiveTransition(Action onFinished)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        LiveOutUIController.Instantiate(/* … */);

    B5:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        goto B3;
    }

    public void ShowConfirmRetireDialog(Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public void ShowConfirmRetryDialog(Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public void ShowConsecutiveAutoLiveConfirmRetireDialog(Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public void ShowConsecutiveAutoLivePauseDialog(Action onClickResume, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B3:
        LiveOutUIController.Instantiate(/* … */);

    B4:
        TailCall(Sekai.AutoLiveUtility.ShowConsecutiveAutoLivePauseDialog);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        goto B4;
    }

    public void ShowDisconnectDialog(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public void ShowFailedDialog(Action onClickOK, Action onClickCancel, Action onClickRetry, LiveTournamentMode tournamentMode = (LiveTournamentMode)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B2:
        if (w8 == 0) goto B13;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        LiveOutUIController.Instantiate(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.LiveFailedDialog.Setup);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B13:
        UnresolvedCall();
        goto B3;

    B14:
        UnresolvedCall();
    }

    public void ShowLoseByDisconnectDialog(Action onClickOk)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B3:
        LiveOutUIController.Instantiate(/* … */);

    B4:
        TailCall(Sekai.RankMatchUtility.ShowWarnPenaltyDialog);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        goto B4;
    }

    public void ShowMultiLiveWaitingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B2:
        if (w8 == 0) goto B12;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B4:
        if (w8 == 0) goto B14;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B13:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void ShowMusicScoreMakerFullComboCheckPauseDialog(Action onClickResume, Action onClickReturnToEditor, Action onClickRetry)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B2:
        if (w8 == 0) goto B13;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        LiveOutUIController.Instantiate(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        return;

    B11:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B13:
        UnresolvedCall();
        goto B3;

    B14:
        UnresolvedCall();
    }

    public void ShowMusicScoreMakerFullComboFailedDialog(Action onClickReturnToEditor, Action onClickRetry)
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B2:
        if (w8 == 0) goto B22;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        LiveOutUIController.Instantiate(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        if (x0 == 0) goto B19;
        CommonMultiButtonDialog.GetButton(/* … */);
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        CommonMultiButtonDialog.GetButton(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        UI.UIPartsCommonButton.SetPrimary(/* … */);

    B19:
        return;

    B20:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B22:
        UnresolvedCall();
        goto B3;

    B23:
        UnresolvedCall();
    }

    public void ShowMusicScoreMakerFullComboSuccessDialog(Action onClickReturnToEditor, Action onClickRetry, Action onClickProceedToPublish)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B2:
        if (w8 == 0) goto B18;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        LiveOutUIController.Instantiate(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        if (x0 == 0) goto B15;
        CommonMultiButtonDialog.GetButton(/* … */);
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        UI.UIPartsCommonButton.SetPrimary(/* … */);

    B15:
        return;

    B16:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B18:
        UnresolvedCall();
        goto B3;

    B19:
        UnresolvedCall();
    }

    public void ShowMusicScoreMakerTestPlayFinishDialog(Action onClickRetry, Action onClickFinish)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public void ShowMusicScoreMakerTestPlayPauseDialog(Action onClickResume, Action onClickReturnToEditor, Action onClickRetry)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B2:
        if (w8 == 0) goto B12;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        LiveOutUIController.Instantiate(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.ShowMultiButtonDialog<object>);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B12:
        UnresolvedCall();
        goto B3;

    B13:
        UnresolvedCall();
    }

    public void ShowMusicVideoPauseDialog(MusicVideoFromEnter musicVideoFromEnter, Action onClickOK, Action onClickCancel, Action onClickClose)
    {
        // Generated implementations: 3, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B34;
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

    B34:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B6:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B12;

    B7:
        // cmp w21, #1
        if (ArmCondition.NE) goto B13;
        goto B21;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        LiveOutUIController.Instantiate(/* … */);
        // cmp w21, #2
        if (ArmCondition.NE) goto B7;

    B12:
        goto B21;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B15:
        if (w8 == 0) goto B30;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);

    B21:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        if (x0 == 0) goto B32;
        MusicVideoPoseDialog.SetOnCloseExternal(/* … */);
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B32:
        UnresolvedCall();
    }

    public void ShowPauseDialog(Action onClickResume, Action onClickCancel, Action onClickRetry)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B2:
        if (w8 == 0) goto B12;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        LiveOutUIController.Instantiate(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.ShowMultiButtonDialog<object>);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B12:
        UnresolvedCall();
        goto B3;

    B13:
        UnresolvedCall();
    }

    public void ShowSkipDialog(Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public void ShowTutorialDialog(Action onFinished)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B12;
        goto B14;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        LiveOutUIController.Instantiate(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B12:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.LiveTutorialDialog.Setup);

    B14:
        UnresolvedCall();
    }

    private bool get_ExistsInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

}
