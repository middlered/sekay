// Sekai.UI.CustomTextNumberView
namespace Sekai.UI;

class CustomTextNumberView
{
    public CustomTextNumberView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Setup()
    {
        TailJumpIndirect(x3);
    }

    public override void UpdateNumber(int number)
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
        if (w20 == 0) goto B8;

    B4:
        // cmp w13, #0x12
        if (ArmCondition.HI) goto B4;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B9;

    B37:
        // cmp w8, w10
        // cmp w10, w8
        if (ArmCondition.LE) goto B10;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B38;

    B8:
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B37;

    B9:
        System.Int32.ToString(/* … */);
        goto B27;

    B10:

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.ToColorCode(/* … */);
        if (x21 == 0) goto B34;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B16:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B19:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        ColorUtility.ToColorCode(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B22:
        // cmp w8, #2
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B25:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        System.String.Format(/* … */);

    B27:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B30;
        if (x21 != 0) goto B39;
        goto B34;

    B30:
        System.String.Format(/* … */);
        if (x21 == 0) goto B34;

    B39:
        CallIndirect(x9);
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string get_Format()
    {
        return Result();
    }

    public void set_Format(string value)
    {
        TailCall(Unresolved);
    }

}
