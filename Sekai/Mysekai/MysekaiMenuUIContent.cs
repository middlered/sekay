// Sekai.Mysekai.MysekaiMenuUIContent
namespace Sekai.Mysekai;

class MysekaiMenuUIContent
{
    public MysekaiMenuUIContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static void CacheHomeButtonEvent(TutorialSetupHomeButtonEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    private void CloseMultiplayUIAllSelectorAndShowButtonList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.CloseAllSelectorAndShowButtonList);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void EnableMenuButton(bool isEnable)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void EnableSiteMap(bool isEnable)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void HideBackButton()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void HideWorldMapButton()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnClickLeaveMysekai()
    {
        // Generated implementations: 2, 312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 == 0) goto B15;

    B25:
        if (w8 == 0) goto B29;
        if (x20 == 0) goto B9;

    B27:
        if (w8 == 0) goto B31;

    B28:
        if (x21 != 0) goto B35;
        goto B32;

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B9:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B31:
        UnresolvedCall();
        if (x21 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B35:
        TailCall(Sekai.Mysekai.MysekaiLeaveConfirmDialog.Show);

    B36:
        CallIndirect(x9);
        if (x8 != 0) goto B25;

    B15:
        UnresolvedCall();
    }

    private UniTask OnClickMission()
    {
        // Async MoveNext: 1040 bytes, 65 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.HarvestUserDataManager.WaitHarvestSync x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiMenuUIContent.CloseMultiplayUIAllSelectorAndShowButtonList x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickScreenShotButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        TailCall(Sekai.MysekaiScreenShotUtility.OnClickScreenShotButton);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B20:
        UnresolvedCall();
    }

    private void OnClickSiteMap()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Mysekai.MysekaiMenuUIContent.CloseMultiplayUIAllSelectorAndShowButtonList(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        Mysekai.MysekaiMenuUIContent.CloseMultiplayUIAllSelectorAndShowButtonList(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnClickUIDisableButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.SetScreenShotMode(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B12;

    B7:
        TailJumpIndirect(x2);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Mysekai.MysekaiUtility.ResetScreenShotMode(/* … */);
        if (x8 == 0) goto B13;
        if (x8 != 0) goto B7;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        UserDataManager.RemoveMysekaiMissionHandler(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B6:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        UserDataManager.AddMysekaiMissionHandler(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B6:
        UnresolvedCall();
    }

    private void OnReceiveGestureInput(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        Mysekai.MysekaiMenuUIContent.SetCallbackUIDisableButton(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.ShowScreenShotButtonOnUIDisabled);
    }

    private void OnReceiveJoyStickInput(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        Mysekai.MysekaiMenuUIContent.SetCallbackUIDisableButton(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.ShowScreenShotButtonOnUIDisabled);
    }

    private void OnReceiveTutorialSetupHomeButton(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B11;

    B5:
        return;

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B10:
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.SetupUseTutorialUIParts);
    }

    private void OnUIScreenShotButtonOnly(MysekaiEventDataBase eventData)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        Mysekai.MysekaiMenuUIContent.SetCallbackUIDisableButton(/* … */);
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        // cmp x9, x8
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B16:
        if (x0 != 0) goto B20;
        goto B40;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B19:
        if (x0 == 0) goto B40;

    B20:
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        // cmp x9, x8
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B23:
        if (x0 == 0) goto B40;

    B37:
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        Mysekai.MysekaiMenuUIContent.SetCallbackOnScreenShotOnlyMode(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B31;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TailCall(Sekai.Mysekai.MysekaiUtility.HideMysekaiOwnerProfileButton);

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B39:
        if (x0 != 0) goto B37;

    B40:
        UnresolvedCall();
    }

    public void RefreshMissionContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiMissionUtility.IsAllCompleted(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B17;

    B6:
        Mysekai.MysekaiMissionUtility.CreateRecommendViewData(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.MysekaiMissionUtility.IsChildMissionAllAchieved(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B24;
        _ = ClientConfig.Mysekai.MissionSecretShop;
        // cmp w21, w0
        if (ArmCondition.NE) goto B12;
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B12:
        Mysekai.MysekaiMissionUtility.IsChildMissionReceiveAvailable(/* … */);
        if (x19 == 0) goto B20;
        Mysekai.MysekaiMissionHomePanel.UpdateContent(/* … */);
        goto B17;

    B14:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B42;

    B19:
        UnresolvedCall();
        goto B42;

    B20:
        UnresolvedCall();
        goto B42;

    B21:
        UnresolvedCall();
        goto B42;

    B22:
        UnresolvedCall();
        goto B42;

    B23:
        UnresolvedCall();
        goto B42;

    B24:
        UnresolvedCall();
        goto B42;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        TailCall(CP.LogUtility.LogException);

    B41:
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ResetCachedButtonEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    private void ResetCameraStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FieldCamera.ResetCameraSetting);

    B5:
        UnresolvedCall();
    }

    private void SetCallbackOnScreenShotOnlyMode()
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B17;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B17:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B8:
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        Mysekai.MysekaiMenuUIContent.UIDisableTweenOnScreenShotButtonOnly(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B15:
        UnresolvedCall();
    }

    private void SetCallbackUIDisableButton(bool shows)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, #2
        if (ArmCondition.NE) goto B5;
        goto B9;

    B5:

    B9:
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B8:
        UnresolvedCall();
    }

    public void SetInteractableMenuButton(bool isInteractable)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B3:
        UnresolvedCall();
    }

    public void SetInteractableMissionButton(bool isInteractable)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B3:
        UnresolvedCall();
    }

    public void SetInteractableSiteMap(bool isInteractable)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B3:
        UnresolvedCall();
    }

    public void SetOnClickBackButton(Action onClickBackButton)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void Setup(MysekaiMenuUIContent.ContentData contentData)
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
        Mysekai.MysekaiMenuUIContent.RefreshMissionContent(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B33;
        // cmp w9, #1
        if (ArmCondition.NE) goto B46;
        goto B47;

    B46:

    B47:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B33;
        // cmp w9, #1
        if (ArmCondition.NE) goto B51;
        goto B52;

    B51:

    B52:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        HomeAreaInfo.SetAreaName(/* … */);
        if (x0 == 0) goto B33;
        HomeAreaInfo.FadeIn(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Mysekai.MysekaiMenuUIContent.SetupUseTutorialUIParts(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B33;
        // cmp w8, #2
        if (ArmCondition.NE) goto B38;
        if (x0 == 0) goto B33;
        TailCall(Sekai.EventBreakTimeController.Initialize);

    B38:
        if (x0 == 0) goto B33;
        EventBreakTimeController.HideGauge(/* … */);
        if (x0 == 0) goto B33;
        TailCall(Sekai.EventBreakTimeController.StopUpdate);

    B33:
        UnresolvedCall();
    }

    private void SetupUseTutorialUIParts()
    {
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B3:
        if (x8 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B30:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B16:
        return;

    B17:
        Mysekai.MysekaiTutorialUtility.CanUseTutorialMissionPanel(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiTutorialUtility.CanUseTutorialSiteMapButton(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B22:
        UnresolvedCall();
    }

    public void ShowBackButton()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void ShowMenu()
    {
        if (x8 == 0) goto B2;
        DialogUtility.ShowMysekaiMenu(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    private void ShowScreenShotButtonOnUIDisabled(bool show)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        // cmp w20, #0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = UnityEngine.CanvasGroup.alpha;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (w20 == 0) goto B9;
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.UIDisableTweenOnScreenShotButtonOnly);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ShowWorldMapButton()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SwitchScreenShotButtonOnUIDisabled(bool show)
    {
        Mysekai.MysekaiMenuUIContent.SetCallbackUIDisableButton(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.ShowScreenShotButtonOnUIDisabled);
    }

    private void UIDisableTweenOnScreenShotButtonOnly()
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (w8 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiUtility.HideMysekaiOwnerProfileButton);

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HideMysekaiOwnerProfileButton);
    }

    public void VisibleMissionPanel(bool isVisible)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public MysekaiCustomButton get_MapButton()
    {
        return Result();
    }

    public MysekaiMissionHomePanel get_MissionPanel()
    {
        return Result();
    }

    public static bool get_TutorialEnableEdit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.CanUseTutorialSiteEditButton);
    }

    public static bool get_TutorialEnableMap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.CanUseTutorialSiteMapButton);
    }

    public static bool get_TutorialEnableMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.CanUseTutorialMissionPanel);
    }

}
