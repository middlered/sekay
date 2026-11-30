// Sekai.UseActionSetPlanData
namespace Sekai;

class UseActionSetPlanData
{
    public UseActionSetPlanData()
    {
        TailCall(System.Object..ctor);
    }

    public int get_ActionSetId()
    {
        return Result();
    }

    public int get_AreaId()
    {
        return Result();
    }

    public ActionSetData get_Data()
    {
        return Result();
    }

    public TimeHourMinute get_TimeFrom()
    {
        return Result();
    }

    public int get_TimeFromValue()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public TimeHourMinute get_TimeTo()
    {
        return Result();
    }

    public int get_TimeToValue()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public UserActionSet get_UserActionSet()
    {
        return Result();
    }

    public void set_ActionSetId(int value)
    {
        return;
    }

    public void set_AreaId(int value)
    {
        return;
    }

    public void set_Data(ActionSetData value)
    {
        TailCall(Unresolved);
    }

    public void set_TimeFrom(TimeHourMinute value)
    {
        TailCall(Unresolved);
    }

    public void set_TimeTo(TimeHourMinute value)
    {
        TailCall(Unresolved);
    }

    public void set_UserActionSet(UserActionSet value)
    {
        TailCall(Unresolved);
    }

}
