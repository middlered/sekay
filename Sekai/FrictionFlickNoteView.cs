// Sekai.FrictionFlickNoteView
namespace Sekai;

class FrictionFlickNoteView
{
    public FrictionFlickNoteView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Move()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B65;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B66;

    B8:
        if (x20 == 0) goto B65;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B70;

    B14:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B8;

    B66:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x0 == 0) goto B65;
        TailCall(UnityEngine.Transform.set_localScale);

    B19:

    B70:
        CallIndirect(x8);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        _ = UnityEngine.Component.transform;
        CallIndirect(x9);
        if (x20 == 0) goto B65;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x0 == 0) goto B65;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x20 == 0) goto B65;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B34;
        goto B65;

    B33:
        CallIndirect(x8);
        if (x21 == 0) goto B65;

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
        goto B65;

    B40:
        CallIndirect(x8);
        if (x22 == 0) goto B65;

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
        goto B65;

    B47:
        CallIndirect(x8);
        if (x23 == 0) goto B65;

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
        goto B65;

    B54:
        CallIndirect(x8);
        if (x8 == 0) goto B65;

    B55:
        if (x0 == 0) goto B65;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B65;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x0 == 0) goto B65;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        // fcmp s0, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x20 == 0) goto B65;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B65;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s2, #0.0
        UnityEngine.SpriteRenderer.set_color(/* … */);
        return;

    B65:
        UnresolvedCall();
    }

}
