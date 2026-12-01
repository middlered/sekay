// Sekai.LongNoteView
namespace Sekai;

class LongNoteView
{
    public LongNoteView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override Vector3 CalcNotePosition(ref float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B80;

    B8:

    B80:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B82;
        if (w8 == 0) goto B14;

    B11:
        if (x25 != 0) goto B15;
        goto B75;

    B82:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        if (x25 == 0) goto B75;

    B15:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B78;
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B83;

    B22:

    B83:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B25:
        if (x26 != 0) goto B29;
        goto B75;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B28:
        UnresolvedCall();
        if (x26 == 0) goto B75;

    B29:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B78;
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B38;
        goto B75;

    B37:
        CallIndirect(x8);
        if (x21 == 0) goto B75;

    B38:
        if (x9 == 0) goto B84;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B40;

    B84:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B85:
        UnresolvedCall();

    B43:
        if (w8 == 0) goto B48;
        if (x26 != 0) goto B49;
        goto B75;

    B48:
        UnresolvedCall();
        if (x26 == 0) goto B75;

    B49:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B78;
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B86;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B53;

    B86:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B87:
        UnresolvedCall();

    B56:
        if (w8 == 0) goto B61;
        if (x24 != 0) goto B62;
        goto B75;

    B61:
        UnresolvedCall();
        if (x24 == 0) goto B75;

    B62:
        // fcmp s0, s1
        // cmp w8, w9
        if (ArmCondition.HS) goto B78;
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B75;

    B88:
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B93;

    B89:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B85;
        goto B43;

    B91:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B87;
        goto B56;

    B74:
        CallIndirect(x8);
        if (x21 != 0) goto B88;

    B75:
        UnresolvedCall();

    B76:

    B93:
        CallIndirect(x8);
        // cmp w0, #2
        // fcmp s1, s4
        // fcmp s1, #0.0
        // fcmp s3, s4
        // fcmp s3, #0.0
        return Result();

    B78:
        UnresolvedCall();
    }

    protected float CalcProgress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B10;

    B9:
        CallIndirect(x8);
        if (x0 != 0) goto B18;

    B10:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B18;
        goto B27;

    B17:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B27;

    B18:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B37;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B21;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        // fcmp s1, s0
        if (ArmCondition.GE) goto B24;

    B27:
        if (x19 == 0) goto B36;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B40;

    B33:

    B40:
        CallIndirect(x8);

    B24:
        if (w8 == 0) goto B42;
        TailCall(Sekai.Live.LiveConfig.GetNoteViewProgress);

    B42:
        UnresolvedCall();
        TailCall(Sekai.Live.LiveConfig.GetNoteViewProgress);

    B36:
        UnresolvedCall();
    }

    public override void Move()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B75;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B80;

    B76:
        LongNoteView.CalcProgress(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x0 == 0) goto B75;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.transform;
        CallIndirect(x9);
        if (x20 == 0) goto B75;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x20 == 0) goto B75;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B25;
        goto B75;

    B19:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B76;

    B80:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (x0 == 0) goto B75;
        TailCall(UnityEngine.Transform.set_localScale);

    B24:
        CallIndirect(x8);
        if (x21 == 0) goto B75;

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
        goto B75;

    B31:
        CallIndirect(x8);
        if (x22 == 0) goto B75;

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
        goto B75;

    B38:
        CallIndirect(x8);
        if (x23 == 0) goto B75;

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
        goto B75;

    B45:
        CallIndirect(x8);
        if (x8 == 0) goto B75;

    B46:
        if (x0 == 0) goto B75;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x20 == 0) goto B75;
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B56;
        goto B74;

    B55:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B74;

    B56:
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 != 0) goto B64;
        goto B75;

    B63:
        CallIndirect(x8);
        if (x19 == 0) goto B75;

    B64:
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B84;

    B69:

    B84:
        CallIndirect(x8);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        LiveUtility.CalcSpriteRendererSize(/* … */);
        if (x20 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_size(/* … */);

    B74:
        return;

    B75:
        UnresolvedCall();
    }

}
