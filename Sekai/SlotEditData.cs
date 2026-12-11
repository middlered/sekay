// Sekai.SlotEditData
namespace Sekai;

class SlotEditData
{
    public SlotEditData()
    {
        TailCall(System.Object..ctor);
    }

    public SlotEditData Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public static SlotEditData CreateEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool Equals(SlotEditData other)
    {
        if (x1 == 0) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        // cmp w8, w9

    B4:
        return Result();

    B5:
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B5:
        return Result();

    B6:
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B5;
        // cmp w8, w9
        return Result();

    B10:
        return Result();
    }

    public override int GetHashCode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        System.Boolean.GetHashCode(/* … */);
        return Result();

    B6:
        if (w8 != 0) goto B5;
        goto B4;
    }

    public bool get_IsEmpty()
    {
        // cmp w8, #1
        return Result();
    }

}
