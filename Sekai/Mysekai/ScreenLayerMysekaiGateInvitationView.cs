// Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView
namespace Sekai.Mysekai;

class ScreenLayerMysekaiGateInvitationView
{
    public ScreenLayerMysekaiGateInvitationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private MysekaiGateInvitationSelectionCell.ViewData CreateCharacterSelectCellViewData(int gameCharacterUnitId)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = ScreenLayerMysekaiGateInvitationViewModel.IsSelectable;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        // cmp w25, w19
        // cmp w26, w19
        CallConstructor<Mysekai.MysekaiGateInvitationSelectionCell.ViewData>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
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
        if (x0 == 0) goto B4;
        ScreenLayerMysekaiGateInvitationViewModel.Dispose(/* … */);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B27;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B10;

    B12:
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B27;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B15;

    B17:
        if (x0 == 0) goto B27;
        Mysekai.MysekaiGateInvitationPostView.Dispose(/* … */);
        if (x0 == 0) goto B31;
        UI.GenericTabList<object, object>.Dispose(/* … */);

    B31:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 != 0) goto B24;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B27:
        UnresolvedCall();
    }

    private void DisposePost()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.Dispose);

    B5:
        UnresolvedCall();
    }

    public UniTask FadeInAsync()
    {
        // Async MoveNext: 796 bytes, 42 blocks, 16 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.ScreenManager.FadeInLayer x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask FadeOutAsync()
    {
        // Async MoveNext: 796 bytes, 42 blocks, 16 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.ScreenManager.FadeOutLayer x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnSelectCharacter(int gameCharacterUnitId)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.InvokeOnSelectCharacter);

    B5:
        UnresolvedCall();
    }

    public void PlayViewInAnimationWithSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PlaySE(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Animator.Play);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Refresh()
    {
        Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshUnitVisuals(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshCharacterSelectCells(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshReserveWaitingTimeBalloon(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshUnitTabListVisible(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.SetupReserveButton(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.SetupCancelReserveButton(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerMysekaiGateInvitationViewModel.GetToGameCharacterName(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B11;
        _ = ScreenLayerMysekaiGateInvitationViewModel.ShowsInvitationMessage;
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = ScreenLayerMysekaiGateInvitationViewModel.InInvitation;
        if (x19 == 0) goto B11;
        // cmp w8, w0
        if (ArmCondition.NE) goto B10;
        return;

    B10:
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAnimation);

    B11:
        UnresolvedCall();
    }

    private void RefreshCharacterSelectCells()
    {
        if (x20 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B24;
        Mysekai.MysekaiGateInvitationSelectionCell.Hide(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x8 == 0) goto B24;
        goto B8;

    B22:
        Mysekai.MysekaiGateInvitationSelectionCell.Show(/* … */);

    B7:
        if (x8 == 0) goto B24;

    B8:
        if (x9 == 0) goto B24;
        // cmp x20, x10
        if (ArmCondition.GE) goto B19;
        if (x10 == 0) goto B24;
        // cmp x20, x10
        if (ArmCondition.GE) goto B7;
        Mysekai.ScreenLayerMysekaiGateInvitationView.CreateCharacterSelectCellViewData(/* … */);
        if (x8 == 0) goto B24;
        // cmp x20, x9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B24;
        Mysekai.MysekaiGateInvitationSelectionCell.Setup(/* … */);
        if (x8 == 0) goto B24;
        // cmp x20, x9
        if (ArmCondition.HS) goto B20;
        if (x0 != 0) goto B22;

    B24:
        UnresolvedCall();

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void RefreshInvitationMessage()
    {
        if (x0 == 0) goto B3;
        _ = ScreenLayerMysekaiGateInvitationViewModel.ShowsInvitationMessage;
        if (x19 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B3:
        UnresolvedCall();
    }

    private void RefreshPost()
    {
        if (x0 == 0) goto B5;
        _ = ScreenLayerMysekaiGateInvitationViewModel.InInvitation;
        if (x19 == 0) goto B5;
        // cmp w8, w0
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAnimation);

    B5:
        UnresolvedCall();
    }

    public void RefreshReserveWaitingTime()
    {
        Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshReserveWaitingTimeBalloon(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshUnitTabListVisible);
    }

    private void RefreshReserveWaitingTimeBalloon()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B24;
        _ = ScreenLayerMysekaiGateInvitationViewModel.IsWaitingToReserve;
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        // cmp x22, x8
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtility.SecToTimeString(/* … */);
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B17:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B26;
        UIPartsBalloon.set_MessageText(/* … */);

    B22:
        if (x0 == 0) goto B26;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B24:
        if (x0 == 0) goto B26;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshSelectCharacter()
    {
        if (x0 == 0) goto B11;
        goto B3;

    B2:
        if (x0 == 0) goto B11;

    B3:
        if (x8 == 0) goto B11;
        // cmp x20, x8
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B11;
        // cmp x20, x9
        if (ArmCondition.GE) goto B2;
        if (x8 == 0) goto B11;
        Mysekai.MysekaiGateInvitationSelectionCell.RefreshSelected(/* … */);
        goto B2;

    B9:
        ScreenLayerMysekaiGateInvitationViewModel.GetToGameCharacterName(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.SetupReserveButton(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.SetupCancelReserveButton);

    B11:
        UnresolvedCall();
    }

    private void RefreshToCharacterName()
    {
        if (x0 == 0) goto B3;
        ScreenLayerMysekaiGateInvitationViewModel.GetToGameCharacterName(/* … */);
        if (x19 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    private void RefreshUnitTabListVisible()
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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B12;
        _ = ScreenLayerMysekaiGateInvitationViewModel.ShowsUnitTabList;
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.GenericTabList<object, object>.Show);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.GenericTabList<object, object>.Hide);

    B12:
        UnresolvedCall();
    }

    private void RefreshUnitVisuals()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnitLogoLoader.Load(/* … */);
        if (x22 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B8;

    B7:
        UnitUtility.GetUnitColor(/* … */);
        CallIndirect(x9);
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B12;

    B8:
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B12:
        if (x0 == 0) goto B15;
        _ = ScreenLayerMysekaiGateInvitationViewModel.GateViewType;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAppearance);

    B15:
        UnresolvedCall();
    }

    private void SetCanvasGroupInteractivity(bool isActive)
    {
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public void SetEnableViewAnimator(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMysekaiGateInvitationViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiGateInvitationView.SetupImages(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.SetupPost(/* … */);
        Mysekai.ScreenLayerMysekaiGateInvitationView.SetupUnitTabList(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.Refresh);

    B6:
        UnresolvedCall();
    }

    public void SetupAnimation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAnimation);

    B5:
        UnresolvedCall();
    }

    private void SetupCancelReserveButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = ScreenLayerMysekaiGateInvitationViewModel.InInvitation;
        if (x20 == 0) goto B5;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    private void SetupImages()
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
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnitLogoLoader.Load(/* … */);
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x24 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B13:
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B13;

    B16:
        if (x23 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;

    B19:
        if (x21 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnityEngine.UI.Image.set_type(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B19;

    B32:
        if (x21 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B26;

    B33:
        UnitUtility.GetUnitColor(/* … */);
        CallIndirect(x9);
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B30;

    B26:
        if (x20 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        if (w9 != 0) goto B33;
        UnresolvedCall();
        goto B33;

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void SetupInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupPost()
    {
        if (x0 == 0) goto B3;
        _ = ScreenLayerMysekaiGateInvitationViewModel.GateViewType;
        if (x0 == 0) goto B3;
        _ = ScreenLayerMysekaiGateInvitationViewModel.InInvitation;
        if (x19 == 0) goto B3;
        Mysekai.MysekaiGateInvitationPostView.Setup(/* … */);
        Mysekai.MysekaiGateInvitationPostView.SetupPostImage(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.SetupIdleParticleColor);

    B3:
        UnresolvedCall();
    }

    private void SetupReserveButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = ScreenLayerMysekaiGateInvitationViewModel.InInvitation;
        if (x20 == 0) goto B7;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = ScreenLayerMysekaiGateInvitationViewModel.IsAllowedToReserve;
        if (x20 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    private void SetupUnitTabList()
    {
        // Generated implementations: 1, 228 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshUnitTabListVisible(/* … */);
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B12:
        if (x0 == 0) goto B22;
        TailCall(Sekai.UI.GenericTabList<object, object>.Hide);

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B22;
        if (x21 == 0) goto B22;
        UI.GenericTabList<object, object>.Setup(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.UI.GenericTabList<object, object>.Refresh);

    B22:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.InvokeOnRefreshReserveWaitingTime);

    B2:
        return;
    }

}
