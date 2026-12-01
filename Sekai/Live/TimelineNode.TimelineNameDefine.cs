// Sekai.Live.TimelineNode.TimelineNameDefine
namespace Sekai.Live;

class TimelineNode.TimelineNameDefine
{
    static TimelineNameDefine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B10;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        TailCall(Unresolved);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public static string GetTimelineName(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.String.Concat);
    }

}
