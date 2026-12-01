// Sekai.Rendering.Utility.System.SingletonMonoBehaviour<object>
namespace Sekai.Rendering.Utility.System;

class SingletonMonoBehaviour<object>
{
    public SingletonMonoBehaviour()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 != 0) goto B8;
        UnresolvedCall();

    B7:

    B8:
        TailCall(Sekai.Rendering.Utility.System.SingletonMonoBehaviour<object>.Initialize);
    }

    public static void DestroyInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B12:
        if (x0 == 0) goto B22;

    B23:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B25;
        UnityEngine.Object.Destroy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B21:
        UnresolvedCall();
        if (x0 != 0) goto B23;

    B22:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

    private static void Destroyed(T target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (x0 == 0) goto B20;

    B13:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (x0 != 0) goto B13;

    B20:
        UnresolvedCall();
    }

    private static void Initialize(T target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B18;
        if ((w9 & (1UL << 0)) == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B16:
        if (x0 != 0) goto B29;
        goto B60;

    B18:
        if ((w9 & (1UL << 0)) == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B20:
        if (w8 == 0) goto B35;

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;
        goto B48;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B28:
        UnresolvedCall();
        if (x0 == 0) goto B60;

    B29:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B31:
        if (x0 != 0) goto B43;
        goto B60;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B36:
        if (w8 == 0) goto B53;
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B54;

    B38:
        if (x20 == 0) goto B60;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B68;
        TailCall(UnityEngine.Object.Destroy);

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B42:
        UnresolvedCall();
        if (x0 == 0) goto B60;

    B43:
        CallIndirect(x9);
        if (w0 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B46:
        if (x0 != 0) goto B63;
        goto B60;

    B48:
        return;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B50:
        UnresolvedCall();
        if (x0 == 0) goto B60;

    B63:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B67;
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B53:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B38;

    B54:
        if (x20 == 0) goto B60;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B69;
        TailCall(UnityEngine.Object.DestroyImmediate);

    B67:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B68:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B69:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);

    B60:
        UnresolvedCall();
    }

    public virtual bool IsDontDestroy()
    {
        return Result();
    }

    private void OnApplicationQuit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 != 0) goto B8;
        UnresolvedCall();

    B7:

    B8:
        TailCall(Sekai.Rendering.Utility.System.SingletonMonoBehaviour<object>.Destroyed);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 != 0) goto B8;
        UnresolvedCall();

    B7:

    B8:
        TailCall(Sekai.Rendering.Utility.System.SingletonMonoBehaviour<object>.Destroyed);
    }

    protected virtual void OnFinalize()
    {
        return;
    }

    protected virtual void OnInitialize()
    {
        return;
    }

    public static T get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.FindObjectOfType(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B22:
        if (x21 == 0) goto B38;

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B83;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B26:
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B28:
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B30:
        if (x21 == 0) goto B45;

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B83;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B34:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B48;
        goto B75;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B37:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B44:
        UnresolvedCall();
        if (x21 != 0) goto B31;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B75;

    B48:
        if (x20 == 0) goto B82;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B84;
        if (w8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B82;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B69;

    B57:
        if ((w8 & (1UL << 0)) == 0) goto B70;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B72;
        if ((w8 & (1UL << 0)) == 0) goto B91;

    B86:
        if (w9 == 0) goto B92;

    B87:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B75;

    B88:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnityEngine.Debug.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B86;

    B91:
        UnresolvedCall();
        if (w9 != 0) goto B87;

    B92:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B88;

    B75:
        if ((w8 & (1UL << 0)) == 0) goto B80;
        if ((w8 & (1UL << 0)) == 0) goto B81;

    B77:
        if (x0 == 0) goto B82;

    B78:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B77;

    B81:
        UnresolvedCall();
        if (x0 != 0) goto B78;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();

    B85:
        UnresolvedCall();
    }

    public static bool get_IsExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B6:
        TailCall(UnityEngine.Object.op_Inequality);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

}
