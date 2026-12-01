// Sekai.Mysekai.MysekaiHousingCompetition.SubmitId
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmitId
{
    public SubmitId(int mysekaiHousingCompetitionId, long mysekaiOwnerUserId)
    {
        return Result();
    }

    public bool Equals(SubmitId other)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        // cmp x8, x2
        return Result();

    B2:
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        // cmp x8, x9
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        // cmp x9, x8
        return Result();

    B6:
        return Result();

    B10:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        System.Int32.GetHashCode(/* … */);
        System.Int64.GetHashCode(/* … */);
        return Result();
    }

    public bool get_IsValid()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;
        // cmp x8, #0
        return Result();

    B2:
        return Result();
    }

    public static bool op_Equality(SubmitId left, SubmitId right)
    {
        // cmp w0, w2
        // ccmp x1, x3, #0, eq
        return Result();
    }

    public static bool op_Inequality(SubmitId left, SubmitId right)
    {
        // cmp w0, w2
        // ccmp x1, x3, #0, eq
        return Result();
    }

}
