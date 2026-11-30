// Sekai.ChangeVocalCell.ViewData
namespace Sekai;

class ChangeVocalCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public MasterMusicVocalModel get_MasterData()
    {
        return Result();
    }

    public UserMusicVocal get_UserData()
    {
        return Result();
    }

    public void set_MasterData(MasterMusicVocalModel value)
    {
        TailCall(Unresolved);
    }

    public void set_UserData(UserMusicVocal value)
    {
        TailCall(Unresolved);
    }

}
