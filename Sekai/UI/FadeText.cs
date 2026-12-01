// Sekai.UI.FadeText
namespace Sekai.UI;

class FadeText
{
    public FadeText()
    {
        TailCall(UnityEngine.EventSystems.UIBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void ModifyMesh(Mesh mesh)
    {
        return;
    }

    public void ModifyMesh(VertexHelper verts)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        UnityEngine.UI.VertexHelper.GetUIVertexStream(/* … */);
        UI.FadeText.OnModifyInternal(/* … */);
        UnityEngine.UI.VertexHelper.Clear(/* … */);
        TailCall(UnityEngine.UI.VertexHelper.AddUIVertexTriangleStream);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnModifyInternal(ref List<UIVertex> stream)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        // fcmp s0, s8
        // fcmp s0, #0.0
        // fcmp s0, #0.0
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public string get_Text()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void set_Text(string value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

}
