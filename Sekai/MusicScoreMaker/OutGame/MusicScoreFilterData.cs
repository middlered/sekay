// Sekai.MusicScoreMaker.OutGame.MusicScoreFilterData
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreFilterData
{
    public MusicScoreFilterData(Defines.ClearStatusFilterType clearStatus, int minPlayLevel, int maxPlayLevel, Defines.FullComboRateFilterType fullComboRateFilterType, int minFullComboRate, int maxFullComboRate, Defines.ReviewCountFilterType reviewCountFilter, int reviewCountThreshold, bool onlyDerivativeAllowed)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public bool IsDefault()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRangeForAll(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B7:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B12;
        // cmp w9, w8
        if (ArmCondition.NE) goto B12;
        // cmp w9, w8
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B12;
        if (w8 == 0) goto B13;

    B12:
        return Result();

    B13:
        // cmp w8, #0
        return Result();

    B14:
        UnresolvedCall();
    }

}
