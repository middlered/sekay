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
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B48:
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
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B17:
        goto B46;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B52:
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
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B53:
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
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;
        // cmp x8, #2
        if (ArmCondition.HS) goto B7;
        goto B10;

    B6:
        goto B35;

    B7:

    B8:
        if (ArmCondition.NE) goto B8;
        if (x10 == 0) goto B35;

    B10:

    B11:
        if (ArmCondition.NE) goto B11;

    B35:
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        // cmp w9, #1
        if (ArmCondition.LT) goto B31;
        // cmp w22, #0
        if (ArmCondition.LE) goto B17;
        if (x19 == 0) goto B33;
        // cmp x10, x8
        // cmp x10, #2
        if (ArmCondition.HS) goto B39;
        goto B22;

    B17:
        // fcmp s0, s2
        // fcmp s0, #0.0
        if (x19 == 0) goto B33;
        // cmp x10, x8
        // cmp x10, #8
        if (ArmCondition.HS) goto B26;
        goto B28;

    B39:

    B21:
        if (ArmCondition.NE) goto B21;

    B22:

    B40:
        if (x8 == 0) goto B32;
        // fcmp s4, s2
        // fcmp s4, #0.0
        if (x9 != 0) goto B40;
        goto B31;

    B26:

    B27:
        if (ArmCondition.NE) goto B27;

    B28:

    B42:
        if (x8 == 0) goto B32;
        if (x9 != 0) goto B42;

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
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;
        // cmp x8, #8
        if (ArmCondition.HS) goto B7;
        goto B10;

    B6:
        goto B35;

    B7:

    B8:
        if (ArmCondition.NE) goto B8;
        if (x10 == 0) goto B35;

    B10:

    B11:
        if (ArmCondition.NE) goto B11;

    B35:
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        // cmp w9, #1
        if (ArmCondition.LT) goto B31;
        // cmp w22, #0
        if (ArmCondition.LE) goto B17;
        if (x19 == 0) goto B33;
        // cmp x10, x8
        // cmp x10, #8
        if (ArmCondition.HS) goto B20;
        goto B22;

    B17:
        // fcmp s0, s2
        // fcmp s0, #0.0
        if (x19 == 0) goto B33;
        // cmp x10, x8
        // cmp x10, #8
        if (ArmCondition.HS) goto B26;
        goto B28;

    B20:

    B21:
        if (ArmCondition.NE) goto B21;

    B22:

    B39:
        if (x8 == 0) goto B32;
        // fcmp s4, s2
        // fcmp s4, #0.0
        if (x9 != 0) goto B39;
        goto B31;

    B26:

    B27:
        if (ArmCondition.NE) goto B27;

    B28:

    B41:
        if (x8 == 0) goto B32;
        if (x9 != 0) goto B41;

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
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w9 == 0) goto B34;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B1:
        if (w8 == 0) goto B35;

    B32:
        goto B10;

    B33:
        UnresolvedCall();
        if (w9 != 0) goto B31;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B38;
        goto B20;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // fcmp s3, s2
        // fcmp s3, s2
        // fcmp s0, s2
        // fcmp s0, s2
        TailCall(Sekai.Core.Live.ScoreGaugeCalculator.Create);
    }

    public static ScoreRank GetScoreRank(MasterPlayLevelScore masterPlayLevelScore, int score)
    {
        if (x0 == 0) goto B14;
        // cmp w8, w1
        if (ArmCondition.LE) goto B11;
        // cmp w8, w1
        if (ArmCondition.LE) goto B12;
        // cmp w8, w1
        if (ArmCondition.LE) goto B13;
        // cmp w8, w1
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

}
