// Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListViewData
namespace Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList;

class PublishedMusicScoreListViewData
{
    public PublishedMusicScoreListViewData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;
    }

    public int GetSelectedMusicScoreIndex()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B8;

    B3:
        // cmp w19, w9
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B8;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return Result();
    }

    public void SetEnableDerivativeDisallowedIndicator(bool enable)
    {
        return;
    }

    public bool get_EnableDerivativeDisallowedIndicator()
    {
        return Result();
    }

    public bool get_IsFilteredMusicScoreCell()
    {
        return Result();
    }

    private void set_EnableDerivativeDisallowedIndicator(bool value)
    {
        return;
    }

    public void set_IsFilteredMusicScoreCell(bool value)
    {
        return;
    }

}
