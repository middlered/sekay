// Sekai.FrictionLongNoteView
namespace Sekai;

class FrictionLongNoteView
{
    public FrictionLongNoteView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Move()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B92;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B97;

    B93:
        LongNoteView.CalcProgress(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();

    B95:
        if (x0 == 0) goto B92;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.transform;
        CallIndirect(x9);
        if (x20 == 0) goto B92;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x20 == 0) goto B92;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B25;
        goto B92;

    B19:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B93;

    B97:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();

    B99:
        if (x0 == 0) goto B92;
        TailCall(UnityEngine.Transform.set_localScale);

    B24:
        CallIndirect(x8);
        if (x21 == 0) goto B92;

    B25:
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B32;
        goto B92;

    B31:
        CallIndirect(x8);
        if (x22 == 0) goto B92;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B39;
        goto B92;

    B38:
        CallIndirect(x8);
        if (x23 == 0) goto B92;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B46;
        goto B92;

    B45:
        CallIndirect(x8);
        if (x8 == 0) goto B92;

    B46:
        if (x0 == 0) goto B92;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B92;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x0 == 0) goto B92;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x20 == 0) goto B92;
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B57;
        goto B73;

    B56:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B73;

    B57:
        if (x20 == 0) goto B92;
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #6
        if (ArmCondition.NE) goto B65;
        goto B73;

    B64:
        CallIndirect(x8);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B73;

    B65:
        if (x20 == 0) goto B92;
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #7
        if (ArmCondition.EQ) goto B73;
        goto B91;

    B72:
        CallIndirect(x8);
        // cmp w0, #7
        if (ArmCondition.NE) goto B91;

    B73:
        if (x21 == 0) goto B92;
        if (x9 == 0) goto B78;

    B76:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B76;

    B78:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 != 0) goto B81;
        goto B92;

    B80:
        CallIndirect(x8);
        if (x19 == 0) goto B92;

    B81:
        if (x9 == 0) goto B85;

    B83:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B83;

    B85:
        UnresolvedCall();
        goto B102;

    B86:

    B102:
        CallIndirect(x8);
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        LiveUtility.CalcSpriteRendererSize(/* … */);
        if (x20 == 0) goto B92;
        UnityEngine.SpriteRenderer.set_size(/* … */);

    B91:
        return;

    B92:
        UnresolvedCall();
    }

}
