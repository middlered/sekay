// Sekai.PreliminaryTournamentHighScoreDialog
namespace Sekai;

class PreliminaryTournamentHighScoreDialog
{
    public PreliminaryTournamentHighScoreDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(UserPreliminaryTournamentLiveResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TimeUtility.TimestampToDateTime(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x20 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

}
