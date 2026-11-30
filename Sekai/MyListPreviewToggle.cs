// Sekai.MyListPreviewToggle
namespace Sekai;

class MyListPreviewToggle
{
    public MyListPreviewToggle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnToggleOff()
    {
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnToggleOn()
    {
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public Action<bool> get_OnToggleChanged()
    {
        return Result();
    }

    public UIPartsToggle get_Toggle()
    {
        return Result();
    }

    public void set_OnToggleChanged(Action<bool> value)
    {
        TailCall(Unresolved);
    }

}
