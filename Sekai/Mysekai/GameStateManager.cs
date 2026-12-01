// Sekai.Mysekai.GameStateManager
namespace Sekai.Mysekai;

class GameStateManager
{
    public GameStateManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.GameStateMachine>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void AddContext(MysekaiContextType contextType, MysekaiContextParamBase param)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.GameStateManager.CreateContext(/* … */);
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ChangeState(GameStateType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (x0 == 0) goto B7;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.NE) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B7:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B4;

    B8:
        if (x0 == 0) goto B10;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private MysekaiContextBase CreateContext(MysekaiContextType contextType, MysekaiContextParamBase param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B9;
        if (w20 != 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B8;
        // cmp w10, w9
        if (ArmCondition.LO) goto B17;
        // cmp x8, x1
        if (ArmCondition.NE) goto B17;

    B8:
        CallConstructor<Mysekai.MysekaiBirthdayPartyContext>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        if (x19 == 0) goto B15;
        goto B13;

    B11:
        UnresolvedCall();
        if (x19 == 0) goto B15;

    B13:
        // cmp w10, w9
        if (ArmCondition.LO) goto B17;
        // cmp x8, x1
        if (ArmCondition.NE) goto B17;

    B15:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public T GetContext<T>()
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x21 != 0) goto B20;
        goto B11;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B29;
        return Result();

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B29:
        UnresolvedCall();
    }

    public bool HasContext(MysekaiContextType contextType)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public override bool IsDontDestroy()
    {
        return Result();
    }

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x20 == 0) goto B14;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);

    B13:
        CP.SingletonMonoBehaviour<object>.OnDestroy(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiSingletonMonoBehaviour<object>.OnInitialize(/* … */);
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.GameStateMachine>(/* … */);
        TailCall(Unresolved);
    }

    public void RemoveContext(MysekaiContextType contextType)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        return;
    }

    public GameStateType get_CurrentType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
