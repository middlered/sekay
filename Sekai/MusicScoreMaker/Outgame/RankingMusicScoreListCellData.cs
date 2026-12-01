// Sekai.MusicScoreMaker.Outgame.RankingMusicScoreListCellData
namespace Sekai.MusicScoreMaker.Outgame;

class RankingMusicScoreListCellData
{
    public RankingMusicScoreListCellData(MusicScoreData musicScoreData, int ranking)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Outgame.MusicScoreInfoCellCommonData>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public float GetHighlightRankingFontSize()
    {
        // cmp w9, #3
        if (ArmCondition.HS) goto B3;

    B2:
        return Result();

    B3:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;
        return Result();

    B6:
        UnresolvedCall();
    }

    public float GetNeutralRankingFontSize()
    {
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #3
        if (ArmCondition.HI) goto B3;

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public Color GetRankColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B17;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B17;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        return Result();
    }

    public bool get_IsTop3()
    {
        // cmp w8, #3
        return Result();
    }

}
