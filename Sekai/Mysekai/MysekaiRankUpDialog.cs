// Sekai.Mysekai.MysekaiRankUpDialog
namespace Sekai.Mysekai;

class MysekaiRankUpDialog
{
    static MysekaiRankUpDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiRankUpDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        Mysekai.MysekaiRankUpDialog.Dispose(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);
    }

    private void DisableCloseButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B7:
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

    private void EnableCloseButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void HideFxRoot()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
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

    private UniTask PlayAnimationAsync()
    {
        // Async MoveNext: 2192 bytes, 133 blocks, 54 conditional branches.
        // Async call: Coffee.UIExtensions.UIParticle.Play x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 2204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(MysekaiRankUpDialog.RankUpData rankUpData)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B8:
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B10:
        if (w8 == 0) goto B45;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B38;

    B16:
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B18:
        if (w8 == 0) goto B41;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        goto B38;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x22 == 0) goto B77;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B48;

    B30:
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B70;

    B32:
        if (w8 == 0) goto B71;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:

    B38:
        CP.LogUtility.LogError(/* … */);
        TailJumpIndirect(x2);

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B30;

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B77;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B60;
        if (x8 == 0) goto B73;
        if ((w8 & (1UL << 0)) == 0) goto B74;

    B54:
        if (w8 == 0) goto B75;

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B56:
        UnresolvedCall();

    B57:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        goto B68;

    B60:
        if (x0 == 0) goto B77;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B77;
        Coffee.UIExtensions.UIParticle.Stop(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B77;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B77;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B77;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B77;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        SoundManager.PlaySEOneShot(/* … */);

    B68:
        return;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B73:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B74:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B75:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B56;
        goto B57;

    B77:
        UnresolvedCall();
    }

    private void ShowFxRoot()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

}
