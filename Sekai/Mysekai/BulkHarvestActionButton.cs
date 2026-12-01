// Sekai.Mysekai.BulkHarvestActionButton
namespace Sekai.Mysekai;

class BulkHarvestActionButton
{
    public BulkHarvestActionButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        TailCall(Sekai.UI.CustomButton..ctor);

    B4:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomButton..ctor);
    }

    private void ApplyState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        goto B8;

    B5:
        UI.CustomButton.SetActive(/* … */);
        if (w8 != 0) goto B12;
        goto B15;

    B7:

    B8:
        // cmp w21, #1
        UI.CustomButton.SetActive(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w21, #1
        if (ArmCondition.NE) goto B11;
        UI.CustomButton.HideCover(/* … */);
        if (w8 != 0) goto B12;
        goto B15;

    B11:
        UI.CustomButton.ShowCover(/* … */);
        // cmp w21, #3
        if (w8 == 0) goto B15;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B13:
        if (x0 == 0) goto B17;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void CancelPress()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B3;
        CallIndirect(x10);

    B3:
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B13;
        UI.UITextureLoader.Unload(/* … */);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void EndPress()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.GE) goto B4;
        if (x8 == 0) goto B5;

    B3:
        TailJumpIndirect(x2);

    B4:
        if (x8 != 0) goto B3;

    B5:
        return;
    }

    private BulkHarvestActionButton.State GetState()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, #0
        return Result();

    B3:
        return Result();

    B4:
        return Result();
    }

    public void Hide()
    {
        TailCall(Sekai.UI.CustomButton.SetActive);
    }

    private bool IsPressPointer(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x1 == 0) goto B4;
        // cmp w8, w9
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if ((w1 & (1UL << 0)) != 0) goto B3;
        UnityEngine.UI.Selectable.IsPressed(/* … */);
        if (w0 == 0) goto B3;
        CallIndirect(x9);

    B3:
        UI.CustomButton.ForceReleasePress(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B6;
        CallIndirect(x9);

    B6:
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        UI.CustomButton.ForceReleasePress(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B3;
        CallIndirect(x9);

    B3:
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;
    }

    protected override void OnDestroy()
    {
        UnityEngine.EventSystems.UIBehaviour.OnDestroy(/* … */);
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.Dispose);
    }

    protected override void OnDisable()
    {
        UI.CustomButton.OnDisable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B3;
        CallIndirect(x9);

    B3:
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        UI.CustomButton.OnPointerDown(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x20 == 0) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        UI.CustomButton.OnPointerExit(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        UI.CustomButton.OnPointerUp(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.GE) goto B6;
        if (x8 == 0) goto B7;

    B5:
        TailJumpIndirect(x2);

    B6:
        if (x8 != 0) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void RegisterActions(Action onLongPressStart, Action onLongPressComplete, Action onLongPressCancel, Action onClickCannotButton)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ReleasePressByApplicationStateChanged()
    {
        UI.CustomButton.ForceReleasePress(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B3;
        CallIndirect(x9);

    B3:
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;
    }

    public void SetAvailable(bool isAvailable)
    {
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.ApplyState);
    }

    public void SetExecutable(bool isExecutable)
    {
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.ApplyState);
    }

    public void SetToolSelectorOpen(bool isOpen)
    {
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.ApplyState);
    }

    public void Setup(CancellationToken cancellationToken)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.BulkHarvestChargeTime;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetActionButtonIconFileName(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w8 == 0) goto B8;
        if (w9 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B7:
        return;

    B8:
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        goto B17;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        if (x0 == 0) goto B21;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetMysekaiActionIconName(/* … */);
        if (x20 == 0) goto B21;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public void Show()
    {
        TailCall(Sekai.UI.CustomButton.SetActive);
    }

    public UniTask ShowCannotBalloonAsync(string message)
    {
        // Async MoveNext: 2272 bytes, 141 blocks, 53 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x2
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: Sekai.UIPartsBalloon.set_Enable x2
        // Async call: Sekai.UIPartsBalloon.set_MessageText x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2284 bytes total.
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

    public BulkHarvestActionButton.State get_CurrentState()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, #0
        return Result();

    B3:
        return Result();

    B4:
        return Result();
    }

    public bool get_IsPressing()
    {
        return Result();
    }

    public float get_PressProgress()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        // fcmp s0, #0.0

    B2:
        return Result();
    }

}
