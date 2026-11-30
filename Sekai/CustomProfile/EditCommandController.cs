// Sekai.CustomProfile.EditCommandController
namespace Sekai.CustomProfile;

class EditCommandController
{
    public EditCommandController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void AllUndo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B7;

    B4:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        // cmp w20, #0
        if (ArmCondition.GT) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x20 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B11;
        System.Array.Clear(/* … */);

    B11:
        return;

    B12:
        return;
    }

    public void Execute(EditCommandBase command)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        // cmp w8, w9
        if (ArmCondition.GE) goto B10;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 != 0) goto B5;
        goto B13;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveRange(/* … */);
        if (x0 == 0) goto B13;

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

    public void Redo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        // cmp w1, w9
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Undo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w1 & (1UL << 31)) != 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public bool get_CanRedo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w9, w8
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_CanUndo()
    {
        return Result();
    }

    public int get_HistoryCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_Seek()
    {
        return Result();
    }

}
