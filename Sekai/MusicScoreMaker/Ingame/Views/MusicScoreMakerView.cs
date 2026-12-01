// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerView
{
    static MusicScoreMakerView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent>(/* … */);
        TailCall(Unresolved);
    }

    public MusicScoreMakerView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DeactivatePreviewForTransition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Dispose()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        if (w9 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B16;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B13:
        if (x8 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.Events.UnityEvent.RemoveListener(/* … */);

    B16:
        UnresolvedCall();
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B24;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B20:
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.gameObject;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.Destroy(/* … */);

    B24:
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Views.MusicScorePreview.Dispose(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.Dispose(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Views.ClipboardButtonView.Dispose(/* … */);
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B46;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B31:
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.Dispose(/* … */);

    B46:
        if (x19 == 0) goto B35;
        MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.DisposeEventDispatcher(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B35:
        UnresolvedCall();
    }

    public int FindRayHitNoteLine(PointerEventData pointerEventData)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.FindRayHitNoteLine);

    B4:
        UnresolvedCall();
    }

    private void InitializeToolWindowViews()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B16;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (x20 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.PreGenerateAllButtons(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.SetupEventDispatcher(/* … */);

    B16:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B19:
        if (w9 == 0) goto B27;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;

    B21:
        if (w9 == 0) goto B30;

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B46;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B25:
        if (x20 == 0) goto B33;
        MusicScoreMaker.Ingame.Views.ClipboardCacheListView.Initialize(/* … */);
        if (w9 != 0) goto B20;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B44:
        if (x20 == 0) goto B33;
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.InitializeQuantizeDivisionDropdown(/* … */);
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.UpdateUI(/* … */);
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.SetupEventDispatcher(/* … */);
        if (w9 != 0) goto B22;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B46:
        if (x19 == 0) goto B33;
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.InitializeInputField(/* … */);
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.SetupEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateScaleDisplay(/* … */);
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateZoomButtonsState(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    private void OnBackButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.BackKeyPressedEvent>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B4:
        UnresolvedCall();
    }

    private void OnPauseMusic(PauseMusicEvent evt)
    {
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateScrollLimitButtonsState(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanUndo;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanRedo;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateUndoRedoButtonsState);

    B4:
        UnresolvedCall();
    }

    private void OnPlayMusic(PlayMusicEvent evt)
    {
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateScrollLimitButtonsState(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanUndo;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanRedo;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateUndoRedoButtonsState);

    B4:
        UnresolvedCall();
    }

    private void OnScoreDisplayScaleChanged(ScoreDisplayScaleChangedEvent evt)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetScoreDisplayScale);
    }

    private void OnToggleEditRestricted(ToggleEditRestrictedEvent evt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanUndo;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanRedo;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateUndoRedoButtonsState);

    B4:
        UnresolvedCall();
    }

    private void OnToolWindowChildScaleChanged(ToolWindowChildScaleChangedEvent evt)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetToolWindowChildScale);
    }

    private void OnUndoRedoStackChanged(UndoRedoStackChangedEvent evt)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateUndoRedoButtonsState);

    B2:
        UnresolvedCall();
    }

    private void OnUpdateMusicScore(UpdateMusicScoreEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateScrollLimitButtonsState);
    }

    public void ReactivatePreviewAfterTransition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetActiveSelectArea(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetActiveSelectArea);

    B2:
        UnresolvedCall();
    }

    private void SetScoreDisplayScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B8;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleHorizontal;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleVertical;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        TailCall(UnityEngine.RectTransform.SetSizeWithCurrentAnchors);

    B13:
        UnresolvedCall();
    }

    public void SetSelectAreaRect(PointerEventData pointerEventData)
    {
        if (x19 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetSelectAreaRect);

    B8:
        UnresolvedCall();
    }

    private void SetToolWindowChildScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B40;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ToolWindowChildScale;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B11:
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x19 == 0) goto B43;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B44;
        // cmp w10, w9
        if (ArmCondition.LO) goto B41;
        // cmp x8, x1
        if (ArmCondition.NE) goto B41;
        UnityEngine.Transform.set_localScale(/* … */);
        goto B11;

    B30:

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x9);

    B39:
        if (x19 != 0) goto B47;

    B40:
        return;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetUpdatePresenterAction(Action action)
    {
        TailCall(Unresolved);
    }

    public UniTask Setup(CancellationToken cancellationToken, int musicId = 0)
    {
        // Async MoveNext: 2528 bytes, 133 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Sekai.ClientConfig.MusicScoreMaker.get_LongNoteLinePoolCount x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object> x7
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.get_CanRedo x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.get_CanUndo x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.ClipboardButtonView.Setup x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMessageView.Setup x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.Setup x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.SetupAsync x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.InitializeToolWindowViews x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetScoreDisplayScale x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetToolWindowChildScale x2
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateScrollLimitButtonsState x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateUndoRedoButtonsState x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview.Setup x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.Setup x1
        // Async call: Sekai.UI.UIPartsLeftTabListBase.SetScrollRect x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x7
        // Async call: UnityEngine.Events.UnityAction..ctor x1
        // Async call: UnityEngine.Events.UnityEvent.AddListener x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 2540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupToolWindow()
    {
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.InitializeToolWindowViews(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetToolWindowChildScale);
    }

    public bool TryExecuteBackKeyProcessOnOpenedSubWindow()
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B3:
        if (x19 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 != 0) goto B10;
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B7:
        return Result();

    B10:
        CallIndirect(x9);
        return Result();

    B9:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public UniTask UpdateBackground2DJacketAsync(int musicId, CancellationToken ct)
    {
        // Async MoveNext: 1044 bytes, 66 blocks, 28 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.SetJacketAsync x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateScrollLimitButtonsState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsMusicPlaying(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B6:
        if (w9 == 0) goto B23;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B8:
        // cmp x21, x22
        if ((w20 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B25;
        UI.CustomButton.StopHoldRepeat(/* … */);

    B13:
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B16:
        // cmp x21, #0
        if ((w23 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B25;
        UI.CustomButton.StopHoldRepeat(/* … */);

    B21:
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 != 0) goto B7;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void UpdateUndoRedoButtonsState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanUndo;
        _ = MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CanRedo;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateUndoRedoButtonsState);

    B4:
        UnresolvedCall();
    }

    private void UpdateUndoRedoButtonsState(bool canUndo, bool canRedo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B18;

    B6:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public Dictionary<long, MusicEventBalloonPreview> get_BalloonDict()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public RectTransform get_EventsViewRectTransform()
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    public MusicPlayTimeView get_MusicPlayTimeView()
    {
        return Result();
    }

    public MusicScorePreview get_MusicScorePreview()
    {
        return Result();
    }

    public Dictionary<int, NotePreview> get_NoteDict()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B13;
        return Result();

    B13:
        return Result();

    B3:
        UnresolvedCall();
    }

    public RectTransform get_NotesViewRectTransform()
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    public RectTransform get_RectTransform()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
