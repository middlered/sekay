// Sekai.MusicScoreMaker.Outgame.MusicScoreListCellData
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreListCellData
{
    public MusicScoreListCellData(MusicScoreData musicScoreData, bool enableDerivativeDisallowedIndicator = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Outgame.MusicScoreInfoCellCommonData>(/* … */);
        TailCall(Unresolved);
    }

    public MusicScoreListCellData(MusicScoreInfoCellCommonData infoCellCommonData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public Vector3 get_AnchoredPositionOffset()
    {
        return Result();
    }

    public MusicDifficulty get_Difficulty()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_MusicScoreId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_AnchoredPositionOffset(Vector3 value)
    {
        return;
    }

}
