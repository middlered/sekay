// Sekai.MasterVirtualLiveBeginnerSchedule
namespace Sekai;

class MasterVirtualLiveBeginnerSchedule
{
    public MasterVirtualLiveBeginnerSchedule()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if (x0 == 0) goto B12;
        System.String.Split(/* … */);
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        System.Int32.Parse(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B11;
        System.Int32.Parse(/* … */);
        CallConstructor<System.TimeSpan>(/* … */);
        if (x0 == 0) goto B12;
        System.String.Split(/* … */);
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        System.Int32.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        System.Int32.Parse(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B11;
        System.Int32.Parse(/* … */);
        CallConstructor<System.TimeSpan>(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public DayOfWeek get_DayOfWeek()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = System.Globalization.CultureInfo.CurrentCulture;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = System.Globalization.CultureInfo.CurrentCulture;
        if (x0 == 0) goto B8;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        System.Globalization.TextInfo.ToTitleCase(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public TimeSpan get_EndTimeSpan()
    {
        return Result();
    }

    public DateTime get_FirstLiveEndTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MasterVirtualLiveBeginnerSchedule.DayOfWeek;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetNearestDayOfWeekFromTutorialEndTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(System.DateTime.op_Addition);
    }

    public long get_FirstLiveEndTimeStamp()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveEndTime;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.DateTimeToTimestamp);

    B3:
        UnresolvedCall();
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveEndTime;
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.DateTimeToTimestamp);
    }

    public DateTime get_FirstLiveStartTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MasterVirtualLiveBeginnerSchedule.DayOfWeek;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetNearestDayOfWeekFromTutorialEndTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(System.DateTime.op_Addition);
    }

    public long get_FirstLiveStartTimeStamp()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveStartTime;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.DateTimeToTimestamp);

    B3:
        UnresolvedCall();
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveStartTime;
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.DateTimeToTimestamp);
    }

    public TimeSpan get_StartTimeSpan()
    {
        return Result();
    }

    private void set_EndTimeSpan(TimeSpan value)
    {
        return;
    }

    private void set_StartTimeSpan(TimeSpan value)
    {
        return;
    }

}
