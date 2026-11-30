// Sekai.EventBreakTimeGaugeSetupConfig
namespace Sekai;

class EventBreakTimeGaugeSetupConfig
{
    public EventBreakTimeGaugeSetupConfig()
    {
        TailCall(System.Object..ctor);
    }

    public Func<EventBreakTimeViewData> get_OnGaugeClickedCallback()
    {
        return Result();
    }

    public bool get_ShouldShow()
    {
        return Result();
    }

    public bool get_UseAnimation()
    {
        return Result();
    }

    public bool get_UseInfoButton()
    {
        return Result();
    }

    public EventBreakTimeViewData get_ViewData()
    {
        return Result();
    }

    public void set_OnGaugeClickedCallback(Func<EventBreakTimeViewData> value)
    {
        TailCall(Unresolved);
    }

    public void set_ShouldShow(bool value)
    {
        return;
    }

    public void set_UseAnimation(bool value)
    {
        return;
    }

    public void set_UseInfoButton(bool value)
    {
        return;
    }

    public void set_ViewData(EventBreakTimeViewData value)
    {
        TailCall(Unresolved);
    }

}
