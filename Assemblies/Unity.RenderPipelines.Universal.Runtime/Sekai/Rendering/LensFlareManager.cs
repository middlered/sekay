// Sekai.Rendering.LensFlareManager
namespace Sekai.Rendering;

class LensFlareManager
{
    static LensFlareManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public LensFlareManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Rendering.Utility.System.SingletonMonoBehaviour<object>..ctor);
    }

    public void AddFlare(LensFlareSettings flare, int layer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        Rendering.LensFlareManager.searchFlare(/* … */);
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B20:
        return;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B7:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void ComputeFlareOcclusion(CommandBuffer cmd, CameraData cameraData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x2 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if (x19 == 0) goto B21;
        UnityEngine.Rendering.CommandBuffer.SetBufferData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.CommandBuffer.SetComputeBufferParam(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetComputeBufferParam(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetComputeTextureParam(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Camera.nearClipPlane;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Camera.farClipPlane;
        _ = UnityEngine.Time.deltaTime;
        _ = UnityEngine.SystemInfo.usesReversedZBuffer;
        if (w0 == 0) goto B14;
        _ = UnityEngine.Time.deltaTime;
        if (w8 != 0) goto B24;
        goto B23;

    B14:
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnityEngine.Rendering.CommandBuffer.SetComputeVectorParam(/* … */);
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        // fcmp s1, s0
        UnityEngine.Rendering.CommandBuffer.DispatchCompute(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void DrawFlares(CommandBuffer cmd, CameraData cameraData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x19 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.SetBufferData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B18;
        if (x22 == 0) goto B18;
        UnityEngine.Material.SetTexture(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localToWorldMatrix;
        if (x21 == 0) goto B18;
        UnityEngine.Material.SetMatrix(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Material.SetBuffer(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Material.SetBuffer(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Rendering.CommandBuffer.DrawProcedural(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public static bool IsAvailable()
    {
        TailCall(UnityEngine.SystemInfo.get_supportsComputeShaders);
    }

    public override bool IsDontDestroy()
    {
        return Result();
    }

    protected override void OnFinalize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B18:
        return;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;

    B3:
        Rendering.LensFlareManager.releaseBuffers(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B22:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Destroy(/* … */);
        goto B23;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B23:
        UnresolvedCall();
        return;
    }

    public void RemoveFlare(LensFlareSettings flare, int layer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        Rendering.LensFlareManager.searchFlare(/* … */);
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
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SetComputeShader(ComputeShader occlusionComputeShader)
    {
        TailCall(Unresolved);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.SystemInfo.supportsComputeShaders;
        if (w0 != 0) goto B45;

    B3:
        return;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.SystemInfo.supportsComputeShaders;
        if (w0 == 0) goto B3;

    B45:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 != 0) goto B3;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B14;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B44;
        UnityEngine.ComputeShader.FindKernel(/* … */);
        if (x0 == 0) goto B44;
        UnityEngine.ComputeShader.GetKernelThreadGroupSizes(/* … */);
        if (w8 == 0) goto B27;
        if (w9 == 0) goto B27;
        if (w8 == 0) goto B30;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Debug.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B30:
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B38;

    B32:
        if (x8 == 0) goto B41;

    B33:
        if (x8 == 0) goto B42;

    B34:
        if (x8 == 0) goto B43;

    B35:
        if (x0 == 0) goto B44;

    B36:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        Rendering.LensFlareManager.createBuffers(/* … */);
        return;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B33;

    B41:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B34;

    B42:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B35;

    B43:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B36;

    B44:
        UnresolvedCall();
    }

    public void SetupHandler(RTHandle handle)
    {
        TailCall(Unresolved);
    }

    public void UpdateFlareElements(CameraData cameraData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B12:

    B13:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Camera.cullingMask;
        Rendering.LensFlareManager.setupTargetFlareList(/* … */);
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        TailCall(Sekai.Rendering.LensFlareManager.updateFlareElements);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void WarmUpShader()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B12;
        TailCall(UnityEngine.Debug.LogError);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (x0 == 0) goto B13;
        _ = UnityEngine.ShaderVariantCollection.isWarmedUp;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.ShaderVariantCollection.WarmUp);

    B12:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogError);

    B13:
        UnresolvedCall();
    }

    private void createBuffers()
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

    B2:
        if (x8 != 0) goto B6;
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        // cmp x9, w12, sxtw
        if (ArmCondition.LT) goto B5;

    B6:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B13;

    B8:
        if (x8 == 0) goto B19;

    B9:
        if (x8 == 0) goto B25;

    B10:
        return;

    B11:
        UnresolvedCall();
        CallConstructor<UnityEngine.GraphicsBuffer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 != 0) goto B8;

    B13:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        System.Runtime.InteropServices.Marshal.SizeOf(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.ComputeBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.ComputeBuffer.SetData(/* … */);
        if (x8 != 0) goto B9;

    B19:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        System.Runtime.InteropServices.Marshal.SizeOf(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.ComputeBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.ComputeBuffer.SetData(/* … */);
        if (x8 != 0) goto B10;

    B25:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Runtime.InteropServices.Marshal.SizeOf(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.ComputeBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.ComputeBuffer.SetData(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    private int get_maxTotalElementSize()
    {
        return Result();
    }

    private void releaseBuffers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.ComputeBuffer.Dispose(/* … */);

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.ComputeBuffer.Dispose(/* … */);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.ComputeBuffer.Dispose(/* … */);

    B8:
        if (x0 == 0) goto B10;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);

    B12:
        TailCall(Unresolved);
    }

    private LensFlareSettings searchFlare(LensFlareSettings target, int layer)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void set_FlareAtlas(ProFlareAtlas value)
    {
        TailCall(Unresolved);
    }

    private void setupTargetFlareList(int cullingMask)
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
        if (x21 == 0) goto B46;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B9;

    B41:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void updateFlareElements(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.forward;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B8;
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.GE) goto B9;
        goto B19;

    B8:
        UnresolvedCall();
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B19;

    B9:
        goto B12;

    B11:
        // cmp w21, w22
        if (ArmCondition.EQ) goto B19;

    B12:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B20;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B20:
        if (x23 == 0) goto B18;
        Rendering.LensFlareSettings.CreateRenderingData(/* … */);
        goto B11;

    B19:
        return;

    B18:
        UnresolvedCall();
    }

}
