// Sekai.Mysekai.ActionButton.GimmickFixtureButton
namespace Sekai.Mysekai.ActionButton;

class GimmickFixtureButton
{
    public GimmickFixtureButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B10;
        // cmp w8, #5
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B6:
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B8:
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void DisposeIconLoadCts()
    {
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private string GetIconFileName(PlayerActionButtonType buttonType)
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
        // cmp w8, #0x16
        if (ArmCondition.HS) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B4:
        return Result();

    B5:
        return Result();
    }

    public bool IsActive()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.ActionButton.GimmickFixtureButton.Dispose);
    }

    public void RemoveAllAndAddListener(Action action)
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B2:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetupIcon(PlayerActionButtonType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ActionButton.GimmickFixtureButton.GetIconFileName(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B12;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMysekaiActionIconName(/* … */);
        if (x0 == 0) goto B12;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x21 == 0) goto B12;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public MysekaiCustomButton get_Button()
    {
        return Result();
    }

}
