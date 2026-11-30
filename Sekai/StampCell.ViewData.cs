// Sekai.StampCell.ViewData
namespace Sekai;

class StampCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public MasterStampModel get_StampModel()
    {
        return Result();
    }

    public UserStamp get_UserStamp()
    {
        return Result();
    }

    public void set_StampModel(MasterStampModel value)
    {
        TailCall(Unresolved);
    }

    public void set_UserStamp(UserStamp value)
    {
        TailCall(Unresolved);
    }

}
