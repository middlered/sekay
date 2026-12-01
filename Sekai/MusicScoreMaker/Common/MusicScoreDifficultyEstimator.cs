// Sekai.MusicScoreMaker.Common.MusicScoreDifficultyEstimator
namespace Sekai.MusicScoreMaker.Common;

class MusicScoreDifficultyEstimator
{
    static MusicScoreDifficultyEstimator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public static int CalculateComboCountMinimum(int durationSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeStartNumerator;
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeStartDenominator;
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeStartOffset;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ClientConfig.MusicScoreMaker.ComboCountMinimumValue;
        // fcmp d9, d0
        TailCall(System.Math.Max);
    }

    public static int CalculateLevelDesignRangeEnd(int durationSec, int rangeStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeEndNumerator;
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeEndDenominator;
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeEndOffset;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp d1, d0
        // cmp w8, w19
        return Result();
    }

    public static MusicDifficulty Estimate(MusicScoreMakerData musicScoreData, int durationSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.GetLevelDesignMaxValuesFromDuration(/* … */);
        MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo.Calculate(/* … */);
        TailCall(Sekai.MusicScoreMaker.Common.MusicScoreDifficultyEstimator.ResolveDifficulty);

    B6:
        return Result();
    }

    public static int[] GetLevelDesignMaxValuesFromDuration(int durationSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.CalculateComboCountMinimum(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeEndNumerator;
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeEndDenominator;
        _ = ClientConfig.MusicScoreMaker.LevelDesignRangeEndOffset;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp d1, d0
        // cmp w8, w19
        _ = ClientConfig.MusicScoreMaker.LevelDesignRatioEasy;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Decimal.op_Explicit(/* … */);
        if (w8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B12:
        if (w8 == 0) goto B33;

    B13:
        System.Decimal.Round(/* … */);
        _ = ClientConfig.MusicScoreMaker.LevelDesignRatioNormal;
        System.Decimal.op_Explicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Decimal.Round(/* … */);
        _ = ClientConfig.MusicScoreMaker.LevelDesignRatioHard;
        System.Decimal.op_Explicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        System.Decimal.Round(/* … */);
        _ = ClientConfig.MusicScoreMaker.LevelDesignRatioExpert;
        System.Decimal.op_Explicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Decimal.Round(/* … */);
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.IndexRowByRatio(/* … */);
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.IndexRowByRatio(/* … */);
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.IndexRowByRatio(/* … */);
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.IndexRowByRatio(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #2
        if (ArmCondition.LS) goto B34;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B34;
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B33:
        UnresolvedCall();
        goto B13;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private static int IndexRowByRatio(int start, int end, decimal ratio)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w24, w8
        if (ArmCondition.LS) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.HI) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Decimal.op_Implicit(/* … */);
        System.Decimal.op_Multiply(/* … */);
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B8:
        if (w8 == 0) goto B12;

    B9:
        System.Decimal.Ceiling(/* … */);
        System.Decimal.op_Explicit(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        goto B9;
    }

    private static MusicDifficulty ResolveDifficulty(int totalCombo, int[] ranges)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.LT) goto B12;
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B18;
        if (x8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B8:
        // cmp w9, w21
        if (ArmCondition.EQ) goto B31;
        // cmp w10, w19
        if (ArmCondition.GE) goto B28;
        // cmp w8, w21
        if (ArmCondition.NE) goto B8;
        goto B17;

    B12:
        return Result();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B32;
        // cmp w8, #0
        if (ArmCondition.GT) goto B32;

    B17:
        return Result();

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B32;
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        // cmp w21, w8
        if (ArmCondition.HS) goto B31;
        // cmp w8, w19
        if (ArmCondition.GE) goto B26;
        if (w8 != 0) goto B20;
        goto B19;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x8 == 0) goto B32;
        // cmp w21, w9
        if (ArmCondition.HS) goto B31;
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

}
