// Sekai.MusicScoreMaker.Outgame.MusicScoreInfoCellCommonData
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreInfoCellCommonData
{
    public MusicScoreInfoCellCommonData()
    {
        TailCall(System.Object..ctor);
    }

    public MusicScoreInfoCellCommonData(MusicScoreData musicScoreData, bool enableDerivativeDisallowedIndicator = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w21 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        goto B8;

    B7:

    B8:
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public Color GetDifficultyColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.ColorUtility.GetDifficultyColor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.ColorUtility.GetDifficultyColor);
    }

    public bool get_IsValid()
    {
        if (x0 == 0) goto B2;
        _ = MasterMusicAllModel.Id;
        // cmp w0, #0

    B2:
        return Result();
    }

    public string get_authorName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        Utility.UserDataUtility.GetDisplayUserName(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public bool get_hasMarker()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_reviewCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_reviewCountForDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        TailCall(System.Math.Min);

    B6:
        if (w8 != 0) goto B5;
        goto B4;
    }

}
