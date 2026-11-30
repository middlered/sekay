// Sekai.UI.MusicSelectCellBase
namespace Sekai.UI;

class MusicSelectCellBase
{
    protected MusicSelectCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public MusicSelectCellBase.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsReleased()
    {
        return Result();
    }

    public Action<MusicSelectListCell> get_OnClickCell()
    {
        return Result();
    }

    protected void set_IsReleased(bool value)
    {
        return;
    }

    public void set_OnClickCell(Action<MusicSelectListCell> value)
    {
        TailCall(Unresolved);
    }

}
