// Sekai.ActionSetAreaItem
namespace Sekai;

class ActionSetAreaItem
{
    public ActionSetAreaItem()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsSame(ActionSetAreaItem item)
    {
        if (x1 == 0) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B3;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        // cmp w8, w9
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsSame(int categoryId, string animatonName, bool isLoop)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B6;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return Result();

    B6:
        return Result();

    B3:
        // cmp w8, w19
        return Result();
    }

}
