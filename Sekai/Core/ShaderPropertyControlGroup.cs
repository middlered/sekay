// Sekai.Core.ShaderPropertyControlGroup
namespace Sekai.Core;

class ShaderPropertyControlGroup
{
    public ShaderPropertyControlGroup()
    {
        TailCall(Sekai.Timeline.Common.ControlGroupBase..ctor);
    }

    public void ClearProperties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x21 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B25;

    B6:
        UnresolvedCall();

    B7:
        CallIndirect(x8);

    B8:
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;

    B25:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if (x9 == 0) goto B6;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;
        goto B6;

    B21:
        goto B7;

    B22:
        TailCall(Unresolved);

    B23:
        UnresolvedCall();
    }

    public IShaderProperty GetProperty(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B13;
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.LE) goto B13;

    B9:
        Core.ShaderPropertyControlGroup.InitializeIfNeed(/* … */);
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        return Result();

    B12:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.GT) goto B9;

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public int GetPropertyCount()
    {
        Core.ShaderPropertyControlGroup.InitializeIfNeed(/* … */);
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void InitializeIfNeed()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

}
