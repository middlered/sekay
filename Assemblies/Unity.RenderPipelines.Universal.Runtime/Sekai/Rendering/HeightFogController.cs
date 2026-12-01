// Sekai.Rendering.HeightFogController
namespace Sekai.Rendering;

class HeightFogController
{
    public HeightFogController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.HeightFogController.HeightFogPropertyId>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_position);

    B8:
        UnresolvedCall();
    }

    public void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B7;
        if (w9 == 0) goto B9;
        TailCall(UnityEngine.Object.Destroy);

    B7:
        if (w9 == 0) goto B10;
        TailCall(UnityEngine.Object.DestroyImmediate);

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Renderer.set_enabled(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnEnable()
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
        Rendering.HeightFogController.ResetCamera(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B19;
        _ = UnityEngine.MeshFilter.sharedMesh;
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B11;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        UnityEngine.Resources.GetBuiltinResource<object>(/* … */);
        UnityEngine.MeshFilter.set_sharedMesh(/* … */);
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnityEngine.Object.set_name(/* … */);

    B14:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Renderer.set_enabled(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void ResetCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B13:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Debug.LogError);

    B12:
        return;
    }

    public void Setup(Camera camera, Transform dirLightTrans)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.set_layer(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetFloat(/* … */);
        Rendering.HeightFogController.UpdateAxis(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetInt(/* … */);
        Rendering.HeightFogController.UpdateLightParams(/* … */);
        Rendering.HeightFogController.UpdateDistanceParams(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetVector(/* … */);
        Rendering.HeightFogController.UpdateNoiseParams(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Material.set_renderQueue);

    B11:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B8;
        TailCall(Sekai.Rendering.HeightFogController.UpdateShaderParams);

    B5:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B15;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Material.Lerp);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(UnityEngine.Debug.Log);

    B18:
        UnresolvedCall();
    }

    public void UpdateAxis(HeightFogEnums.FogAxisMode fogAxis)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B12;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Material.SetVector);

    B6:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Material.SetVector);

    B9:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Material.SetVector);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void UpdateDistanceParams(Color distanceColorStart, Color distanceColorEnd, float distanceColorDuo, float distanceStart, float distanceEnd)
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetColor(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetColor(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Material.SetFloat);

    B11:
        UnresolvedCall();
    }

    private void UpdateFogSpherePosition(Vector3 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

    private void UpdateFogSphereSize(float size)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localScale);

    B3:
        UnresolvedCall();
    }

    public void UpdateHeightParams(float heightStart, float heightEnd, float farDistanceHeight, float farDistanceOffset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Material.SetVector);

    B3:
        UnresolvedCall();
    }

    public void UpdateIntensity(float fogIntensity)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Material.SetFloat);

    B3:
        UnresolvedCall();
    }

    public void UpdateLightParams(float directionalIntensity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Material.SetFloat(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.forward;
        if (x19 == 0) goto B12;
        TailCall(UnityEngine.Material.SetVector);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateMultiplyDistanceAndHeight(HeightFogEnums.FogLayersMode layerMode)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Material.SetInt);

    B3:
        UnresolvedCall();
    }

    public void UpdateNoiseParams(float noiseIntensity, float noiseMin, float noiseMax, float noiseScale, Vector3 noiseSpeed, float noiseDistanceEnd)
    {
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Material.SetVector(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Material.SetVector(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Material.SetFloat(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Material.EnableKeyword);

    B10:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Material.DisableKeyword);

    B13:
        UnresolvedCall();
    }

    private void UpdateRenderQueue(int queue)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Material.set_renderQueue);

    B5:
        UnresolvedCall();
    }

    private void UpdateShaderParams()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Material.SetFloat(/* … */);
        Rendering.HeightFogController.UpdateAxis(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Material.SetInt(/* … */);
        Rendering.HeightFogController.UpdateLightParams(/* … */);
        Rendering.HeightFogController.UpdateDistanceParams(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Material.SetVector(/* … */);
        Rendering.HeightFogController.UpdateNoiseParams(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Material.set_renderQueue(/* … */);
        if (w8 == 0) goto B14;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B12:
        _ = UnityEngine.Time.time;
        goto B16;

    B13:
        return;

    B14:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B15:
        _ = UnityEngine.Time.realtimeSinceStartup;

    B16:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Material.SetFloat);

    B19:
        UnresolvedCall();
    }

    public void UpdateTime(float time)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Material.SetFloat);

    B3:
        UnresolvedCall();
    }

    public bool UseDirectParams()
    {
        return Result();
    }

    public HeightFogEnums.FogMode get_FogMode()
    {
        return Result();
    }

}
