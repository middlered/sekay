// Sekai.EndAtNode
namespace Sekai;

class EndAtNode
{
    public EndAtNode()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void UpdateView(long startAt, long progressEndAt, long closedAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #0
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B12:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B27;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B18:
        // cmp w8, #2
        if (ArmCondition.LS) goto B27;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B21:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B27;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B24:
        // cmp w8, #4
        if (ArmCondition.LS) goto B27;
        UnresolvedCall();
        if (x19 == 0) goto B29;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

}
