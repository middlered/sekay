// Sekai.ActionSetEmote
namespace Sekai;

class ActionSetEmote
{
    public ActionSetEmote()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsSame(ActionSetEmote emote)
    {
        if (x1 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B5;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool IsSame(ActionSetEmote.EmoteType emoteType, float delayTick, float showTick)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B4;
        // fcmp s2, s0
        if (ArmCondition.NE) goto B4;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        return Result();
    }

}
