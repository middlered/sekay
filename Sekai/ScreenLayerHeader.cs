// Sekai.ScreenLayerHeader
namespace Sekai;

class ScreenLayerHeader
{
    public ScreenLayerHeader()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ActiveBlockListButton(long userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        BlockListButton.UpdateStatus(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void ActiveCommunityReportButton(Action onClick, long userId)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Sekai.ScreenLayerHeader.EnabledCommunityReportButton);

    B9:
        UnresolvedCall();
    }

    public void ActiveFriendButton(Action onClick)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = FriendButtonForEachStatus.OnClick;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B9;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B9:
        UnresolvedCall();
    }

    public void ActiveIdCopyButton(Action onClick)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B9:
        UnresolvedCall();
    }

    private void AlphaCanvasGroup(CanvasGroup canvasGroup, float endValue, TweenCallback onComplete)
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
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
        if (x21 == 0) goto B8;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        ScreenLayerHeader.KillAlphaCanvasGroupAnimation(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.CanvasGroup.alpha;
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
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B8:
        UnresolvedCall();
    }

    private void AlphaScreenName(float endValue, TweenCallback onComplete)
    {
        // Generated implementations: 2, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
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

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.Kill(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.CanvasGroup.alpha;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B7:
        UnresolvedCall();
    }

    private void CacheScreenDisplayHidePosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B3:
        return;

    B8:
        UnresolvedCall();
    }

    public void CallEventChangeFriendStatus(long userId, bool canRequest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x0 == 0) goto B10;
        FriendButtonForEachStatus.Refresh(/* … */);
        // cmp w20, #3
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B10;
        goto B8;

    B6:
        if (x0 == 0) goto B10;
        // cmp w20, #0

    B8:
        FriendButtonForEachStatus.set_Enable(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private IEnumerator CheckMenuDialog()
    {
        // Generated implementations: 6, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IScreenInOutAnim CreateSlideInOutAnimation(Vector3 start, Vector3 target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void DeactiveBlockListButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void DeactiveFriendButton()
    {
        if (x0 == 0) goto B5;
        _ = FriendButtonForEachStatus.OnClick;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void DeactiveIdCopyButton()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void DestroyScreenInOutAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B19;

    B8:
        return;

    B9:

    B19:
        CallIndirect(x8);
        if (w9 == 0) goto B21;
        if (x0 != 0) goto B14;
        goto B22;

    B21:
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B14:
        // cmp w10, w9
        if (ArmCondition.LO) goto B23;
        // cmp x8, x1
        if (ArmCondition.NE) goto B23;

    B22:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B23:
        UnresolvedCall();
    }

    public void DetectiveCommunityReportButton()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void EnabledCommunityReportButton(long userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (x0 == 0) goto B11;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        if (x0 == 0) goto B11;
        UI.CustomButton.ShowCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    public void FriendRequestProcessAsync(long userId, FriendRequestSentLocation openLocation)
    {
        // Async MoveNext: 1048 bytes, 67 blocks, 26 conditional branches.
        // Async call: Sekai.FriendButtonForEachStatus.Refresh x1
        // Async call: Sekai.FriendButtonForEachStatus.set_Enable x1
        // Async call: Sekai.FriendUtility.ExecuteForApprovalStatus x1
        // Async call: Sekai.FriendUtility.GetApprovalStatusTypeOf x2
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke x1
        // Generated implementations: 2, 1060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private HeaderExtensionBase GetShowExtensionHeader(HeaderCategory category)
    {
        // cmp w1, #0x40
        if (ArmCondition.LE) goto B5;
        // cmp w1, #0x80
        if (ArmCondition.EQ) goto B12;
        // cmp w1, #0x120
        if (ArmCondition.EQ) goto B10;
        // cmp w1, #0x200
        if (ArmCondition.NE) goto B9;
        return Result();

    B5:
        // cmp w1, #8
        if (ArmCondition.EQ) goto B13;
        // cmp w1, #0x10
        if (ArmCondition.EQ) goto B11;
        // cmp w1, #0x40
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        return Result();
    }

    public void HeaderSwap(HeaderCategory category)
    {
        // Generated implementations: 2, 328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        // cmp w8, w20
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        return;

    B6:
        if (w20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        TweenBase.ClearCallback(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B23;
        TailJumpIndirect(x3);

    B11:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    public void HideAppealBalloon(float duration = 0)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiBalloonView.DeleteAllBalloon);

    B5:
        UnresolvedCall();
    }

    public void HideBackUIScreen(bool isAnim = true)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (w20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerHeader.AlphaCanvasGroup);

    B7:
        ScreenLayerHeader.KillAlphaCanvasGroupAnimation(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public void HideMenuButton(bool isAnim = true)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (w20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerHeader.AlphaCanvasGroup);

    B7:
        ScreenLayerHeader.KillAlphaCanvasGroupAnimation(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public void HidePlayerInfo(bool isAnim = true)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B12;
        TweenBase.ClearCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        TweenBase.SetCallback(/* … */);
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B12;
        TailJumpIndirect(x3);

    B9:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public void HidePlayerRankExpBalloon()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B5:
        UnresolvedCall();
    }

    public void HideScreen(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (w20 == 0) goto B8;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.DisableTapScreen(/* … */);

    B7:
        TailCall(Sekai.ScreenLayerHeader.PlayHideAnimation);

    B8:
        ScreenLayerHeader.OnFinishHideAnim(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B15:
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localPosition);

    B19:
        UnresolvedCall();
    }

    public void HideScreenName(bool isAnim = true)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerHeader.AlphaScreenName);
    }

    public void InitializeExtension()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void KillAlphaCanvasGroupAnimation(CanvasGroup canvasGroup, bool callCompleteCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B4;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w9 == 0) goto B12;
        TailCall(DG.Tweening.DOTween.Kill);

    B12:
        UnresolvedCall();
        TailCall(DG.Tweening.DOTween.Kill);

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        // cmp x9, x8
        goto B8;

    B4:

    B8:
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerHeader.BoostConfigData>(/* … */);
        TailCall(Unresolved);
    }

    public void OnClickBackUIScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.BackUIScreen);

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

    public void OnClickBlockListButton(BlockListButton.BlockStatus status)
    {
        // Generated implementations: 4, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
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

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (w19 == 0) goto B14;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x25 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B25;
        goto B24;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x25 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B25;

    B24:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void OnClickBoostRecovery()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        TailCall(Sekai.UI.BoostRecoveryDialog.OpenBoostRecoveryDialog);
    }

    public void OnClickCurrencyUp()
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

    public void OnClickMenuButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.remove_OnUpdateUserInformation);

    B4:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        return;
    }

    private void OnFinishHideAnim()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.EnableTapScreen(/* … */);

    B4:
        TailCall(Sekai.ScreenLayerHeader.DestroyScreenInOutAnimation);

    B9:
        UnresolvedCall();
    }

    private void OnFinishShowAnim()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerHeader.DestroyScreenInOutAnimation(/* … */);
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        ScreenLayerHeader.UpdatePlayerInfo(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);

    B5:
        ScreenLayerHeader.HideBackUIScreen(/* … */);
        ScreenLayerHeader.SetupOnUpdateUserDataCallBack(/* … */);
        TailCall(Sekai.ScreenLayerHeader.SetActivePlayerInfoHeader);

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnUpdateUserData(UserInformationModel information)
    {
        ScreenLayerHeader.UpdatePlayerInfo(/* … */);
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PlayHideAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        ScreenLayerHeader.DestroyScreenInOutAnimation(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B28;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerHeader.DestroyScreenInOutAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B28:
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        TailJumpIndirect(x3);

    B24:
        UnresolvedCall();
    }

    private void PlayShowAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        ScreenLayerHeader.DestroyScreenInOutAnimation(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B4:
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B23;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerHeader.DestroyScreenInOutAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B28:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B27;

    B22:

    B23:
        TailJumpIndirect(x3);

    B24:
        UnresolvedCall();
    }

    public void RefreshMenuBadge()
    {
        NewsUtility.ExistUnreads(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        goto B3;

    B2:
        HomeMemberIllustConstants.HasNewMemorialIllust(/* … */);

    B3:
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void RefreshUnreadNewsNoti()
    {
        NewsUtility.ExistUnreads(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B5:
        HomeMemberIllustConstants.HasNewMemorialIllust(/* … */);

    B6:
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActivePlayerInfoHeader(HeaderCategory category)
    {
        if ((w1 & (1UL << 8)) != 0) goto B2;
        ScreenLayerHeader.HideMenuButton(/* … */);
        goto B3;

    B2:
        ScreenLayerHeader.ShowMenuButton(/* … */);

    B3:
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        UnresolvedCall();
    }

    public void SetJewelInfo(int jewel)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void SetRankInfo(int rank, int totalExp, bool enabledPlayerRankExpButton = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        LevelUtility.GetLvMax(/* … */);
        // cmp w9, w0
        // cmp w8, w10
        LevelUtility.GetNeedsLvUpExp(/* … */);
        LevelUtility.GetNeedsLvUpExp(/* … */);
        if (x24 == 0) goto B5;
        UIPartsGaugeExp.Setup(/* … */);
        ScreenLayerHeader.SetupShowPlayerRankExpBalloonButton(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void SetScreenName(string screenName)
    {
        if (x0 == 0) goto B3;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public void SetScreenSubName(string screenSubName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void SetScreenSubName(string screenSubName, object[] args)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void SetScreenSubNameText(string text)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void SetupOnUpdateUserDataCallBack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.add_OnUpdateUserInformation);

    B4:
        UnresolvedCall();
    }

    private void SetupShowPlayerRankExpBalloonButton(int rank, int rankMax, int expNeedNextLv, int playerTotalExp, bool enabledPlayerRankExpButton)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        // cmp w24, w23
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private static bool ShouldShowMenuBadge()
    {
        NewsUtility.ExistUnreads(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.HomeMemberIllustConstants.HasNewMemorialIllust);
    }

    public void ShowAppealBalloon()
    {
        AppealUtility.GetAppealMessageListByType(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MultiBalloonView.Setup);

    B2:
        UnresolvedCall();
    }

    public void ShowBackUIScreen(bool isAnim = true)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerHeader.AlphaCanvasGroup);

    B9:
        ScreenLayerHeader.KillAlphaCanvasGroupAnimation(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B12:
        UnresolvedCall();
    }

    public void ShowCurrentHeaderType(HeaderCategory category, bool isShowAnim = true)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B7;
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        ScreenLayerHeader.ShowPlayerInfo(/* … */);
        return;
    }

    private void ShowMenu()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        TailCall(Sekai.DialogUtility.ShowMenu);
    }

    public void ShowMenuButton(bool isAnim = true)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerHeader.AlphaCanvasGroup);

    B11:
        ScreenLayerHeader.KillAlphaCanvasGroupAnimation(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B14:
        UnresolvedCall();
    }

    public void ShowPlayerInfo(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        TweenBase.ClearCallback(/* … */);
        if (w20 == 0) goto B10;
        if (x0 == 0) goto B13;
        TailJumpIndirect(x3);

    B10:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    public void ShowScreen(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (w20 == 0) goto B8;
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.DisableTapScreen(/* … */);

    B7:
        TailCall(Sekai.ScreenLayerHeader.PlayShowAnimation);

    B8:
        ScreenLayerHeader.OnFinishShowAnim(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.Transform.set_localPosition);

    B17:
        UnresolvedCall();
    }

    public void ShowScreenImmediate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerHeader.ShowScreen(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x19 == 0) goto B9;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void ShowScreenName(bool isAnim = true)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.ScreenLayerHeader.AlphaScreenName);

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #4
        if (ArmCondition.NE) goto B3;
        ScreenLayerHeader.UpdateLiveBoostCount(/* … */);
        if (w0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerHeader.UpdateLiveBoostText);

    B3:
        return;
    }

    public void UpdateBlockListButtonStatus(long userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.BlockListButton.UpdateStatus);

    B6:
        UnresolvedCall();
    }

    private void UpdateDisplay()
    {
        ScreenLayerHeader.UpdatePlayerInfo(/* … */);
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void UpdateExp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        TailCall(Sekai.ScreenLayerHeader.SetRankInfo);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateExtension()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void UpdateExtensionHeader(HeaderCategory headerCategory, Action<HeaderExtensionBase> onInitialize)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B37;

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B39;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B6:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        // cmp w0, w21
        if (ArmCondition.NE) goto B39;
        if (x0 == 0) goto B35;
        TailCall(Unresolved);

    B39:
        // cmp w21, #0x40
        if (ArmCondition.LE) goto B43;
        // cmp w21, #0x80
        if (ArmCondition.EQ) goto B31;
        // cmp w21, #0x120
        if (ArmCondition.EQ) goto B27;
        // cmp w21, #0x200
        if (ArmCondition.NE) goto B47;
        if (w8 != 0) goto B25;
        goto B20;

    B43:
        // cmp w21, #8
        if (ArmCondition.EQ) goto B48;
        // cmp w21, #0x10
        if (ArmCondition.EQ) goto B29;
        // cmp w21, #0x40
        if (ArmCondition.NE) goto B47;
        if (w8 != 0) goto B25;
        goto B20;

    B47:
        if (w8 != 0) goto B25;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        TailJumpIndirect(x2);

    B27:
        if (w8 != 0) goto B25;
        goto B20;

    B29:
        if (w8 != 0) goto B25;
        goto B20;

    B31:
        if (w8 != 0) goto B25;
        goto B20;

    B48:
        if (w8 == 0) goto B20;

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B26:
        return;

    B35:
        UnresolvedCall();
    }

    public FriendUtility.ApprovalStatusType UpdateFriendButtonStatus(long userId, bool canRequest)
    {
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x0 == 0) goto B7;
        FriendButtonForEachStatus.Refresh(/* … */);
        // cmp w19, #3
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B7;
        goto B6;

    B4:
        if (x0 == 0) goto B7;
        // cmp w19, #0

    B6:
        FriendButtonForEachStatus.set_Enable(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public void UpdateLiveBoost()
    {
        ScreenLayerHeader.UpdateLiveBoostText(/* … */);
        TailCall(Sekai.ScreenLayerHeader.UpdateLiveBoostCount);
    }

    private bool UpdateLiveBoostCount()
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
        if (x0 == 0) goto B28;
        UserDataManager.GetBoostAutoRecoverMax(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w21, w20
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B28;
        // cmp w21, w20
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        // cmp w21, w20
        if (ArmCondition.GE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.GetCurrentTimestamp(/* … */);
        TimeUtility.GetCurrentTimestamp(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, w9
        if (ArmCondition.GE) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        UserDataManager.set_CurrentBoost(/* … */);
        ScreenLayerHeader.UpdateLiveBoostText(/* … */);
        ScreenLayerHeader.UpdateLiveBoostCount(/* … */);
        goto B26;

    B23:
        // cmp w20, w8
        if (ArmCondition.NE) goto B25;
        goto B27;

    B25:

    B26:

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    private void UpdateLiveBoostText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetBoostAutoRecoverMax(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        // cmp w8, w20
        if (ArmCondition.LE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        goto B7;

    B6:
        UnresolvedCall();
        UnresolvedCall();

    B7:
        System.String.Format(/* … */);
        if (x19 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdatePlayerInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerHeader.UpdateExp(/* … */);
        ScreenLayerHeader.UpdateLiveBoostText(/* … */);
        ScreenLayerHeader.UpdateLiveBoostCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = ChargedCurrency.Total;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        NewsUtility.ExistUnreads(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B15:
        HomeMemberIllustConstants.HasNewMemorialIllust(/* … */);

    B16:
        if (x19 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void VisiblePlayerInfoCover(bool visible)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public bool get_AutoUpdateRankEnabled()
    {
        return Result();
    }

    public HeaderCategory get_CurrentHeaderCategory()
    {
        return Result();
    }

    public bool get_EnableBackUIScreen()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public bool get_EnableButton()
    {
        return Result();
    }

    public bool get_EnableCurrencyButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public bool get_EnableLiveBoostButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public bool get_EnableMenuButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public bool get_IsMenuButtonShown()
    {
        // cmp w8, #1
        return Result();
    }

    public RectTransform get_JewelIconRectTransform()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Graphic.get_rectTransform);

    B5:
        UnresolvedCall();
    }

    public CustomButton get_LiveBoostButton()
    {
        return Result();
    }

    public ScreenLayerHeader.MenuStateType get_MenuState()
    {
        return Result();
    }

    public Action<BlockListButton.BlockStatus> get_OnChangeBlockListEvent()
    {
        return Result();
    }

    public FriendButtonForEachStatus.StatusEvent get_OnChangeFriendStatus()
    {
        return Result();
    }

    public RectTransform get_RankIconRectTransform()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Graphic.get_rectTransform);

    B5:
        UnresolvedCall();
    }

    public void set_AutoUpdateRankEnabled(bool value)
    {
        return;
    }

    public void set_EnableBackUIScreen(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_EnableButton(bool value)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x22 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x21 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void set_EnableCurrencyButton(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_EnableLiveBoostButton(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_EnableMenuButton(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_MenuState(ScreenLayerHeader.MenuStateType value)
    {
        return;
    }

    public void set_OnChangeBlockListEvent(Action<BlockListButton.BlockStatus> value)
    {
        TailCall(Unresolved);
    }

}
