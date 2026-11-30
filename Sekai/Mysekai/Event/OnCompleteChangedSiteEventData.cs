// Sekai.Mysekai.Event.OnCompleteChangedSiteEventData
namespace Sekai.Mysekai.Event;

class OnCompleteChangedSiteEventData
{
    public OnCompleteChangedSiteEventData(MysekaiSiteType currentSiteType)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

    public MysekaiSiteType get_CurrentType()
    {
        return Result();
    }

    private void set_CurrentType(MysekaiSiteType value)
    {
        return;
    }

}
