// Sekai.Sandbox.SpineViewer.SpineViewerMotion2Cell
namespace Sekai.Sandbox.SpineViewer;

class SpineViewerMotion2Cell
{
    public SpineViewerMotion2Cell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(string motionName)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public string get_MotionName()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public Action<SpineViewerMotion2Cell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<SpineViewerMotion2Cell> value)
    {
        TailCall(Unresolved);
    }

}
