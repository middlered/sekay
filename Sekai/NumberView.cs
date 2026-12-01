// Sekai.NumberView
namespace Sekai;

class NumberView
{
    public NumberView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private int CalculateDigit(int number)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w20, #0

    B6:
        // cmp w22, w23
        if (ArmCondition.GE) goto B6;
        // cmp w20, w8
        if (ArmCondition.LE) goto B18;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B10:
        if (w8 == 0) goto B29;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);

    B16:
        // cmp w20, w8
        if (ArmCondition.GT) goto B16;
        // cmp w8, w24

    B18:
        if (ArmCondition.MI) goto B23;
        if (x11 == 0) goto B32;

    B38:
        // cmp x9, x8
        if (ArmCondition.LS) goto B31;
        if (ArmCondition.GT) goto B38;

    B23:
        return Result();

    B24:
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public void Setup(Color defaultColor, Color surplusColor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        goto B9;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Inequality(/* … */);

    B9:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B29:
        // cmp w25, w1
        if (ArmCondition.GE) goto B27;
        // cmp w9, #0
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B26;
        // cmp w25, w9
        if (ArmCondition.HS) goto B28;
        if (x9 == 0) goto B26;
        if (w10 == 0) goto B28;
        if (x0 == 0) goto B26;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x8 == 0) goto B26;
        // cmp w25, w9
        if (ArmCondition.HS) goto B28;
        if (x8 != 0) goto B29;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.NumberView.UpdateColor);

    B28:
        UnresolvedCall();
    }

    public void Setup(string color, string surplusColor = "#ffffff00")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        TailCall(Sekai.NumberView.Setup);
    }

    public void UpdateAlpha(float alpha)
    {
        // fcmp s0, s2
        // fcmp s0, #0.0
        // fcmp s1, s0
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x8 == 0) goto B12;
        // cmp w10, #1
        if (ArmCondition.LT) goto B11;
        // cmp x9, #2
        if (ArmCondition.HS) goto B6;
        goto B9;

    B6:

    B7:
        if (ArmCondition.NE) goto B7;
        if (x11 == 0) goto B11;

    B9:

    B10:
        if (ArmCondition.NE) goto B10;

    B11:
        TailCall(Sekai.NumberView.UpdateColor);

    B12:
        UnresolvedCall();
    }

    private void UpdateColor()
    {
        if (x8 == 0) goto B13;
        goto B4;

    B2:

    B3:
        if (x8 == 0) goto B13;

    B4:
        // cmp x20, x9
        if (ArmCondition.GE) goto B12;
        if (x9 == 0) goto B13;
        // cmp x20, x10
        if (ArmCondition.HS) goto B11;
        // cmp w10, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B13;
        // cmp w8, #0
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 == 0) goto B13;
        // cmp x20, x9
        if (ArmCondition.LO) goto B2;

    B11:
        UnresolvedCall();

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void UpdateNumber(int number)
    {
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        NumberView.CalculateDigit(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        // cmp w8, #0
        // cmp w24, #1
        if (ArmCondition.LT) goto B99;
        if (x8 == 0) goto B75;
        // cmp w22, w9
        if (ArmCondition.HS) goto B76;
        if (x0 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x20 == 0) goto B75;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w22, w8
        if (ArmCondition.HS) goto B76;
        if (x8 == 0) goto B75;
        // cmp w22, w9
        if (ArmCondition.HS) goto B76;

    B79:
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B82;
        // cmp w24, #0
        if (ArmCondition.GE) goto B83;
        goto B43;

    B82:
        if (ArmCondition.LT) goto B43;

    B83:
        goto B21;

    B84:
        // cmp x26, x25
        if (ArmCondition.EQ) goto B43;

    B21:
        if (x8 == 0) goto B75;
        // cmp w9, #0
        // cmp w11, w9
        if (ArmCondition.HS) goto B76;
        if (x9 == 0) goto B75;
        // cmp x22, w10, sxtw
        if (ArmCondition.GE) goto B37;
        if ((w20 & (1UL << 31)) != 0) goto B37;
        if (x11 == 0) goto B75;
        // cmp w20, w12
        if (ArmCondition.GE) goto B38;
        if (x8 == 0) goto B75;
        // cmp x22, w12, sxtw
        if (ArmCondition.GE) goto B93;
        // cmp x22, x12
        if (ArmCondition.HS) goto B76;
        // cmp w12, w20
        if (ArmCondition.EQ) goto B93;
        // cmp x22, x10
        if (ArmCondition.HS) goto B76;
        if (x0 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x8 == 0) goto B75;
        // cmp x22, x9
        if (ArmCondition.HS) goto B76;
        goto B93;

    B37:

    B38:
        if (x8 == 0) goto B75;

    B93:
        // cmp x22, w9, sxtw
        if (ArmCondition.GE) goto B84;
        // cmp x22, x9
        if (ArmCondition.HS) goto B76;
        // cmp w9, #1
        if (ArmCondition.NE) goto B84;
        goto B84;

    B43:
        if (x8 == 0) goto B75;
        // cmp w9, #0
        goto B46;

    B45:
        if (x8 == 0) goto B75;

    B46:
        // cmp x20, w11, sxtw
        if (ArmCondition.GE) goto B62;
        if (x9 == 0) goto B75;
        // cmp x20, w10, sxtw
        if (ArmCondition.GE) goto B58;
        // cmp w20, w10
        if (ArmCondition.HS) goto B76;
        if (w12 == 0) goto B58;
        // cmp w20, w11
        if (ArmCondition.HS) goto B76;
        if (x9 == 0) goto B75;
        if (w10 == 0) goto B76;
        if (x0 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x9 == 0) goto B75;
        // cmp w20, w10
        if (ArmCondition.HS) goto B76;

    B58:
        // cmp x20, w10, sxtw
        if (ArmCondition.GE) goto B45;
        // cmp w20, w10
        if (ArmCondition.HS) goto B76;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        goto B45;

    B62:
        TailCall(Sekai.NumberView.UpdateColor);

    B99:
        if ((w24 & (1UL << 31)) != 0) goto B71;
        if (x8 == 0) goto B75;
        // cmp w22, w9
        if (ArmCondition.HS) goto B76;
        if (x0 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x8 == 0) goto B75;
        // cmp w22, w9
        if (ArmCondition.HS) goto B76;
        // cmp w22, w9
        if (ArmCondition.LO) goto B79;
        goto B76;

    B71:
        if (x8 == 0) goto B75;
        // cmp w22, w9
        if (ArmCondition.HS) goto B76;
        if (x0 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x20 != 0) goto B8;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
    }

}
