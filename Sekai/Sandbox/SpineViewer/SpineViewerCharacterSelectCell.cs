// Sekai.Sandbox.SpineViewer.SpineViewerCharacterSelectCell
namespace Sekai.Sandbox.SpineViewer;

class SpineViewerCharacterSelectCell
{
    public SpineViewerCharacterSelectCell()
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

    public void Setup(string abName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.IO.Path.GetFileNameWithoutExtension(/* … */);
        if (x20 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public string get_AbName()
    {
        return Result();
    }

    public Action<SpineViewerCharacterSelectCell> get_OnClick()
    {
        return Result();
    }

    private void set_AbName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action<SpineViewerCharacterSelectCell> value)
    {
        TailCall(Unresolved);
    }

}
