// Sekai.Live.RankLive.RankLiveScoreInfo
namespace Sekai.Live.RankLive;

class RankLiveScoreInfo
{
    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B5:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

}
