// Sekai.VirtualLiveSelectorBase
namespace Sekai;

class VirtualLiveSelectorBase
{
    protected VirtualLiveSelectorBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeStateParam(bool isOpen)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public virtual void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        UnresolvedCall();
    }

    protected virtual void Hide(Action onCompleted)
    {
        if (x1 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnClickCover()
    {
        if (x8 == 0) goto B6;
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        TailJumpIndirect(x2);
    }

    private void OnCompleteCloseTween()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.VirtualLiveSelectorBase.ChangeStateParam);

    B2:
        UnresolvedCall();
    }

    private void OnCompleteOpenTween()
    {
        TailCall(Sekai.VirtualLiveSelectorBase.ChangeStateParam);
    }

    public virtual void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    protected virtual void RefreshList()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B5;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B5:
        UnresolvedCall();
    }

    public virtual void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualLiveSelectorBase.ChangeStateParam(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x9);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    protected virtual void Show(Action onCompleted)
    {
        if (x1 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public bool get_IsOpen()
    {
        return Result();
    }

    protected void set_IsOpen(bool value)
    {
        return;
    }

}
