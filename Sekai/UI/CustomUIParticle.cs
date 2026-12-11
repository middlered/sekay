// Sekai.UI.CustomUIParticle
namespace Sekai.UI;

class CustomUIParticle
{
    static CustomUIParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public CustomUIParticle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Coffee.UIExtensions.UIParticle..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Coffee.UIExtensions.UIParticle..ctor);
    }

    public override void Cull(Rect clipRect, bool validRect)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(UnityEngine.UI.MaskableGraphic.Cull);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (w20 == 0) goto B8;
        UI.CustomUIParticle.GetRootCanvasRect(/* … */);
        // fcmp s11, s4
        // fcmp s9, s4
        // fcmp s0, s16
        // fcmp s1, s0
        // fcmp s1, s7
        if (ArmCondition.GT) goto B10;

    B8:
        _ = UnityEngine.UI.Graphic.canvasRenderer;
        if (x0 != 0) goto B11;
        goto B16;

    B10:
        // fcmp s9, s4
        // fcmp s0, s1
        _ = UnityEngine.UI.Graphic.canvasRenderer;
        if (x0 == 0) goto B16;

    B11:
        _ = UnityEngine.CanvasRenderer.cull;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B15;
        _ = UnityEngine.UI.Graphic.canvasRenderer;
        if (x0 == 0) goto B16;
        UnityEngine.CanvasRenderer.set_cull(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private Rect GetRootCanvasRect(RectTransform target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B37;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B37;

    B6:
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        _ = UnityEngine.UI.Graphic.canvas;
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B8:
        _ = UnityEngine.UI.Graphic.canvas;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Canvas.rootCanvas;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.worldToLocalMatrix;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B37;
        // cmp x20, x8
        if (ArmCondition.GE) goto B23;
        if (w8 != 0) goto B17;
        UnresolvedCall();
        if (x22 == 0) goto B37;

    B17:
        // cmp x20, x8
        if (ArmCondition.HS) goto B38;
        UnityEngine.Matrix4x4.MultiplyPoint(/* … */);
        // cmp x20, x8
        if (ArmCondition.HS) goto B38;
        if (w8 != 0) goto B13;
        goto B12;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B22:

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B37;
        if (w9 == 0) goto B38;
        if (w8 != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (x8 == 0) goto B37;
        // cmp x20, x9
        if (ArmCondition.GE) goto B36;
        if (w9 != 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B37;

    B33:
        // cmp x20, x9
        if (ArmCondition.HS) goto B38;
        // fcmp s8, s0
        // fcmp s9, s1
        // fcmp s10, s0
        // fcmp s11, s1
        if (w8 != 0) goto B29;
        goto B28;

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public static void SetCullingRectInChildren(GameObject root, RectTransform cullingRect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetScale(float scale)
    {
        TailCall(Coffee.UIExtensions.UIParticle.set_scale);
    }

    public RectTransform get_CullingRect()
    {
        return Result();
    }

    public void set_CullingRect(RectTransform value)
    {
        TailCall(Unresolved);
    }

}
