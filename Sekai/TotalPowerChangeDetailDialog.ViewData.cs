// Sekai.TotalPowerChangeDetailDialog.ViewData
namespace Sekai;

class TotalPowerChangeDetailDialog.ViewData
{
    public ViewData(TotalPowerChangeDetailDialog.TotalPowerData dataBefore, TotalPowerChangeDetailDialog.TotalPowerData dataAfter)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TotalPowerChangeDetailDialog.TotalPowerData get_DataAfter()
    {
        return Result();
    }

    public TotalPowerChangeDetailDialog.TotalPowerData get_DataBefore()
    {
        return Result();
    }

    public void set_DataAfter(TotalPowerChangeDetailDialog.TotalPowerData value)
    {
        TailCall(Unresolved);
    }

    public void set_DataBefore(TotalPowerChangeDetailDialog.TotalPowerData value)
    {
        TailCall(Unresolved);
    }

}
