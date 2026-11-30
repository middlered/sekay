// Sekai.Timeline.Common.TimeSpan.TimeSpan
namespace Sekai.Timeline.Common.TimeSpan;

class TimeSpan
{
    public TimeSpan(TimeSpanType type = (TimeSpanType)0, float value = 60)
    {
        CallConstructor<System.Object>(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B4;
        if (w20 != 0) goto B3;

    B3:
        return Result();

    B4:
        return Result();
    }

    public float CalcDuration()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B6;
        // fcmp s2, s3
        if (ArmCondition.LS) goto B6;

    B6:
        return Result();

    B7:
        return Result();
    }

    public TimeSpan DeepCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #0
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B6;
        if (w20 != 0) goto B5;

    B5:
        return Result();

    B6:
        return Result();
    }

}
