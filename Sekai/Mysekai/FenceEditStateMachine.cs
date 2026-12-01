// Sekai.Mysekai.FenceEditStateMachine
namespace Sekai.Mysekai;

class FenceEditStateMachine
{
    public FenceEditStateMachine(FenceEditState editor)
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
        TailCall(Sekai.Mysekai.FenceEditStateMachine.SetUp);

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

    public IFenceEditState GetCurrentIFenceEditState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x19 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void SetUp(FenceEditState editor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.FenceEditPlanningState>(/* … */);
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FenceEditSelectState>(/* … */);
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;
    }

}
