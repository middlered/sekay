// Sekai.Mysekai.ToolSelectorViewController
namespace Sekai.Mysekai;

class ToolSelectorViewController
{
    public ToolSelectorViewController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public ToolDataModel GetCurrentTool()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void NextTool()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, w10
        TailCall(Sekai.Mysekai.ToolScrollView.TryScrollTo);

    B5:
        UnresolvedCall();
    }

    private void PrevTool()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ToolScrollView.TryScrollTo);

    B2:
        UnresolvedCall();
    }

    public void SetUp()
    {
        // Generated implementations: 3, 408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        Mysekai.ToolNameView.HideAnimation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    public void Show(List<ToolDataModel> items, int selectToolIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.ToolScrollView.UpdateData(/* … */);
        if (x21 == 0) goto B14;
        Mysekai.ToolScrollView.TryScrollTo(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.ToolNameView.ShowAnimation(/* … */);
        if (x20 == 0) goto B14;
        if (x19 == 0) goto B14;
        Mysekai.ToolNameView.ShowAnimation(/* … */);
        if (x20 == 0) goto B14;
        Mysekai.ToolNameView.UpdateToolNameFrame(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void UpdateToolName(MasterMysekaiTool masterTool, bool isFadeHide)
    {
        if (x20 == 0) goto B6;
        if (w2 == 0) goto B3;
        Mysekai.ToolNameView.ShowAndHideToolNameAnimation(/* … */);
        goto B4;

    B3:
        Mysekai.ToolNameView.ShowAnimation(/* … */);

    B4:
        if (x19 == 0) goto B6;
        TailCall(Sekai.Mysekai.ToolNameView.UpdateToolNameFrame);

    B6:
        UnresolvedCall();
    }

    public bool get_IsOpenToolSelector()
    {
        return Result();
    }

    public Action get_OnClickCoverAction()
    {
        return Result();
    }

    public Action<ToolDataModel> get_OnClickToolIcon()
    {
        return Result();
    }

    private void set_IsOpenToolSelector(bool value)
    {
        return;
    }

    public void set_OnClickCoverAction(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickToolIcon(Action<ToolDataModel> value)
    {
        TailCall(Unresolved);
    }

}
