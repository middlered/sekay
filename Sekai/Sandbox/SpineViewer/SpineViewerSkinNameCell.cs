// Sekai.Sandbox.SpineViewer.SpineViewerSkinNameCell
namespace Sekai.Sandbox.SpineViewer;

class SpineViewerSkinNameCell
{
    public SpineViewerSkinNameCell()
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

    public void Setup(string skinName, int groupId)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

    public int get_GroupId()
    {
        return Result();
    }

    public Action<SpineViewerSkinNameCell> get_OnClick()
    {
        return Result();
    }

    public string get_SkinName()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void set_GroupId(int value)
    {
        return;
    }

    public void set_OnClick(Action<SpineViewerSkinNameCell> value)
    {
        TailCall(Unresolved);
    }

}
