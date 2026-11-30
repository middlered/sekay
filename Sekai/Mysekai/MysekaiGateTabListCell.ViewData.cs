// Sekai.Mysekai.MysekaiGateTabListCell.ViewData
namespace Sekai.Mysekai;

class MysekaiGateTabListCell.ViewData
{
    public ViewData(MysekaiGateViewType viewType, string name)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void InvokeOnSelect()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public string get_Name()
    {
        return Result();
    }

    public MysekaiGateViewType get_ViewType()
    {
        return Result();
    }

}
