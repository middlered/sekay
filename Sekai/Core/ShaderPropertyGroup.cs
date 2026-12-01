// Sekai.Core.ShaderPropertyGroup
namespace Sekai.Core;

class ShaderPropertyGroup
{
    public ShaderPropertyGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddProperty(ShaderProperty property)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B4:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B33;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B11:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        if (x8 == 0) goto B20;

    B34:
        if ((w9 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B21;
        goto B6;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
