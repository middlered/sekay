// Sekai.MusicScoreMaker.Ingame.Views.TextElementInfo
namespace Sekai.MusicScoreMaker.Ingame.Views;

class TextElementInfo
{
    public TextElementInfo(string displayName)
    {
        CallConstructor<System.Object>(/* … */);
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

    private void set_DisplayName(string value)
    {
        TailCall(Unresolved);
    }

}
