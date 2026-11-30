// Sekai.FlickNoteView
namespace Sekai;

class FlickNoteView
{
    static FlickNoteView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public FlickNoteView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Move()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        BaseNoteView.Move(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // fcmp s0, #0.0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B11;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B11;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B11:
        UnresolvedCall();
    }

    public override void Spawn(INote note, float posZ)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        BaseNoteView.Spawn(/* … */);
        if (x19 == 0) goto B86;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B16;
        goto B86;

    B15:
        CallIndirect(x8);
        if (x8 == 0) goto B86;

    B16:
        // cmp w9, w8
        // cmp w9, #0
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.transform;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B27;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 != 0) goto B30;
        goto B86;

    B26:
        CallIndirect(x8);
        if (w0 != 0) goto B22;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x21 == 0) goto B86;

    B30:
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.transform;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B41;

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x21 != 0) goto B44;
        goto B86;

    B40:
        CallIndirect(x8);
        if (w0 != 0) goto B36;

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x21 == 0) goto B86;

    B44:
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B49;
        if (x9 == 0) goto B49;
        // cmp w23, w9
        if (ArmCondition.HS) goto B87;
        if (x0 != 0) goto B50;
        goto B86;

    B49:
        if (x0 == 0) goto B86;

    B50:
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x8 == 0) goto B55;
        if (x9 == 0) goto B55;
        // cmp w23, w9
        if (ArmCondition.HS) goto B87;
        if (x0 != 0) goto B56;
        goto B86;

    B55:
        if (x0 == 0) goto B86;

    B56:
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B63;
        goto B86;

    B62:
        CallIndirect(x8);
        if (x20 == 0) goto B86;

    B63:
        // cmp w0, #0
        UnresolvedCall();
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);
        // cmp w0, #0
        UnresolvedCall();
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.transform;
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.NE) goto B81;
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x20 == 0) goto B86;
        UnityEngine.Transform.set_localScale(/* … */);
        goto B85;

    B81:
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x20 == 0) goto B86;
        UnityEngine.Transform.set_localScale(/* … */);

    B85:
        TailCall(UnityEngine.Transform.set_localEulerAngles);

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
    }

}
