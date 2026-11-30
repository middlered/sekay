// Sekai.ResourceShortageDialogCell.CellData
namespace Sekai;

class ResourceShortageDialogCell.CellData
{
    public CellData(UserResource userResource, int quantity)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public int get_Quantity()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    private void set_Quantity(int value)
    {
        return;
    }

    private void set_UserResource(UserResource value)
    {
        TailCall(Unresolved);
    }

}
