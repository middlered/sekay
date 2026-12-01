// Sekai.MusicScoreMaker.Ingame.Views.ButtonElementInfo
namespace Sekai.MusicScoreMaker.Ingame.Views;

class ButtonElementInfo
{
    public ButtonElementInfo(string displayName, Action buttonAction)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Action get_ButtonAction()
    {
        return Result();
    }

    public string get_DisplayName()
    {
        return Result();
    }

    public UIElementType get_ElementType()
    {
        return Result();
    }

    private void set_ButtonAction(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_DisplayName(string value)
    {
        TailCall(Unresolved);
    }

}
