// Sekai.Mysekai.ToolSelectorCell
namespace Sekai.Mysekai;

class ToolSelectorCell
{
    public ToolSelectorCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        TailCall(FancyScrollView.FancyCell<__Il2CppFullySharedGenericType, object>..ctor);
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private void OnEnable()
    {
        TailJumpIndirect(x2);
    }

    private void Start()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public override void UpdateContent(ToolDataModel itemData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x19 == 0) goto B12;
        if (x22 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiToolTransparentThumbnail(/* … */);
        AssetBundleNames.GetMysekaiToolTransparentThumbnailFileName(/* … */);
        if (x0 == 0) goto B12;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x23 == 0) goto B12;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        return;

    B12:
        UnresolvedCall();
    }

    public override void UpdatePosition(float position)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B6;
        UnityEngine.Animator.Play(/* … */);

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Animator.set_speed);

    B6:
        UnresolvedCall();
    }

}
