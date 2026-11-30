// Sekai.CharacterArchive.CharacterArchivePageBase
namespace Sekai.CharacterArchive;

class CharacterArchivePageBase
{
    protected CharacterArchivePageBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public virtual void SetCallbackCellContentButton(CharacterArchivePageBase originalPage, Func<int> getPageIndexMethod)
    {
        return;
    }

    public void SetOnRenderEnd(Action OnRenderEnd)
    {
        TailCall(Unresolved);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public CustomBookButton[] get_BookButtons()
    {
        return Result();
    }

    public Dictionary<int, ValueTuple<int, CustomBookEventSystemGestureHandler>> get_GestureHandlers()
    {
        return Result();
    }

    public int get_Index()
    {
        return Result();
    }

    public Action get_OnRenderEnd()
    {
        return Result();
    }

    public Dictionary<int, Action<int, int>> get_PageActions()
    {
        return Result();
    }

    public bool get_isUsingPage()
    {
        return Result();
    }

    protected void set_BookButtons(CustomBookButton[] value)
    {
        TailCall(Unresolved);
    }

    protected void set_GestureHandlers(Dictionary<int, ValueTuple<int, CustomBookEventSystemGestureHandler>> value)
    {
        TailCall(Unresolved);
    }

    protected void set_Index(int value)
    {
        // cmp w1, #0
        System.Int32.Equals(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void set_OnRenderEnd(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_PageActions(Dictionary<int, Action<int, int>> value)
    {
        TailCall(Unresolved);
    }

    public void set_isUsingPage(bool value)
    {
        return;
    }

}
