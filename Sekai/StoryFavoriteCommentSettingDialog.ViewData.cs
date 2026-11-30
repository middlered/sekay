// Sekai.StoryFavoriteCommentSettingDialog.ViewData
namespace Sekai;

class StoryFavoriteCommentSettingDialog.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public string get_LastInputComment()
    {
        return Result();
    }

    public bool get_LastIsSpoiler()
    {
        return Result();
    }

    public StoryFavoriteSelectListView.ViewData get_cellData()
    {
        return Result();
    }

    public void set_LastInputComment(string value)
    {
        TailCall(Unresolved);
    }

    public void set_LastIsSpoiler(bool value)
    {
        return;
    }

    public void set_cellData(StoryFavoriteSelectListView.ViewData value)
    {
        TailCall(Unresolved);
    }

}
