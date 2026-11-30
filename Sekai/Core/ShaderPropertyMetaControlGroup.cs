// Sekai.Core.ShaderPropertyMetaControlGroup
namespace Sekai.Core;

class ShaderPropertyMetaControlGroup
{
    public ShaderPropertyMetaControlGroup()
    {
        TailCall(Sekai.Timeline.Common.ControlGroupBase..ctor);
    }

    public void ClearControlGroups()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B7;

    B6:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B11;

    B7:
        if (x0 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.NE) goto B6;
        Core.ShaderPropertyControlGroup.ClearProperties(/* … */);
        goto B6;

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public IShaderPropertyControlGroup GetControlGroup(int index)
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
        Core.ShaderPropertyMetaControlGroup.InitializeIfNeed(/* … */);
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

    public int GetControlGroupCount()
    {
        Core.ShaderPropertyMetaControlGroup.InitializeIfNeed(/* … */);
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
