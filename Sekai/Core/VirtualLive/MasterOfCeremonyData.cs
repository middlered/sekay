// Sekai.Core.VirtualLive.MasterOfCeremonyData
namespace Sekai.Core.VirtualLive;

class MasterOfCeremonyData
{
    public MasterOfCeremonyData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    private void AddList(List<BaseEvent> list, BaseEvent[] baseEvents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x19 == 0) goto B5;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B5:
        return;
    }

    public static MasterOfCeremonyData Create(string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.ScriptableObject.CreateInstance<object>(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public BaseEvent[] GetEventArray()
    {
        // Generated implementations: 2, 56 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp x19, #0
        // ccmp x21, #0, #4, ne
        if (ArmCondition.NE) goto B6;
        goto B8;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp x19, #0
        // ccmp x21, #0, #4, ne
        if (ArmCondition.NE) goto B10;
        goto B12;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp x19, #0
        // ccmp x21, #0, #4, ne
        if (ArmCondition.NE) goto B14;
        goto B16;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B20;
        if (x21 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        if (x19 == 0) goto B25;
        if (x21 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        if (x19 == 0) goto B30;
        if (x21 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        if (x19 == 0) goto B35;
        if (x21 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        if (x19 == 0) goto B40;
        if (x21 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        if (x19 == 0) goto B45;
        if (x21 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        if (x19 == 0) goto B50;
        if (x21 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        if (x19 == 0) goto B55;
        if (x21 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        if (x19 == 0) goto B60;
        if (x21 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        if (x19 == 0) goto B65;
        if (x21 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        if (x19 == 0) goto B70;
        if (x21 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        if (x19 == 0) goto B75;
        if (x21 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        if (x19 == 0) goto B80;
        if (x21 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        if (x19 == 0) goto B85;
        if (x21 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        goto B86;

    B85:

    B86:
        if (x19 == 0) goto B90;
        if (x21 == 0) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        goto B91;

    B90:

    B91:
        if (x19 == 0) goto B95;
        if (x21 == 0) goto B95;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        goto B96;

    B95:

    B96:
        if (x19 == 0) goto B100;
        if (x21 == 0) goto B100;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();
        goto B101;

    B100:

    B101:
        if (x19 == 0) goto B104;
        if (x20 == 0) goto B104;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B104:
        if (w8 == 0) goto B107;
        if (x20 != 0) goto B111;
        goto B108;

    B107:
        UnresolvedCall();
        if (x20 != 0) goto B111;

    B108:
        if (w9 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B111:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B113;
        UnresolvedCall();

    B113:
        if (x20 != 0) goto B117;
        if (w9 != 0) goto B116;
        UnresolvedCall();

    B116:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B117:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

}
