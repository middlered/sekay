// Sekai.SupportContactCommonParts
namespace Sekai;

class SupportContactCommonParts
{
    public SupportContactCommonParts()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public string GetContents()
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

    B2:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x21 == 0) goto B21;
        _ = SupportContactItemParts.Title;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B25;
        UnresolvedCall();
        SupportContactItemParts.GetContents(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        System.String.Concat(/* … */);
        goto B4;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B27;

    B21:
        UnresolvedCall();
        goto B27;

    B22:
        UnresolvedCall();
        goto B27;

    B23:
        UnresolvedCall();
        goto B27;

    B24:
        UnresolvedCall();
        goto B27;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        _ = UserAccountManager.Exists;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B54;
        System.Int64.ToString(/* … */);
        goto B57;

    B7:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        WordingManager.Get(/* … */);

    B57:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B54;
        UnresolvedCall();
        if (x21 == 0) goto B54;
        SupportContactItemParts.Initialize(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x1 != 0) goto B21;

    B18:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        WordingManager.Get(/* … */);

    B21:
        if (x23 == 0) goto B54;
        UnresolvedCall();
        if (x21 == 0) goto B54;
        SupportContactItemParts.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B65;
        goto B34;

    B30:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B65;

    B34:
        UnresolvedCall();

    B65:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B54;
        SupportContactItemParts.Initialize(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = EnvironmentConfig.ClientVersion;
        if (x23 == 0) goto B54;
        UnresolvedCall();
        if (x21 == 0) goto B54;
        SupportContactItemParts.Initialize(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = UnityEngine.SystemInfo.operatingSystem;
        if (x23 == 0) goto B54;
        UnresolvedCall();
        if (x21 == 0) goto B54;
        SupportContactItemParts.Initialize(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = UnityEngine.SystemInfo.deviceModel;
        if (x23 == 0) goto B54;
        UnresolvedCall();
        if (x21 == 0) goto B54;
        SupportContactItemParts.Initialize(/* … */);
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        return;

    B52:
        if (w8 != 0) goto B65;
        goto B34;

    B54:
        UnresolvedCall();
    }

}
