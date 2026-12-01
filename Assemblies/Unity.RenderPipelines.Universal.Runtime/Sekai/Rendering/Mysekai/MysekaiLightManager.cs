// Sekai.Rendering.Mysekai.MysekaiLightManager
namespace Sekai.Rendering.Mysekai;

class MysekaiLightManager
{
    static MysekaiLightManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiLightManager()
    {
        TailCall(System.Object..ctor);
    }

    public static void ClearCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x19 == 0) goto B8;

    B3:
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        TailCall(System.Array.Clear);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return;
    }

    public static void Remove(MysekaiLight light)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B12;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void TryAdd(MysekaiLight light)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public static MysekaiAreaLight TryGetActiveAreaLight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B25;

    B2:
        if (x0 == 0) goto B26;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x19 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        _ = UnityEngine.Behaviour.enabled;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.LO) goto B4;
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B22;

    B21:

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B25:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
