// Sekai.UI.GenericTabItem<object>
namespace Sekai.UI;

class GenericTabItem<object>
{
    protected GenericTabItem()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void ApplySelected()
    {
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, #0
        if (x19 != 0) goto B5;

    B3:
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B3;

    B5:
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        return;
    }

    public void Dispose()
    {
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailJumpIndirect(x2);
    }

    protected virtual void DisposeInternal()
    {
        return;
    }

    private void OnClicked()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public virtual UniTask OnDeselectedAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask OnSelectedAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected virtual void OnSetupInternal()
    {
        return;
    }

    public void Refresh()
    {
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public void Setup(TData data, Action<int> onSelected, Func<int, bool> isSelectedProvider, bool preventInteractionWhenSelected = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailJumpIndirect(x2);
    }

    protected bool get_IsSelected()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return Result();
    }

}
