// Sekai.Mysekai.MysekaiMissionCompleteDialog
namespace Sekai.Mysekai;

class MysekaiMissionCompleteDialog
{
    static MysekaiMissionCompleteDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiMissionCompleteDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        Mysekai.MysekaiMissionCompleteDialog.Dispose(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);
    }

    private void DisableCloseButton()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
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
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    private void HideFxRoot()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    private void OnClickSkipButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.CanvasGroup.alpha;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;
        if (x0 == 0) goto B12;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.normalizedTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B11;
        // fcmp s0, s1
        if (ArmCondition.HI) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B12;
        UnityEngine.Animator.Play(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask PlayAnimationAsync()
    {
        // Async MoveNext: 1488 bytes, 86 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 1500 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(string missionName)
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
        if (x0 == 0) goto B63;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B18;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B12:
        if (w8 == 0) goto B46;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B26;

    B18:
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B20:
        if (w8 == 0) goto B42;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        CP.LogUtility.LogError(/* … */);
        TailJumpIndirect(x2);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B28:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B48;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B49;

    B32:
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B34:
        if (w8 == 0) goto B54;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        goto B62;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B32;

    B49:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B56;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B57;
        goto B59;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B57:
        if (x21 == 0) goto B63;
        Mysekai.MysekaiMissionCompletePlayer.Setup(/* … */);

    B59:
        if (x0 == 0) goto B63;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        SoundManager.PlaySEOneShot(/* … */);

    B62:
        return;

    B63:
        UnresolvedCall();
    }

    private void ShowFxRoot()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

}
