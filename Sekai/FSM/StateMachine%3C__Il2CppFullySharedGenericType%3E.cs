// Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>
namespace Sekai.FSM;

class StateMachine<__Il2CppFullySharedGenericType>
{
    public StateMachine(int capacity = 4)
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Add(TKey key, IState state)
    {
        UnresolvedCall();
        // cmp w27, #0
        UnresolvedCall();
        if (x25 == 0) goto B10;
        if ((w27 & (1UL << 31)) != 0) goto B3;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if (x24 == 0) goto B10;
        if ((w9 & (1UL << 31)) != 0) goto B7;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void ChangeTo(TKey to)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B47;
        UnresolvedCall();
        if (x25 == 0) goto B45;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if (x25 == 0) goto B45;
        if ((w9 & (1UL << 31)) != 0) goto B14;

    B14:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B19;
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if (x25 == 0) goto B45;
        if ((w9 & (1UL << 31)) != 0) goto B48;

    B48:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B19:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B21:
        if (w8 == 0) goto B43;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);

    B27:
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B29;
        goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B39;
        UnresolvedCall();
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        // cmp x9, x8
        if (ArmCondition.NE) goto B46;
        return;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public void Clear()
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B2:
        UnresolvedCall();
    }

    public bool ContainsKey(TKey key)
    {
        UnresolvedCall();
        if (x22 == 0) goto B3;
        // cmp w25, #0
        UnresolvedCall();
        if ((w25 & (1UL << 31)) != 0) goto B4;
        goto B5;

    B3:
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);

    B6:
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public void Enter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public void Exit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x21 == 0) goto B12;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void Remove(TKey key)
    {
        UnresolvedCall();
        // cmp w26, #0
        UnresolvedCall();
        if (x24 == 0) goto B10;
        if ((w26 & (1UL << 31)) != 0) goto B3;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if (x23 == 0) goto B10;
        if ((w9 & (1UL << 31)) != 0) goto B7;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B8:
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public TKey get_CurrentKey()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public IState get_CurrentState()
    {
        UnresolvedCall();
        return Result();
    }

    public List<IState> get_StateList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void set_CurrentKey(TKey value)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

}
