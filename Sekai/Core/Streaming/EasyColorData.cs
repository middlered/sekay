// Sekai.Core.Streaming.EasyColorData
namespace Sekai.Core.Streaming;

class EasyColorData
{
    public EasyColorData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void CopyFrom(EasyColorData other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B59;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;

    B15:
        // cmp w21, w8
        if (ArmCondition.GE) goto B40;
        if (x22 == 0) goto B45;
        // cmp w21, w8
        if (ArmCondition.LT) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        if (x8 != 0) goto B15;
        goto B45;

    B40:
        if (x22 == 0) goto B45;

    B42:
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.LE) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x22 != 0) goto B42;

    B45:
        UnresolvedCall();

    B46:
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        return;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
