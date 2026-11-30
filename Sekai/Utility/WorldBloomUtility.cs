// Sekai.Utility.WorldBloomUtility
namespace Sekai.Utility;

class WorldBloomUtility
{
    public static string GetRankingValueText(long rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B6:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        return Result();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.WordingManager.Get);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

}
