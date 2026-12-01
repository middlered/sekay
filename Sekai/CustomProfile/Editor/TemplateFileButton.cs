// Sekai.CustomProfile.Editor.TemplateFileButton
namespace Sekai.CustomProfile.Editor;

class TemplateFileButton
{
    public TemplateFileButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(string name)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Behaviour.enabled;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelected()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
