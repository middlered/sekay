// Sekai.StreamingLive.StreamingLiveScheduleStatusResponse
namespace Sekai.StreamingLive;

class StreamingLiveScheduleStatusResponse
{
    public StreamingLiveScheduleStatusResponse()
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public StreamingLiveScheduleStatusResponse(int virtualLiveId)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public string GetStatus(int scheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;

    B5:
        if (x11 == 0) goto B12;
        // cmp w12, w19
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;
        return Result();

    B9:
        return Result();

    B10:
        if (x8 == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
    }

}
