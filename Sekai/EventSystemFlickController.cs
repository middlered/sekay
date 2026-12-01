// Sekai.EventSystemFlickController
namespace Sekai;

class EventSystemFlickController
{
    public EventSystemFlickController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DownFlick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void FlickJudgmentProcess()
    {
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B2;
        _ = UnityEngine.Input.mousePosition;

    B2:
        UnityEngine.Input.GetMouseButton(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Input.mousePosition;
        // fcmp s5, s6
        if (ArmCondition.GT) goto B9;

    B4:
        // fcmp s0, s2
        if (ArmCondition.LT) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x8 != 0) goto B20;
        goto B21;

    B8:
        // fcmp s5, s6
        if (ArmCondition.LE) goto B4;

    B9:
        // fcmp s0, s2
        if (ArmCondition.LT) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x8 != 0) goto B20;
        goto B21;

    B13:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x8 != 0) goto B20;
        goto B21;

    B17:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B21;

    B20:
        TailJumpIndirect(x2);

    B21:
        return;
    }

    private void LeftFlick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void RightFlick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void UpFlick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void Update()
    {
        TailCall(Sekai.EventSystemFlickController.FlickJudgmentProcess);
    }

}
