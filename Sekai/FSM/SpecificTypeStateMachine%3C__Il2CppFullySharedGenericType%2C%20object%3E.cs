// Sekai.FSM.SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>
namespace Sekai.FSM;

class SpecificTypeStateMachine<__Il2CppFullySharedGenericType, object>
{
    public SpecificTypeStateMachine(int capacity = 4)
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void Add(TKey key, TState state)
    {
        // cmp w28, #0
        UnresolvedCall();
        if (x26 == 0) goto B13;
        if ((w28 & (1UL << 31)) != 0) goto B3;

    B3:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        // cmp w8, #0
        UnresolvedCall();
        if (x26 == 0) goto B13;
        if ((w9 & (1UL << 31)) != 0) goto B7;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w25, #0
        UnresolvedCall();
        if (x24 == 0) goto B13;
        if ((w25 & (1UL << 31)) != 0) goto B10;

    B10:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void ChangeTo(TKey to)
    {
        // cmp w22, #0
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if ((w22 & (1UL << 31)) != 0) goto B3;

    B3:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void Clear()
    {
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public bool ContainsKey(TKey key)
    {
        // cmp w22, #0
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if ((w22 & (1UL << 31)) != 0) goto B3;

    B3:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void Enter()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Enter);

    B5:
        UnresolvedCall();
    }

    public void Exit()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit);

    B5:
        UnresolvedCall();
    }

    public void Remove(TKey key)
    {
        // cmp w27, #0
        UnresolvedCall();
        if (x25 == 0) goto B8;
        if ((w27 & (1UL << 31)) != 0) goto B3;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w24, #0
        UnresolvedCall();
        if (x23 == 0) goto B8;
        if ((w24 & (1UL << 31)) != 0) goto B6;

    B6:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void Update()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B5:
        UnresolvedCall();
    }

    public TKey get_CurrentKey()
    {
        if (x0 == 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public TState get_CurrentState()
    {
        if (x8 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B6;
        if ((w9 & (1UL << 31)) != 0) goto B4;

    B4:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public List<IState> get_StateList()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

}
