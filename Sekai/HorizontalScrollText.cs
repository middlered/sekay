// Sekai.HorizontalScrollText
namespace Sekai;

class HorizontalScrollText
{
    public HorizontalScrollText()
    {
        TailCall(UnityEngine.EventSystems.UIBehaviour..ctor);
    }

    protected override void Awake()
    {
        UnityEngine.EventSystems.UIBehaviour.Awake(/* … */);
        return;
    }

    private bool IsFinish(ref List<UIVertex> stream, int totalCharCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchorMin;
        // fcmp s1, s0
        return Result();

    B5:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B7;
        CallIndirect(x9);

    B3:
        return;

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        _ = UnityEngine.Time.deltaTime;
        return;

    B7:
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
        HorizontalScrollText.OnModifyInternal(/* … */);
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B41;
        // cmp w23, #6
        if (ArmCondition.LT) goto B53;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        // cmp x9, x8
        if (ArmCondition.NE) goto B41;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s2, s8
        if (ArmCondition.PL) goto B22;

    B44:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        goto B36;

    B11:
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.RectTransform.anchorMin;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (x0 == 0) goto B41;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B41;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B35;

    B22:
        if (x0 == 0) goto B41;

    B24:
        // cmp w20, w8
        if (ArmCondition.GE) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B24;
        goto B41;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.RectTransform.anchorMin;
        // fcmp s1, s0
        if (ArmCondition.MI) goto B36;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        _ = UnityEngine.Time.deltaTime;

    B35:

    B36:
        if (x0 == 0) goto B41;

    B38:
        // cmp w21, w8
        if (ArmCondition.GE) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B38;

    B41:
        UnresolvedCall();

    B53:
        return;
    }

    public void Play()
    {
        return;
    }

    public void ResetPosition()
    {
        return;
    }

    public void Stop()
    {
        return;
    }

    public bool get_IsPlaying()
    {
        return Result();
    }

    public string get_Text()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void set_IsPlaying(bool value)
    {
        return;
    }

    public void set_Text(string value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

}
