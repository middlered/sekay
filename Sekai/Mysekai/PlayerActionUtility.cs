// Sekai.Mysekai.PlayerActionUtility
namespace Sekai.Mysekai;

class PlayerActionUtility
{
    public PlayerActionUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static ValueTuple<MysekaiUniqueID, ICollisionObject> ChangeCollidedNextTarget(MysekaiUniqueID currentId)
    {
        // Generated implementations: 1, 112 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B34;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.ObjectCollisionManager.GetCollideObjectList(/* … */);
        if (x0 == 0) goto B34;
        // cmp w8, #2
        if (ArmCondition.LT) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B16;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B20;

    B16:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;

    B17:
        // cmp x8, x10
        if (ArmCondition.NE) goto B7;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();
        goto B7;

    B20:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        goto B17;

    B23:
        goto B33;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (w8 == 0) goto B29;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;

    B27:
        if (x20 == 0) goto B34;
        goto B32;

    B29:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B30:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);

    B32:
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);

    B33:
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ICollisionObject[] GetNearCollisionObjects()
    {
        // Generated implementations: 1, 316 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.ObjectCollisionManager.GetCollideObjectList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
    }

}
