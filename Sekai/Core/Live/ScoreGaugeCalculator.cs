// Sekai.Core.Live.ScoreGaugeCalculator
namespace Sekai.Core.Live;

class ScoreGaugeCalculator
{
    static ScoreGaugeCalculator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ScoreGaugeCalculator()
    {
        TailCall(System.Object..ctor);
    }

    public float CalculateGaugeProgress(int score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:

    B3:
        if (x0 == 0) goto B47;
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.GT) goto B14;
        if (x0 == 0) goto B47;
        // cmp w9, w8
        if (ArmCondition.NE) goto B3;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B17:
        goto B46;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s0, s1
        // fcmp s0, #0.0

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    public float[] CalculateMultiGaugeProgress(LiveScore[] scoreArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B33;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        // cmp x8, #2
        if (ArmCondition.HS) goto B7;
        goto B10;

    B6:
        goto B12;

    B7:

    B8:
        if (ArmCondition.NE) goto B8;
        if (x10 == 0) goto B12;

    B10:

    B11:
        if (ArmCondition.NE) goto B11;

    B12:
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        // cmp w22, #0
        if (ArmCondition.LE) goto B17;
        if (x19 == 0) goto B33;
        // cmp x10, x9
        // cmp x10, #2
        if (ArmCondition.HS) goto B20;
        goto B22;

    B17:
        // fcmp s0, s2
        // fcmp s0, #0.0
        if (x19 == 0) goto B33;
        // cmp x10, x9
        // cmp x10, #8
        if (ArmCondition.HS) goto B26;
        goto B28;

    B20:

    B21:
        if (ArmCondition.NE) goto B21;

    B22:

    B23:
        if (x9 == 0) goto B32;
        // fcmp s4, s2
        // fcmp s4, #0.0
        if (x8 != 0) goto B23;
        goto B31;

    B26:

    B27:
        if (ArmCondition.NE) goto B27;

    B28:

    B29:
        if (x9 == 0) goto B32;
        if (x8 != 0) goto B29;

    B31:
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public float[] CalculateMultiGaugeProgress(int[] scoreArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B33;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        // cmp x8, #8
        if (ArmCondition.HS) goto B7;
        goto B10;

    B6:
        goto B12;

    B7:

    B8:
        if (ArmCondition.NE) goto B8;
        if (x10 == 0) goto B12;

    B10:

    B11:
        if (ArmCondition.NE) goto B11;

    B12:
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        // cmp w22, #0
        if (ArmCondition.LE) goto B17;
        if (x19 == 0) goto B33;
        // cmp x10, x9
        // cmp x10, #8
        if (ArmCondition.HS) goto B20;
        goto B22;

    B17:
        // fcmp s0, s2
        // fcmp s0, #0.0
        if (x19 == 0) goto B33;
        // cmp x10, x9
        // cmp x10, #8
        if (ArmCondition.HS) goto B26;
        goto B28;

    B20:

    B21:
        if (ArmCondition.NE) goto B21;

    B22:

    B23:
        if (x9 == 0) goto B32;
        // fcmp s4, s2
        // fcmp s4, #0.0
        if (x8 != 0) goto B23;
        goto B31;

    B26:

    B27:
        if (ArmCondition.NE) goto B27;

    B28:

    B29:
        if (x9 == 0) goto B32;
        if (x8 != 0) goto B29;

    B31:
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public static ScoreGaugeCalculator Create(MasterPlayLevelScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.ScoreGaugeCalculator.Create);

    B6:
        UnresolvedCall();
    }

    public static ScoreGaugeCalculator Create(MultiLiveScoreData score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.ScoreGaugeCalculator.Create);

    B6:
        UnresolvedCall();
    }

    public static ScoreGaugeCalculator Create(int s, int a, int b, int c)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public static ScoreGaugeCalculator Create(int totalScore)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (w8 != 0) goto B11;
        goto B14;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        if (w8 != 0) goto B16;
        goto B19;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        if (w8 == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        if (w8 != 0) goto B22;
        goto B21;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        if (w8 == 0) goto B23;
        if (w8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        // fcmp s3, s2
        // fcmp s3, s2
        // fcmp s0, s2
        // fcmp s0, s2
        TailCall(Sekai.Core.Live.ScoreGaugeCalculator.Create);

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B22;
        goto B21;
    }

    public static ScoreRank GetScoreRank(MasterPlayLevelScore masterPlayLevelScore, int score)
    {
        if (x0 == 0) goto B8;
        // cmp w8, w1
        if (ArmCondition.LE) goto B5;
        // cmp w8, w1
        if (ArmCondition.LE) goto B6;
        // cmp w8, w1
        if (ArmCondition.LE) goto B7;
        // cmp w8, w1
        return Result();

    B5:
        return Result();

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
