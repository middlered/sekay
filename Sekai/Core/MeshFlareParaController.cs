// Sekai.Core.MeshFlareParaController
namespace Sekai.Core;

class MeshFlareParaController
{
    static MeshFlareParaController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MeshFlareParaController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Color CorrectColorValue(Color color)
    {
        // fcmp s0, s4
        // fcmp s1, s4
        // fcmp s2, s4
        // fcmp s3, s4
        return Result();
    }

    public bool GetIsActiveObj(int order)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        return Result();

    B10:
        UnresolvedCall();
    }

    private Vector2Int GetShaderBlendMode(MeshFlareParaClip.MeshBlendMode meshFlareParaBlendMode)
    {
        // cmp w1, #5
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void LateUpdate()
    {
        TailCall(Sekai.Core.MeshFlareParaController.UpdatePositionAndScale);
    }

    private Matrix4x4 ProjectionMatrix(float fov, float width, float height, float nearClipPlane, float farClipPlane)
    {
        TailCall(UnityEngine.Matrix4x4.Perspective);
    }

    public void ResetPositionAndScale(int order)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B20;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B7:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B21;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private Vector3 ScreenToWorldPoint(Vector2 screenPosition, float nearClipPlane, float farClipPlane, Vector3 position, Quaternion rotation, float fov, float width, float height, float distance)
    {
        UnityEngine.Matrix4x4.TRS(/* … */);
        UnityEngine.Matrix4x4.Perspective(/* … */);
        _ = UnityEngine.Matrix4x4.inverse;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Matrix4x4.inverse;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B7;

    B6:

    B7:
        return Result();
    }

    public void SetActiveObj(int order, bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SetBlendModePropertyBlock(int order, MeshFlareParaClip.MeshBlendMode meshFlareParaBlendMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        goto B17;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B19:
        // cmp w22, #5
        if (ArmCondition.HI) goto B9;
        goto B10;

    B9:

    B10:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x23 == 0) goto B18;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Material.SetInt(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void SetColorPropertyBlock(int order, Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B7:
        // fcmp s11, s0
        // fcmp s10, s0
        // fcmp s9, s0
        // fcmp s8, s0
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B13;
        UnityEngine.Material.SetColor(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetMultiBlendShaderKeyword(int order, bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (w21 == 0) goto B11;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Material.EnableKeyword(/* … */);
        return;

    B11:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Material.DisableKeyword(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void SetPositionAndScaleParams(int order, Vector3 position, Vector2 scaleXY, bool zTest)
    {
        if (x9 == 0) goto B9;
        // cmp w8, w1
        if (ArmCondition.LS) goto B10;
        if (x9 == 0) goto B9;
        // cmp w10, w1
        if (ArmCondition.LS) goto B10;
        if (x9 == 0) goto B9;
        // cmp w10, w1
        if (ArmCondition.LS) goto B10;
        if (x9 == 0) goto B9;
        // cmp w10, w1
        if (ArmCondition.LS) goto B10;
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void SetTheta(int order, float theta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B7:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Quaternion.AngleAxis(/* … */);
        if (x19 == 0) goto B14;
        UnityEngine.Transform.set_localRotation(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetTiling(int order, Vector2 tiling)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B7:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B13;
        UnityEngine.Material.SetTextureScale(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetZTest(int order, bool zTest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B7:
        // cmp w21, #0
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B13;
        UnityEngine.Material.SetFloat(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(Camera targetCamera, Texture2D[] texture2Ds)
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.MeshFlareParaController.SetupParentTransform(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        if (x8 == 0) goto B26;

    B5:
        // cmp x22, x8
        if (ArmCondition.HS) goto B27;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B28;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B28:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Debug.LogError(/* … */);

    B13:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        if (x24 == 0) goto B26;
        UnityEngine.Material.set_renderQueue(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Material.SetTexture(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B26;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.MeshFlareParaController.SetupMeshTransform(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B5;

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void SetupMeshTransform(GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B13;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Camera.fieldOfView;
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Transform.set_localEulerAngles);

    B13:
        UnresolvedCall();
    }

    private void SetupParentTransform()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Transform.set_localScale);

    B12:
        UnresolvedCall();
    }

    public void Unload()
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B3:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B4:
        return;

    B5:
        if (x0 == 0) goto B20;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B7;
        goto B20;

    B13:
        if (x0 == 0) goto B20;

    B15:
        // cmp w20, w8
        if (ArmCondition.GE) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B15;

    B20:
        UnresolvedCall();
    }

    private void UpdatePositionAndScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Camera.fieldOfView;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B55;

    B53:

    B54:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B46;

    B55:
        if (x9 == 0) goto B47;
        // cmp x20, x10
        if (ArmCondition.HS) goto B63;
        // cmp w10, #1
        if (ArmCondition.NE) goto B54;
        if (x8 == 0) goto B47;
        // cmp x20, x9
        if (ArmCondition.HS) goto B63;
        if ((w9 & (1UL << 0)) == 0) goto B21;
        if (x9 == 0) goto B47;
        // cmp x20, x10
        if (ArmCondition.HS) goto B63;
        // cmp x20, x10
        if (ArmCondition.LO) goto B58;
        goto B63;

    B21:
        if (w9 == 0) goto B24;
        // cmp x20, x10
        if (ArmCondition.LO) goto B58;
        goto B63;

    B24:
        UnresolvedCall();
        if (x8 == 0) goto B47;
        // cmp x20, x10
        if (ArmCondition.HS) goto B63;

    B58:
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (x8 == 0) goto B47;
        // cmp x20, x9
        if (ArmCondition.HS) goto B63;
        goto B60;

    B31:
        if (x22 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B47;
        // cmp x20, x9
        if (ArmCondition.HS) goto B63;
        _ = UnityEngine.Camera.nearClipPlane;
        _ = UnityEngine.Camera.farClipPlane;
        if (x21 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.rotation;
        Core.MeshFlareParaController.ScreenToWorldPoint(/* … */);

    B60:
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B47;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B47;
        // cmp x20, x9
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B47;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x9 == 0) goto B47;
        // cmp x20, x8
        if (ArmCondition.LO) goto B53;

    B63:
        UnresolvedCall();

    B46:
        return;

    B47:
        UnresolvedCall();
    }

    private Matrix4x4 ViewportMatrix(float width, float height, float nearClipPlane, float farClipPlane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();
    }

    private Matrix4x4 WorldToCameraMatrix(Vector3 position, Quaternion rotation)
    {
        UnityEngine.Matrix4x4.TRS(/* … */);
        return Result();
    }

}
