// Sekai.DebugTalkLogWindowCell.ViewData
namespace Sekai;

class DebugTalkLogWindowCell.ViewData
{
    public ViewData(string viewName, string bodyText, int bookmarkSequenceId)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public string get_BodyText()
    {
        return Result();
    }

    public int get_BookmarkSequenceId()
    {
        return Result();
    }

    public IUIPartsCharacterIconConfiguration get_CharacterIconConfiguration()
    {
        return Result();
    }

    public string get_ViewName()
    {
        return Result();
    }

    public void set_BodyText(string value)
    {
        TailCall(Unresolved);
    }

    public void set_BookmarkSequenceId(int value)
    {
        return;
    }

    public void set_ViewName(string value)
    {
        TailCall(Unresolved);
    }

}
