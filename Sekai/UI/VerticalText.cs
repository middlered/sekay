// Sekai.UI.VerticalText
namespace Sekai.UI;

class VerticalText
{
    public VerticalText()
    {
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.EventSystems.UIBehaviour..ctor);

    B4:
        UnresolvedCall();
    }

    private bool IgnoreRotate(char target)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        Extensions.CharExtensions.IsHiragana(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        Extensions.CharExtensions.IsKatakana(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        Extensions.CharExtensions.IsKanji(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return Result();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B12:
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
        UI.VerticalText.ModifyVertices(/* … */);
        UnityEngine.UI.VertexHelper.Clear(/* … */);
        TailCall(UnityEngine.UI.VertexHelper.AddUIVertexTriangleStream);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void ModifyVertices(List<UIVertex> vertexList)
    {
        // Generated implementations: 1, 76 bytes total.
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
        if (x19 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B6;

    B34:
        // cmp w21, w8
        if (ArmCondition.GE) goto B49;

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B32;
        UnresolvedCall();
        if (x9 == 0) goto B32;
        // cmp w9, w8
        if (ArmCondition.LE) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B12;

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w26, #6
        if (ArmCondition.EQ) goto B34;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = System.String.Chars;
        UI.VerticalText.IgnoreRotate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x24 == 0) goto B42;

    B40:
        if (x23 != 0) goto B19;
        goto B32;

    B41:
        if (x24 != 0) goto B40;

    B42:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B32;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B37;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        goto B37;

    B49:
        return;

    B32:
        UnresolvedCall();
    }

    protected override void OnEnable()
    {
        UnityEngine.EventSystems.UIBehaviour.OnEnable(/* … */);
        TailCall(Sekai.UI.VerticalText.UpdateNoEscapeStr);
    }

    public void SetIgnoreChars(char[] chars)
    {
        TailCall(Unresolved);
    }

    public void SetIgnoreChars(string str)
    {
        if (x1 == 0) goto B2;
        System.String.ToCharArray(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void UpdateNoEscapeStr()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B8;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B8;
        System.String.Replace(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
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
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Sekai.UI.VerticalText.UpdateNoEscapeStr);

    B2:
        UnresolvedCall();
    }

}
