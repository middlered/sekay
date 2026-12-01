// Sekai.TextMeshProUtility
namespace Sekai;

class TextMeshProUtility
{
    public static void SetupBuiltinFontAsset()
    {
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

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x19 == 0) goto B19;
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x19 == 0) goto B19;
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B15;
        // cmp w2, #1
        if (ArmCondition.LT) goto B16;
        System.Array.Clear(/* … */);
        goto B16;

    B15:

    B16:
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    public static void SetupOnDemandFontAsset()
    {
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        AssetManager.LoadAssetBundle(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x19 == 0) goto B58;
        if (w8 != 0) goto B6;
        AssetBundleLoader.LoadAssetBundle(/* … */);

    B6:
        UnresolvedCall();
        CallIndirect(x8);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B10:
        if (w8 == 0) goto B56;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        if (x20 == 0) goto B58;
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B20;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (x23 == 0) goto B58;
        UnresolvedCall();
        if (w0 == 0) goto B32;
        // cmp w2, #1
        if (ArmCondition.LT) goto B33;
        System.Array.Clear(/* … */);
        goto B33;

    B32:

    B33:
        if (x0 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x20 == 0) goto B58;
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B38;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        if (x23 == 0) goto B58;
        UnresolvedCall();
        if (w0 == 0) goto B50;
        // cmp w2, #1
        if (ArmCondition.LT) goto B51;
        System.Array.Clear(/* … */);
        goto B51;

    B50:

    B51:
        if (x0 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UnresolvedCall();
        CallIndirect(x9);
        return;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B58:
        UnresolvedCall();
        goto B60;
        goto B65;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B46;
        goto B67;

    B64:
        UnresolvedCall();
        goto B69;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B28;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
    }

}
