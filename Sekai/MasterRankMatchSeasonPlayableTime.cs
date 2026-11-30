// Sekai.MasterRankMatchSeasonPlayableTime
namespace Sekai;

class MasterRankMatchSeasonPlayableTime
{
    public MasterRankMatchSeasonPlayableTime()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterRankMatchSeasonPlayableTime.TimeData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterRankMatchSeasonPlayableTime.TimeData>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.LE) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MasterRankMatchSeasonPlayableTime.TimeData get_EndTimeData()
    {
        return Result();
    }

    public MasterRankMatchSeasonPlayableTime.TimeData get_StartTimeData()
    {
        return Result();
    }

    private void set_EndTimeData(MasterRankMatchSeasonPlayableTime.TimeData value)
    {
        TailCall(Unresolved);
    }

    private void set_StartTimeData(MasterRankMatchSeasonPlayableTime.TimeData value)
    {
        TailCall(Unresolved);
    }

}
