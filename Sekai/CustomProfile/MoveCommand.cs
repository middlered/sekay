// Sekai.CustomProfile.MoveCommand
namespace Sekai.CustomProfile;

class MoveCommand
{
    public MoveCommand(IContentAccesable accesable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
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
        _ = UnityEngine.RectTransform.anchoredPosition;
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
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x9 == 0) goto B18;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B10;

    B18:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B13:
        CallIndirect(x8);
        if (x0 != 0) goto B17;

    B14:
        UnresolvedCall();

    B19:
        TailJumpIndirect(x2);
    }

    public override void Redo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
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
        if (x20 == 0) goto B17;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B15:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B15;

    B17:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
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
        if (x20 == 0) goto B17;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B15:
        TailCall(UnityEngine.Transform.set_localPosition);

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B15;

    B17:
        UnresolvedCall();
    }

}
