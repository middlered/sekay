// Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewDataBase
namespace Sekai.MusicScoreMaker.OutGame.Common.Content;

class ContentViewDataBase
{
    protected ContentViewDataBase()
    {
        TailCall(System.Object..ctor);
    }

    public void EnableBack(bool isEnable)
    {
        return;
    }

    public bool get_IsEnabledBack()
    {
        return Result();
    }

    private void set_IsEnabledBack(bool value)
    {
        return;
    }

}
