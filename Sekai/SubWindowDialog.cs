// Sekai.SubWindowDialog
namespace Sekai;

class SubWindowDialog
{
    public SubWindowDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    public override void Close()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailCall(Sekai.DialogBase.Close);
    }

    protected override void CloseAnimation()
    {
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask CloseAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1020 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.DialogBase.Destroy x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1032 bytes total.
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

    protected virtual void CloseProcess()
    {
        TailJumpIndirect(x2);
    }

    public virtual void Hide()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    public virtual UniTask HideAsync(CancellationToken ct)
    {
        // Async MoveNext: 1056 bytes, 65 blocks, 27 conditional branches.
        // Async call: Sekai.SubWindowDialog.SetDisplayed x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1068 bytes total.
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

    public void HideImmediately()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public virtual void Initialize(string messageBody, Action onClose, bool allowCloseExternal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DialogBase.Initialize(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B10;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        SubWindowComponent.SetCallback(/* … */);
        SubWindowComponent.SetBackPanel(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    protected override void InitializeAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B15;
        TailCall(Sekai.UIPartsFillCover.set_FillColor);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnCloseExternal()
    {
        DialogBase.OnCloseExternal(/* … */);
        TailJumpIndirect(x2);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        TailJumpIndirect(x2);
    }

    protected override void OpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OpenAnimationAsync()
    {
        // Async MoveNext: 972 bytes, 60 blocks, 25 conditional branches.
        // Generated implementations: 2, 984 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual void SetCanvasGroup(bool isActive)
    {
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    protected void SetDisplayed(bool isActive)
    {
        TailJumpIndirect(x3);
    }

    protected void SetMessageBodyText(string messageBody)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B8:
        UnresolvedCall();
    }

    public void SetOpenSE(DialogBase.OpenSE openSE)
    {
        return;
    }

    public virtual void Show()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    public virtual UniTask ShowAsync()
    {
        // Async MoveNext: 1056 bytes, 65 blocks, 27 conditional branches.
        // Async call: Sekai.SubWindowDialog.SetDisplayed x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

    protected bool get_IsMessageEmpty()
    {
        if (x0 == 0) goto B2;
        _ = UI.CustomTextMesh.Text;
        TailCall(System.String.IsNullOrEmpty);

    B2:
        UnresolvedCall();
    }

}
