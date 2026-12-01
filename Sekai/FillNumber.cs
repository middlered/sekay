// Sekai.FillNumber
namespace Sekai;

class FillNumber
{
    public FillNumber()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnEnable()
    {
        TailCall(Sekai.FillNumber.UpdateNumber);
    }

    public void SetNumber(int number)
    {
        TailCall(Sekai.FillNumber.UpdateNumber);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void Start()
    {
        TailCall(Sekai.FillNumber.Setup);
    }

    public void UpdateNumber()
    {
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w9 == 0) goto B34;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B32;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B28;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B10:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B30;
        // cmp w23, #1
        if (ArmCondition.LT) goto B37;

    B36:
        System.String.Concat(/* … */);
        if (ArmCondition.NE) goto B36;

    B37:
        UnresolvedCall();
        if (x0 == 0) goto B30;
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        ColorUtility.ToColorCode(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        ColorUtility.ToColorCode(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x21 == 0) goto B30;
        CallIndirect(x9);

    B28:
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

}
