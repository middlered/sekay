// Sekai.UI.AlphaMask
namespace Sekai.UI;

class AlphaMask
{
    public AlphaMask()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Matrix4x4 CalculateMatrix(Camera camera)
    {
        UI.AlphaMask.CalcurateViewportRect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = UnityEngine.Camera.nearClipPlane;
        _ = UnityEngine.Camera.farClipPlane;
        UnityEngine.Matrix4x4.Ortho(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w9 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnityEngine.Matrix4x4.TRS(/* … */);
        UnityEngine.GL.GetGPUProjectionMatrix(/* … */);
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        _ = UnityEngine.Camera.worldToCameraMatrix;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private Rect CalcurateViewportRect(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UI.AlphaMask.RectTransform;
        if (x0 == 0) goto B10;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x20 == 0) goto B10;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B11;
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        _ = UnityEngine.Screen.height;
        if (x19 == 0) goto B10;
        _ = UnityEngine.Camera.orthographicSize;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void GetMinMaxCorners(Camera camera, RectTransform root, ref Vector3[] corners, ref Vector2 leftTop, ref Vector2 rightBottom)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B16;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;
        goto B7;

    B5:
        // cmp x9, x8

    B6:
        UI.AlphaMask.GetMinMaxCorners(/* … */);
        _ = UnityEngine.Transform.childCount;
        // cmp w25, w0
        if (ArmCondition.GE) goto B9;

    B7:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 != 0) goto B5;
        goto B6;

    B9:
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x8 == 0) goto B16;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        if (x8 == 0) goto B16;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B17;
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private bool IsValid()
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        _ = UI.AlphaMask.RootCanvas;
        if (w9 == 0) goto B17;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B16:
        UnresolvedCall();
        _ = UI.AlphaMask.RootCanvas;
        if (w9 != 0) goto B15;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        _ = UI.AlphaMask.RootCanvas;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Canvas.renderMode;
        if (w0 == 0) goto B4;
        _ = UI.AlphaMask.MaskImage;
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B5;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x8 != 0) goto B2;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Unresolved);
    }

    private void SetMaterial(Graphic[] graphics)
    {
        if (x1 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        _ = UI.AlphaMask.MaskMaterial;
        if (x21 == 0) goto B6;
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void Update()
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.AlphaMask.IsValid(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B5;
        if (x8 != 0) goto B10;

    B5:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        _ = UI.AlphaMask.MaskMaterial;
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B8;

    B10:
        TailCall(Sekai.UI.AlphaMask.UpdateMaskParameter);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateMaskParameter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        _ = UI.AlphaMask.RootCanvas;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B4:
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B6:
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B8:
        _ = UI.AlphaMask.RootCanvas;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        UI.AlphaMask.CalculateMatrix(/* … */);
        _ = UI.AlphaMask.MaskMaterial;
        _ = UI.AlphaMask.MaskImage;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Sprite.texture;
        if (x20 == 0) goto B17;
        UnityEngine.Material.SetTexture(/* … */);
        _ = UI.AlphaMask.MaskMaterial;
        if (x0 == 0) goto B17;
        UnityEngine.Material.SetMatrix(/* … */);
        _ = UI.AlphaMask.MaskMaterial;
        if (x0 == 0) goto B17;
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private Image get_MaskImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private Material get_MaskMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private RectTransform get_RectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        // cmp x9, x8
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        return Result();
    }

    private Canvas get_RootCanvas()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x20 == 0) goto B17;
        _ = UnityEngine.Canvas.rootCanvas;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B13:
        _ = UnityEngine.Canvas.rootCanvas;
        goto B16;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B15:

    B16:
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
    }

}
