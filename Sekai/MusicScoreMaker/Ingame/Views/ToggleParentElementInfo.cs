// Sekai.MusicScoreMaker.Ingame.Views.ToggleParentElementInfo
namespace Sekai.MusicScoreMaker.Ingame.Views;

class ToggleParentElementInfo
{
    public ToggleParentElementInfo(string displayName, string toggleGroupId)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_DisplayName()
    {
        return Result();
    }

    public UIElementType get_ElementType()
    {
        return Result();
    }

    public string get_ToggleGroupId()
    {
        return Result();
    }

    private void set_DisplayName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ToggleGroupId(string value)
    {
        TailCall(Unresolved);
    }

}
