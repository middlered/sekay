// Sekai.SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>
namespace Sekai.SuperVirtualLive;

class PlayerNotifyProperty<__Il2CppFullySharedGenericType>
{
    public PlayerNotifyProperty(T value)
    {
        CallConstructor<System.Object>(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public static PlayerNotifyProperty<T> Create(T value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B6;

    B5:

    B6:
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if ((w8 & (1UL << 31)) != 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        CallConstructor<SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) == 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    public void Set(T value)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B4;
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B3;

    B3:
        CallIndirect(x8);

    B4:
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        return;

    B6:
        UnresolvedCall();
    }

    public Action<T> get_OnValueChanged()
    {
        UnresolvedCall();
        return Result();
    }

    public T get_Value()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void set_OnValueChanged(Action<T> value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
