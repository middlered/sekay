// Sekai.ConnectionNoteView
namespace Sekai;

class ConnectionNoteView
{
    public ConnectionNoteView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override Vector3 CalcNotePosition(ref float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B71;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B73;

    B8:

    B73:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B75;
        if (w8 == 0) goto B14;

    B11:
        if (x25 != 0) goto B15;
        goto B71;

    B75:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        if (x25 == 0) goto B71;

    B15:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B72;
        if (x21 == 0) goto B71;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B76;

    B22:

    B76:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B25:
        if (x26 != 0) goto B29;
        goto B71;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B28:
        UnresolvedCall();
        if (x26 == 0) goto B71;

    B29:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B72;
        if (x21 == 0) goto B71;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B38;
        goto B71;

    B37:
        CallIndirect(x8);
        if (x21 == 0) goto B71;

    B38:
        if (x9 == 0) goto B77;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B40;

    B77:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B78:
        UnresolvedCall();

    B43:
        if (w8 == 0) goto B48;
        if (x26 != 0) goto B49;
        goto B71;

    B48:
        UnresolvedCall();
        if (x26 == 0) goto B71;

    B49:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B72;
        if (x21 == 0) goto B71;
        if (x9 == 0) goto B79;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B53;

    B79:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B80:
        UnresolvedCall();

    B56:
        if (w8 == 0) goto B61;
        if (x24 != 0) goto B62;
        goto B71;

    B61:
        UnresolvedCall();
        if (x24 == 0) goto B71;

    B62:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B72;
        if (x21 == 0) goto B71;
        if (x9 == 0) goto B81;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B81:
        UnresolvedCall();
        goto B86;

    B82:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B78;
        goto B43;

    B84:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B80;
        goto B56;

    B69:

    B86:
        // fcmp s0, s12
        // fcmp s0, #0.0
        CallIndirect(x8);
        // fcmp s0, s12
        // fcmp s0, #0.0
        return Result();

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
    }

    public override void Move()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B100;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B101;

    B8:
        if (x20 == 0) goto B100;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B105;

    B14:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B8;

    B101:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        if (x0 == 0) goto B100;
        TailCall(UnityEngine.Transform.set_localScale);

    B19:

    B105:
        CallIndirect(x8);
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();

    B109:
        if (x0 == 0) goto B100;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.transform;
        CallIndirect(x9);
        if (x20 == 0) goto B100;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x20 == 0) goto B100;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B34;
        goto B100;

    B33:
        CallIndirect(x8);
        if (x21 == 0) goto B100;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B41;
        goto B100;

    B40:
        CallIndirect(x8);
        if (x22 == 0) goto B100;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B48;
        goto B100;

    B47:
        CallIndirect(x8);
        if (x23 == 0) goto B100;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B55;
        goto B100;

    B54:
        CallIndirect(x8);
        if (x8 == 0) goto B100;

    B55:
        if (x0 == 0) goto B100;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B100;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x20 == 0) goto B100;
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B65;
        goto B81;

    B64:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B81;

    B65:
        if (x20 == 0) goto B100;
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #6
        if (ArmCondition.NE) goto B73;
        goto B81;

    B72:
        CallIndirect(x8);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B81;

    B73:
        if (x20 == 0) goto B100;
        if (x9 == 0) goto B78;

    B76:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B76;

    B78:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #7
        if (ArmCondition.EQ) goto B81;
        goto B99;

    B80:
        CallIndirect(x8);
        // cmp w0, #7
        if (ArmCondition.NE) goto B99;

    B81:
        if (x21 == 0) goto B100;
        if (x9 == 0) goto B86;

    B84:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B84;

    B86:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 != 0) goto B89;
        goto B100;

    B88:
        CallIndirect(x8);
        if (x19 == 0) goto B100;

    B89:
        if (x9 == 0) goto B93;

    B91:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B91;

    B93:
        UnresolvedCall();
        goto B112;

    B94:

    B112:
        CallIndirect(x8);
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        LiveUtility.CalcSpriteRendererSize(/* … */);
        if (x20 == 0) goto B100;
        UnityEngine.SpriteRenderer.set_size(/* … */);

    B99:
        return;

    B100:
        UnresolvedCall();
    }

}
