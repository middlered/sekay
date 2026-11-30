// Sekai.Mysekai.LayoutEditEventData
namespace Sekai.Mysekai;

class LayoutEditEventData
{
    public LayoutEditEventData(EditActionType type, MysekaiUniqueID UId)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        TailCall(Unresolved);
    }

    public void SetUID(MysekaiUniqueID uid)
    {
        TailCall(Unresolved);
    }

    public EditActionType get_ActionType()
    {
        return Result();
    }

    public MysekaiUniqueID get_UId()
    {
        return Result();
    }

    private void set_UId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
