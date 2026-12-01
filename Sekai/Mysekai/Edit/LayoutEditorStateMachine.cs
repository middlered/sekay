// Sekai.Mysekai.Edit.LayoutEditorStateMachine
namespace Sekai.Mysekai.Edit;

class LayoutEditorStateMachine
{
    public LayoutEditorStateMachine(SiteLayoutEditor editor)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B15;

    B12:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B3;

    B7:
        _ = System.Array.Length;
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Mysekai.Edit.LayoutEditorStateMachine.SetUp);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B12;

    B15:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;

    B3:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        TailJumpIndirect(x2);
    }

    private void SetUp(SiteLayoutEditor editor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.FloorEditState>(/* … */);
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.WallEditState>(/* … */);
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FenceEditState>(/* … */);
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.RoadEditState>(/* … */);
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.SiteEnvironmentEditState>(/* … */);
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;
    }

}
