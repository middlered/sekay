// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectViewData
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class RankingMusicScoreListSelectViewData
{
    public RankingMusicScoreListSelectViewData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B18;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B3:
        if (w8 == 0) goto B20;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B8:
        if (w8 == 0) goto B23;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B13:
        if (w8 == 0) goto B26;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewDataBase..ctor);

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B20:
        UnresolvedCall();
        goto B4;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B23:
        UnresolvedCall();
        goto B9;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;
    }

    public int get_RankingFilterIndex()
    {
        return Result();
    }

    public void set_RankingFilterIndex(int value)
    {
        return;
    }

}
