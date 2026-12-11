// Sekai.TournamentMusicScoreDetailSubWindowDialog
namespace Sekai;

class TournamentMusicScoreDetailSubWindowDialog
{
    public TournamentMusicScoreDetailSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Initialize(UserPreliminaryTournamentLiveResultModel tournamentResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B13;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B13;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B13;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B13;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B13;
        FillNumber.SetNumber(/* … */);
        _ = UserPreliminaryTournamentLiveResultModel.ScoreUpdatedAt;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.TimestampToDateTime(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x19 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

}
