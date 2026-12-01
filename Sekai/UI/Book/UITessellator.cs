// Sekai.UI.Book.UITessellator
namespace Sekai.UI.Book;

class UITessellator
{
    public UITessellator()
    {
        TailCall(UnityEngine.UI.BaseMeshEffect..ctor);
    }

    private UIVertex Lerp(UIVertex a, UIVertex b, float t)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnresolvedCall();
        return Result();
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        UnityEngine.UI.VertexHelper.GetUIVertexStream(/* … */);
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UI.Book.UITessellator.TessellateTriangleStream(/* … */);
        if (x22 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B10;

    B8:
        UnityEngine.UI.VertexHelper.Clear(/* … */);
        UnityEngine.UI.VertexHelper.AddUIVertexTriangleStream(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private List<UIVertex> TessellateTriangle(UIVertex a, UIVertex b, UIVertex c)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UI.Book.UITessellator.Lerp(/* … */);
        UI.Book.UITessellator.Lerp(/* … */);
        UI.Book.UITessellator.Lerp(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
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
        return Result();

    B4:
        UnresolvedCall();
    }

    private List<UIVertex> TessellateTriangleStream(UIVertex a, UIVertex b, UIVertex c, int depth)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w23, #0
        if (ArmCondition.LE) goto B9;
        UI.Book.UITessellator.TessellateTriangle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UI.Book.UITessellator.TessellateTriangleStream(/* … */);
        if (x20 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B16;
        goto B11;

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

}
