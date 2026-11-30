// Sekai.Core.VirtualLive.StateFactory
namespace Sekai.Core.VirtualLive;

class StateFactory
{
    public StateFactory()
    {
        TailCall(System.Object..ctor);
    }

    public static IState[] Create(VirtualLiveBootData bootData)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B60;
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.WaitState>(/* … */);
        if (x19 == 0) goto B60;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B15;
        // cmp w9, w11
        if (ArmCondition.LO) goto B24;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B28;

    B24:
        // cmp w9, w11
        if (ArmCondition.LO) goto B33;

    B25:
        // cmp x11, x10
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.LiveState>(/* … */);
        if (x19 == 0) goto B58;
        UnresolvedCall();
        goto B33;

    B28:
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B30;
        goto B31;

    B30:
        // cmp x9, x8

    B31:
        CallConstructor<Core.VirtualLive.MCState>(/* … */);
        if (x19 == 0) goto B55;
        UnresolvedCall();
        // cmp w9, w11
        if (ArmCondition.HS) goto B25;

    B33:
        // cmp w9, w11
        if (ArmCondition.LO) goto B35;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B39;

    B35:
        // cmp w9, w11
        if (ArmCondition.LO) goto B15;

    B36:
        // cmp x8, x10
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B45;
        goto B46;

    B39:
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B41;
        goto B42;

    B41:
        // cmp x9, x8

    B42:
        CallConstructor<Core.VirtualLive.MCTimelineState>(/* … */);
        if (x19 == 0) goto B56;
        UnresolvedCall();
        // cmp w9, w11
        if (ArmCondition.LO) goto B15;
        goto B36;

    B45:
        // cmp x9, x8

    B46:
        CallConstructor<Core.VirtualLive.VirtualMessageState>(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();
        goto B15;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        if ((w20 & (1UL << 0)) == 0) goto B52;
        if (x19 != 0) goto B54;
        goto B60;

    B52:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.FinalState>(/* … */);
        if (x19 == 0) goto B60;
        UnresolvedCall();

    B54:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B49;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
