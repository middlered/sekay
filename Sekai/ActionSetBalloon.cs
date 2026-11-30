// Sekai.ActionSetBalloon
namespace Sekai;

class ActionSetBalloon
{
    public ActionSetBalloon()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsSame(ActionSetBalloon balloon)
    {
        if (x1 == 0) goto B7;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B6;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsSame(string message, string voiceId, float delayTick, float showTick)
    {
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        // fcmp s0, s9
        if (ArmCondition.NE) goto B5;
        // fcmp s0, s8
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        return Result();
    }

}
