// Sekai.Mysekai.SelectedToolView
namespace Sekai.Mysekai;

class SelectedToolView
{
    public SelectedToolView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Unresolved);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void HideArrowImage()
    {
        if (x0 == 0) goto B3;
        UI.CustomImage.Hide(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.Hide);

    B3:
        UnresolvedCall();
    }

    public void SetInteractable(bool interactable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void ShowArrowImage()
    {
        if (x0 == 0) goto B3;
        UI.CustomImage.Show(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.Show);

    B3:
        UnresolvedCall();
    }

    public void UpdateContent(ToolDataModel itemData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x19 == 0) goto B16;
        if (x22 == 0) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiToolTransparentThumbnail(/* … */);
        AssetBundleNames.GetMysekaiToolTransparentThumbnailFileName(/* … */);
        if (x0 == 0) goto B16;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x23 == 0) goto B16;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B11:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action get_OnClickSelectedToolButton()
    {
        return Result();
    }

    public void set_OnClickSelectedToolButton(Action value)
    {
        TailCall(Unresolved);
    }

}
