// Sekai.CustomProfile.RotationCommand
namespace Sekai.CustomProfile;

class RotationCommand
{
    public RotationCommand(IContentAccesable accesable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B10:

    B11:
        CallIndirect(x8);
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B16:
        _ = UnityEngine.Transform.rotation;
        return Result();

    B17:
        CallIndirect(x8);
        if (x0 != 0) goto B16;

    B18:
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
        _ = UnityEngine.Transform.rotation;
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
        UnityEngine.Transform.set_rotation(/* … */);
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
        UnityEngine.Transform.set_rotation(/* … */);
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
