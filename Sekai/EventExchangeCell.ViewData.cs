// Sekai.EventExchangeCell.ViewData
namespace Sekai;

class EventExchangeCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsSoldOut()
    {
        // cmp w9, #0
        // ccmp w8, #0, #0, ne
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;
        return Result();

    B3:
        return Result();

    B4:
        if (x8 == 0) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    public EventExchange get_MasterEventExchange()
    {
        return Result();
    }

    public MasterEventExchangeSummary get_MasterEventExchangeSummary()
    {
        return Result();
    }

    public void set_MasterEventExchange(EventExchange value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterEventExchangeSummary(MasterEventExchangeSummary value)
    {
        TailCall(Unresolved);
    }

}
