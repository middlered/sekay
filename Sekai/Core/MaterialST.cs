// Sekai.Core.MaterialST
namespace Sekai.Core;

class MaterialST
{
    public MaterialST()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (x0 == 0) goto B18;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B18;
        UnityEngine.MaterialPropertyBlock.SetVector(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

}
