// Sekai.Mysekai.MysekaiConvertLotterySubWindowDialogBase
namespace Sekai.Mysekai;

class MysekaiConvertLotterySubWindowDialogBase
{
    protected MysekaiConvertLotterySubWindowDialogBase()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);
    }

    public void Dispose()
    {
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);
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
        // Async MoveNext: 1104 bytes, 69 blocks, 30 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(int choiceId = 0)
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

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B9:
        if (w8 == 0) goto B31;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B11:
        if (w8 == 0) goto B33;

    B12:
        CP.LogUtility.LogError(/* … */);
        TailJumpIndirect(x2);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B19:
        if (w8 == 0) goto B36;

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B21:
        if (w8 == 0) goto B38;

    B22:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        goto B28;

    B23:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B33:
        UnresolvedCall();
        goto B12;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B38:
        UnresolvedCall();
        goto B22;

    B39:
        UnresolvedCall();
    }

    protected void SetupBottom(CustomRawImage image)
    {
        // cmp w8, #0
        CallIndirect(x10);
        TailCall(Sekai.Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage);
    }

    protected void SetupBox(CustomRawImage image)
    {
        // cmp w8, #0
        CallIndirect(x10);
        TailCall(Sekai.Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage);
    }

    protected void SetupRawImage(CustomRawImage rawImage, string textureName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B6:
        UnresolvedCall();
    }

    protected void SetupTop(CustomRawImage image)
    {
        // cmp w8, #0
        CallIndirect(x10);
        TailCall(Sekai.Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage);
    }

    protected bool get_IsAll()
    {
        // cmp w8, #0
        return Result();
    }

}
