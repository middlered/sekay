// Sekai.MusicScoreMaker.Ingame.Views.ToggleElementInfo
namespace Sekai.MusicScoreMaker.Ingame.Views;

class ToggleElementInfo
{
    public ToggleElementInfo(string displayName, string toggleGroupId, int layoutPatternIndex)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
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

    public int get_LayoutPatternIndex()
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

    private void set_LayoutPatternIndex(int value)
    {
        return;
    }

    private void set_ToggleGroupId(string value)
    {
        TailCall(Unresolved);
    }

}
