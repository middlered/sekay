// Sekai.MusicScoreMaker.OutGame.MusicScoreFilterEvaluator
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreFilterEvaluator
{
    public MusicScoreFilterEvaluator()
    {
        TailCall(System.Object..ctor);
    }

    public IEnumerable<MusicScoreData> Filter(IEnumerable<MusicScoreData> source, MusicScoreFilterData filter)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private bool IsMatch(MusicScoreData source, MusicScoreFilterData filter)
    {
        if (x2 == 0) goto B21;
        if (x1 == 0) goto B21;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B7;
        // cmp w9, #2
        if (ArmCondition.NE) goto B10;
        // cmp w8, #3
        if (ArmCondition.LT) goto B10;
        goto B12;

    B7:
        // cmp w8, #4
        if (ArmCondition.GE) goto B12;
        goto B10;

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B10:
        // cmp w8, w9
        if (ArmCondition.LT) goto B12;
        // cmp w8, w9
        if (ArmCondition.LE) goto B13;

    B12:
        return Result();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B12;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B12;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        // cmp w8, w9
        if (ArmCondition.LT) goto B12;

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private bool IsMatchClearStatus(Defines.ClearStatusFilterType type, MusicClearStatus status)
    {
        // cmp w2, #4
        // cmp w2, #3
        // cmp w2, #1
        // cmp w1, #1
        // cmp w1, #2
        // cmp w1, #3
        return Result();
    }

}
