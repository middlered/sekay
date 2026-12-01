// Sekai.CustomProfile.InverseCommand
namespace Sekai.CustomProfile;

class InverseCommand
{
    public InverseCommand(IContentAccesable accesable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B12;
        goto B32;

    B11:
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B12:
        _ = UnityEngine.Transform.localScale;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B32;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B19:
        UnityEngine.Transform.set_localScale(/* … */);
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B30:
        _ = UnityEngine.Transform.localScale;
        return Result();

    B31:
        CallIndirect(x8);
        if (x0 != 0) goto B30;

    B32:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        return;
    }

    public override void Execute()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B17:
        _ = UnityEngine.Transform.localScale;
        if (x9 == 0) goto B18;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B18:
        UnresolvedCall();
        goto B19;

    B13:
        CallIndirect(x8);
        if (x0 != 0) goto B17;

    B14:
        UnresolvedCall();

    B15:

    B19:
        TailJumpIndirect(x2);
    }

    public override void Redo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B18;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B10:
        UnityEngine.Transform.set_localScale(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        TailJumpIndirect(x2);

    B18:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B18;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B10:
        UnityEngine.Transform.set_localScale(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        TailJumpIndirect(x2);

    B18:
        UnresolvedCall();
    }

}
