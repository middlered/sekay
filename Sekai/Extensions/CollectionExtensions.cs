// Sekai.Extensions.CollectionExtensions
namespace Sekai.Extensions;

class CollectionExtensions
{
    public static IEnumerable<IEnumerable<T>> Chunk<T>(IReadOnlyCollection<T> source, int size)
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B2:
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Extensions.CollectionExtensions.<Chunk>d__7<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;
        goto B3;

    B7:
        UnresolvedCall();
    }

    void Sekai_Extensions_CollectionExtensions__ForEach___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* ie, System_Action_T__int__o* action, const MethodInfo_1C4BFC0* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B5:
        if ((w9 & (1UL << 0)) == 0) goto B17;

    B6:
        if (x23 == 0) goto B18;

    B7:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B30;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B16:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B6;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B65;
        if (w8 == 0) goto B66;

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B67;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B8;

    B28:
        UnresolvedCall();

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B32:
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
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x22 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        if (x22 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B70;
        if ((w8 & (1UL << 31)) != 0) goto B52;

    B52:
        CallIndirect(x8);
        if (x22 != 0) goto B32;

    B53:
        UnresolvedCall();
        goto B73;

    B54:
        if (x20 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x19 != 0) goto B72;
        // cmp x9, x8
        if (ArmCondition.NE) goto B74;
        return;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B66:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B69:
        UnresolvedCall();
        goto B73;

    B70:
        UnresolvedCall();
        goto B73;

    B71:
        UnresolvedCall();
        goto B73;

    B72:
        UnresolvedCall();

    B73:

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B55;
        goto B62;

    B86:
        UnresolvedCall();
        goto B75;
        if (w1 == 0) goto B75;
        UnresolvedCall();
    }

    void Sekai_Extensions_CollectionExtensions__ForEach___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* ie, System_Action_T__o* action, const MethodInfo_1C4BED4* method) // Native signature
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        UnresolvedCall();
        CallConstructor<Extensions.CollectionExtensions.<>c__DisplayClass3_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Extensions.CollectionExtensions.<>c__DisplayClass3_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    bool Sekai_Extensions_CollectionExtensions__IsNullOrEmpty___Il2CppFullySharedGenericType_ (System_Collections_Generic_ICollection_T__o* ie, const MethodInfo_1C4C554* method) // Native signature
    {
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B12;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B2;

    B10:
        return Result();

    B11:

    B12:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();
    }

    bool Sekai_Extensions_CollectionExtensions__IsNullOrEmpty___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* ie, const MethodInfo_1C4C618* method) // Native signature
    {
        if (x8 == 0) goto B3;
        if (x19 == 0) goto B4;

    B2:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B3:
        UnresolvedCall();
        if (x19 != 0) goto B2;

    B4:
        return Result();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_Extensions_CollectionExtensions__RandomPick___Il2CppFullySharedGenericType_ (System_Collections_Generic_IEnumerable_T__o* source, const MethodInfo_1C4C674* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        if (x24 == 0) goto B8;
        CallIndirect(x9);
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_Extensions_CollectionExtensions__RandomPick___Il2CppFullySharedGenericType_ (System_Collections_Generic_List_T__o* ie, const MethodInfo_1C4C7D0* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x20 != 0) goto B6;
        goto B16;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B16;

    B13:
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        return Result();

    B15:
        CallIndirect(x8);
        if (w0 != 0) goto B13;

    B16:
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_Extensions_CollectionExtensions__RandomPick___Il2CppFullySharedGenericType_ (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array* ie, const MethodInfo_1C4C97C* method) // Native signature
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B16;

    B13:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B17;
        TailCall(Unresolved);

    B15:
        CallIndirect(x8);
        if (w0 != 0) goto B13;

    B16:
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 10.
}
