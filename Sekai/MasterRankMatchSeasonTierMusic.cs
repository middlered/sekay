// Sekai.MasterRankMatchSeasonTierMusic
namespace Sekai;

class MasterRankMatchSeasonTierMusic
{
    public MasterRankMatchSeasonTierMusic()
    {
        TailCall(System.Object..ctor);
    }

    public DateTime get_EndTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

    public DateTime get_StartTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

}
