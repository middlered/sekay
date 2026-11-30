// Sekai.Mysekai.Edit.LayoutEditorStateMachine
namespace Sekai.Mysekai.Edit;

class LayoutEditorStateMachine
{
    public LayoutEditorStateMachine(SiteLayoutEditor editor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B8;
        _ = System.Array.Length;
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Mysekai.Edit.LayoutEditorStateMachine.SetUp);

    B8:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
