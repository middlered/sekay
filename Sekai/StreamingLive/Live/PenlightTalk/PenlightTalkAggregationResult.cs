// Sekai.StreamingLive.Live.PenlightTalk.PenlightTalkAggregationResult
namespace Sekai.StreamingLive.Live.PenlightTalk;

class PenlightTalkAggregationResult
{
    public PenlightTalkAggregationResult(PenlightTalkAggregationResultElement[] elements)
    {
        UnresolvedCall();
        return Result();
    }

    public PenlightTalkAggregationResult(int penlightTalkId, PenlightTalkAggregationResultElement[] elements)
    {
        UnresolvedCall();
        return Result();
    }

    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (x19 == 0) goto B11;
        if (ArmCondition.LT) goto B8;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B16;

    B8:
        CallIndirect(x9);
        goto B10;

    B9:
        UnresolvedCall();
        System.ValueType.ToString(/* … */);

    B10:
        return Result();

    B11:
        if (ArmCondition.LT) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);

    B13:
        UnresolvedCall();
    }

}
