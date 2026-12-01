// Sekai.Rendering.ProFlareBatch
namespace Sekai.Rendering;

class ProFlareBatch
{
    static ProFlareBatch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        TailCall(Unresolved);
    }

    public ProFlareBatch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddFlare(ProFlare _flare)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.scene;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.scene;
        UnityEngine.SceneManagement.Scene.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B24;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x0 != 0) goto B8;

    B24:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        Rendering.ProFlareBatch.SetupPixelBasedOcclusion(/* … */);

    B21:

    B22:
        return;
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Object.FindObjectsOfType(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B10;

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B17;

    B10:
        if (x8 == 0) goto B38;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B15:
        // cmp w24, w8
        if (ArmCondition.HS) goto B39;
        Rendering.ProFlareBatch.AddFlare(/* … */);
        goto B9;

    B17:
        if (x0 == 0) goto B38;
        goto B20;

    B19:
        if (x0 == 0) goto B38;

    B20:
        // cmp w20, w8
        if (ArmCondition.GE) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        goto B26;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B26:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (w8 == 0) goto B31;
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B19;
        goto B32;

    B31:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B19;

    B32:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (x21 == 0) goto B38;
        // cmp w9, #1
        if (ArmCondition.NE) goto B19;
        Rendering.ProFlareBatch.SetupPixelBasedOcclusion(/* … */);
        goto B19;

    B37:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private void CreateHelperTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B11;
        UnityEngine.Transform.set_parent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B11;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localPosition);

    B11:
        UnresolvedCall();
    }

    private void CreateMat()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        // cmp w8, #0
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnityEngine.Renderer.set_material(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B10;
        goto B22;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B22;

    B10:
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B22;

    B13:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Material.set_mainTexture);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B13;

    B22:
        return;

    B18:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);

    B4:
        if (x8 == 0) goto B6;
        TailCall(Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose);

    B6:
        return;
    }

    public void ForceRefresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (w8 == 0) goto B22;

    B26:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.FindObjectsOfType(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B13;

    B29:
        // cmp w22, w8
        if (ArmCondition.GE) goto B20;

    B13:
        if (x8 == 0) goto B23;
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B29;
        goto B33;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B29;

    B33:
        // cmp w22, w8
        if (ArmCondition.HS) goto B24;
        Rendering.ProFlareBatch.AddFlare(/* … */);
        goto B29;

    B20:
        return;

    B21:
        if (w8 != 0) goto B26;

    B22:
        UnresolvedCall();
        goto B26;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        TailCall(Sekai.Rendering.ProFlareBatch.UpdateFlares);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B2:
        if (x8 == 0) goto B4;

    B3:
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);

    B4:
        if (x8 == 0) goto B6;
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);

    B6:
        Rendering.ProFlareBatch.Release(/* … */);
        if (w8 == 0) goto B16;
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B17;

    B8:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.Destroy(/* … */);
        UnityEngine.Object.Destroy(/* … */);
        if (w8 != 0) goto B21;
        goto B22;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        goto B4;

    B16:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w8 != 0) goto B8;

    B17:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 == 0) goto B22;

    B21:
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
        TailCall(Unresolved);

    B23:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (x8 == 0) goto B4;

    B3:
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);

    B4:
        if (x8 == 0) goto B6;
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);

    B6:
        Rendering.ProFlareBatch.Release(/* … */);
        if (w8 == 0) goto B11;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        goto B4;

    B11:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(Sekai.Rendering.ProFlareBatch.ReBuildGeometry);
    }

    private void ReBuildGeometry()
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
        if (x20 == 0) goto B36;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B36;
        goto B65;

    B9:
        if (x0 == 0) goto B36;

    B65:
        // cmp w20, w26
        if (ArmCondition.GE) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (w9 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;
        if (x0 == 0) goto B36;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w26, w8
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w8, #2
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;

    B32:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w8, #3
        if (x0 != 0) goto B17;

    B36:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, w26
        if (ArmCondition.GE) goto B40;
        Rendering.ProFlareBatch.ForceRefresh(/* … */);
        Rendering.ProFlareBatch.ReBuildGeometry(/* … */);

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Rendering.ProFlareBatch.SetupMeshes(/* … */);
        return;

    B40:
        if (x0 == 0) goto B36;
        goto B43;

    B42:
        if (x0 == 0) goto B36;

    B43:
        // cmp w20, w8
        if (ArmCondition.GE) goto B39;
        goto B46;

    B61:
        // cmp w24, w8
        if (ArmCondition.HS) goto B63;
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B36;

    B46:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w21, w8
        if (ArmCondition.GE) goto B42;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B45;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B36;
        if (x22 == 0) goto B61;
        UnresolvedCall();
        if (x0 != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();

    B63:
        UnresolvedCall();
    }

    public void Release()
    {
        if (x0 == 0) goto B2;
        UnityEngine.ComputeBuffer.Release(/* … */);
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.ComputeBuffer.Release(/* … */);
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.ComputeBuffer.Release(/* … */);
        TailCall(Unresolved);

    B6:
        return;
    }

    public void RemoveFlare(ProFlare _flare)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        if (x0 != 0) goto B4;

    B16:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B14:
        return;
    }

    private void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;
        Rendering.ProFlareBatch.CreateHelperTransform(/* … */);

    B42:
        // cmp w8, #0
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B11:
        if (w8 == 0) goto B16;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        goto B19;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B15:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B17:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B19:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B24;
        goto B26;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B24:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B35;
        UnityEngine.Renderer.set_material(/* … */);
        if (w9 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B31;
        goto B34;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B34;

    B31:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.root;
        if (x0 == 0) goto B35;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B34:
        Rendering.ProFlareBatch.SetupMeshes(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

    private void SetupMeshes()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B145;

    B4:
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B145;

    B6:
        if (x8 == 0) goto B145;
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B13;

    B10:
        if (x11 == 0) goto B125;

    B12:
        if (ArmCondition.EQ) goto B104;

    B13:
        if (x11 == 0) goto B125;
        // cmp w12, #1
        if (ArmCondition.EQ) goto B10;
        if (w12 != 0) goto B12;
        goto B12;

    B17:

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B125;
        // cmp w12, #4
        if (ArmCondition.LT) goto B106;

    B21:
        // cmp x9, x11
        if (ArmCondition.HS) goto B100;
        // cmp x14, x11
        if (ArmCondition.HS) goto B100;
        // cmp x13, x11
        if (ArmCondition.HS) goto B100;
        // cmp x14, x11
        if (ArmCondition.HS) goto B100;
        // cmp x12, x10
        if (ArmCondition.NE) goto B21;

    B106:
        if (x8 == 0) goto B125;
        goto B107;

    B28:

    B29:
        if (x8 == 0) goto B125;

    B107:
        // cmp w21, w9
        if (ArmCondition.GE) goto B124;
        if (x9 == 0) goto B125;
        if (w10 == 0) goto B49;
        // cmp w10, #1
        if (ArmCondition.NE) goto B29;

    B108:
        // cmp w21, w9
        if (ArmCondition.HS) goto B100;
        if (x9 == 0) goto B125;
        if (x10 == 0) goto B125;
        // cmp x25, w10, sxtw
        if (ArmCondition.GE) goto B28;
        if (x8 == 0) goto B125;
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B125;
        if (x10 == 0) goto B125;
        // cmp w24, w8
        if (ArmCondition.HS) goto B100;
        // cmp w10, w8
        if (ArmCondition.HS) goto B100;
        // cmp w10, w8
        if (ArmCondition.HS) goto B100;
        // cmp w10, w8
        if (ArmCondition.HS) goto B100;
        if (x8 != 0) goto B108;
        goto B125;

    B49:
        if (x8 == 0) goto B125;
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B125;
        if (x11 == 0) goto B125;
        // cmp w12, w8
        if (ArmCondition.HS) goto B100;
        // cmp w11, w8
        if (ArmCondition.HS) goto B100;
        // cmp w11, w8
        if (ArmCondition.HS) goto B100;
        // cmp w10, w8
        if (ArmCondition.HS) goto B100;
        goto B29;

    B124:
        if (x11 == 0) goto B125;

    B60:
        // cmp w12, #0
        // cmp x8, w13, sxtw
        if (ArmCondition.GE) goto B126;
        // cmp x9, x12
        if (ArmCondition.HS) goto B100;
        if (x11 == 0) goto B125;
        // cmp x12, x13
        if (ArmCondition.HS) goto B100;
        if (x11 == 0) goto B125;
        // cmp x12, x13
        if (ArmCondition.HS) goto B100;
        if (x11 == 0) goto B125;
        // cmp x12, x13
        if (ArmCondition.HS) goto B100;
        if (x11 != 0) goto B60;

    B125:
        UnresolvedCall();

    B126:
        if (x13 == 0) goto B125;
        // cmp w11, #6
        if (ArmCondition.LT) goto B80;

    B129:
        // cmp x8, x11
        if (ArmCondition.HS) goto B100;
        // cmp x2, x11
        if (ArmCondition.HS) goto B100;
        // cmp x3, x11
        if (ArmCondition.HS) goto B100;
        // cmp x4, x11
        if (ArmCondition.HS) goto B100;
        // cmp x3, x11
        if (ArmCondition.HS) goto B100;
        // cmp x2, x11
        if (ArmCondition.HS) goto B100;
        // cmp x12, x8
        if (ArmCondition.NE) goto B129;

    B80:
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_uv(/* … */);
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_triangles(/* … */);
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_colors32(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B137;
        UnresolvedCall();

    B137:
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x20 == 0) goto B125;
        UnityEngine.Mesh.set_bounds(/* … */);
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_uv(/* … */);
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_triangles(/* … */);
        if (x0 == 0) goto B125;
        UnityEngine.Mesh.set_colors32(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B143;
        if ((w8 & (1UL << 0)) == 0) goto B144;

    B141:
        if (x19 != 0) goto B96;
        goto B125;

    B143:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B141;

    B144:
        UnresolvedCall();
        if (x19 == 0) goto B125;

    B96:
        UnityEngine.Mesh.set_bounds(/* … */);

    B145:
        return;

    B100:
        UnresolvedCall();
    }

    private void SetupPixelBasedOcclusion(FlareOcclusion data, ProFlare flare)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.Camera>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B24;
        UnityEngine.GameObject.set_layer(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B24;
        UnityEngine.Transform.set_parent(/* … */);
        if (x21 == 0) goto B24;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B24;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Camera.set_clearFlags(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Camera.set_backgroundColor(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if (x22 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B24;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnityEngine.Camera.set_cullingMask(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B24;
        TailCall(UnityEngine.Camera.set_targetTexture);

    B24:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B19;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B3;

    B8:
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B10:
        UnityEngine.GameObject.FindWithTag(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B14;
        goto B19;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B19;

    B14:
        if (x21 == 0) goto B26;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B19:
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B23;
        goto B25;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B25;

    B23:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();

    B25:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        Rendering.ProFlareBatch.SetupMeshes(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    public void SwitchCamera(Camera newCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        goto B8;

    B7:
        if (x0 == 0) goto B31;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        if (x27 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;

    B19:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B31;
        UnityEngine.Transform.set_parent(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_position(/* … */);
        goto B7;

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        Rendering.ProFlareBatch.Update2(/* … */);
        if (w8 == 0) goto B14;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B32;

    B3:
        if (w8 == 0) goto B19;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B5:
        if (w8 == 0) goto B21;

    B6:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B22;

    B7:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B35;

    B31:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B36;

    B12:
        return;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        Rendering.ProFlareBatch.Update2(/* … */);
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B3;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B28;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 != 0) goto B4;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B20:
        Rendering.ProFlareBatch.CreateHelperTransform(/* … */);
        if (w8 != 0) goto B6;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B7;

    B22:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        goto B36;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B31;

    B35:
        Rendering.ProFlareBatch.CreateMat(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B36:
        Rendering.ProFlareBatch.ReBuildGeometry(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void Update2()
    {
        if ((w8 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B89:
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B88;
        goto B9;

    B6:

    B90:

    B8:
        if (x0 == 0) goto B88;

    B9:
        // cmp w20, w8
        if (ArmCondition.GE) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B88;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B15:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B88;
        if (x22 == 0) goto B88;
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B103;
        if (x28 == 0) goto B88;
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;

    B30:
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B98;
        if (w8 == 0) goto B39;

    B34:
        if (x0 != 0) goto B99;
        goto B88;

    B98:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B39:
        UnresolvedCall();
        if (x0 == 0) goto B88;

    B99:
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B101;
        goto B47;

    B101:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:

    B47:
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnityEngine.Physics.Raycast(/* … */);
        // cmp w0, #0

    B103:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B55;
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B8;
        goto B105;

    B55:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B8;

    B105:
        if (x28 == 0) goto B88;
        if (x23 == 0) goto B88;
        if ((w8 & (1UL << 0)) == 0) goto B64;
        if (x0 == 0) goto B88;
        UnityEngine.Texture2D.GetPixel(/* … */);
        // fcmp s3, s14
        // fcmp s3, #0.0
        // fcmp d1, d2
        if (ArmCondition.MI) goto B62;
        // fcmp s3, s14
        if (ArmCondition.PL) goto B76;

    B62:
        // fcmp s0, s14
        if (ArmCondition.LE) goto B90;
        goto B6;

    B64:
        // fcmp s8, #0.0
        if (ArmCondition.PL) goto B112;
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B111;
        UnresolvedCall();

    B111:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:

    B112:
        // cmp w8, #1
        if (ArmCondition.NE) goto B115;
        if (x0 == 0) goto B88;
        UnityEngine.Transform.LookAt(/* … */);
        if (x0 == 0) goto B88;
        _ = UnityEngine.Camera.farClipPlane;
        goto B83;

    B115:
        if (w9 == 0) goto B118;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B81;
        goto B83;

    B76:
        // fcmp s0, s14
        if (ArmCondition.LE) goto B90;
        goto B6;

    B118:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;

    B81:
        if (x0 == 0) goto B88;
        UnityEngine.Transform.LookAt(/* … */);

    B83:
        if (x0 == 0) goto B88;
        UnityEngine.Camera.set_farClipPlane(/* … */);
        UnityEngine.RenderTexture.set_active(/* … */);
        if (x0 == 0) goto B88;
        UnityEngine.Camera.Render(/* … */);
        if (x0 == 0) goto B88;
        UnityEngine.Texture2D.ReadPixels(/* … */);
        if (x0 == 0) goto B88;
        UnityEngine.Texture2D.Apply(/* … */);
        goto B90;

    B88:
        UnresolvedCall();
    }

    public void UpdateFlares()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // cmp w8, #0
        UnresolvedCall();
        Rendering.ProFlareBatch.UpdateGeometry(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B15;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Mesh.set_colors32(/* … */);
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B9:
        if (x0 == 0) goto B15;

    B10:
        TailCall(UnityEngine.MeshFilter.set_sharedMesh);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B14:
        Rendering.ProFlareBatch.Reset(/* … */);
        if (x0 != 0) goto B10;

    B15:
        UnresolvedCall();
    }

    private void UpdateGeometry()
    {
        if ((w8 & (1UL << 0)) != 0) goto B315;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B315:
        if (w9 == 0) goto B319;
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B320;

    B317:
        if (x0 == 0) goto B313;
        TailCall(UnityEngine.Renderer.set_enabled);

    B319:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 != 0) goto B317;

    B320:
        if (w9 == 0) goto B322;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        Rendering.ProFlareBatch.Reset(/* … */);
        if (x0 != 0) goto B13;
        goto B313;

    B322:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        if (x0 == 0) goto B313;

    B13:
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B313;
        goto B17;

    B15:

    B16:
        if (x0 == 0) goto B313;

    B17:
        // cmp w21, w8
        if (ArmCondition.GE) goto B185;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B313;
        if (x0 == 0) goto B313;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B313;
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B25:
        if (x22 == 0) goto B313;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B313;
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B326;
        // fcmp s1, #0.0
        if (ArmCondition.PL) goto B326;
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B326;
        // fcmp s0, s1

    B326:
        // fcmp s13, #0.0
        // fcmp s13, s1
        // fcmp s15, s1
        // cmp w9, #1
        if (ArmCondition.NE) goto B328;
        if ((w8 & (1UL << 0)) != 0) goto B329;

    B328:
        // fcmp s13, s9
        // tst w9, #1
        // fcmp s15, s9
        // tst w8, #1
        // fcmp s1, s2
        // fcmp s0, s4
        // fcmp s0, #0.0

    B329:
        // fcmp s13, s2
        if (ArmCondition.LE) goto B333;
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B333;
        // fcmp s13, s3
        if (ArmCondition.PL) goto B333;
        // fcmp s2, s3

    B333:
        // fcmp s15, s3
        // fcmp s13, s4
        // fcmp s13, s3
        // fcmp s6, s1
        if (ArmCondition.LE) goto B339;
        // fcmp s6, s5
        if (ArmCondition.LE) goto B339;
        // fcmp s6, s5
        if ((w8 & (1UL << 0)) != 0) goto B339;
        // fcmp s15, s3
        // fcmp s15, s4
        // fcmp s13, s3
        if (ArmCondition.MI) goto B48;
        // fcmp s13, s9

    B48:
        if (w8 == 0) goto B338;
        // fcmp s15, s9

    B338:
        // fcmp s3, s5

    B339:
        if (x0 == 0) goto B313;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B347;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B343;
        UnresolvedCall();

    B343:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        // fcmp s3, s4
        if (ArmCondition.MI) goto B62;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        // fcmp s4, s0
        // fcmp s4, s1
        // fcmp s1, s0
        if (ArmCondition.GT) goto B347;
        // cmp w8, #1
        if (ArmCondition.NE) goto B347;
        if (x0 == 0) goto B313;
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B347:
        // cmp w8, #1
        if (ArmCondition.NE) goto B351;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.forward;
        // fcmp s3, s0
        if (ArmCondition.PL) goto B350;

    B350:

    B351:
        if (x25 == 0) goto B75;
        if ((w8 & (1UL << 0)) != 0) goto B75;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s8
        // fcmp s0, #0.0
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s8
        // fcmp s0, #0.0

    B75:
        // cmp w8, #0
        if (w8 == 0) goto B78;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B79;
        goto B82;

    B78:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B82;

    B79:
        if (x0 == 0) goto B313;
        UnityEngine.Camera.ViewportToWorldPoint(/* … */);
        if (x23 == 0) goto B313;
        UnityEngine.Transform.set_position(/* … */);

    B82:
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B85;
        // cmp w8, #0

    B85:
        if (x0 == 0) goto B313;
        goto B90;

    B355:

    B356:
        _ = UnityEngine.Time.time;
        if (x0 == 0) goto B313;

    B90:
        // cmp w23, w8
        if (ArmCondition.GE) goto B393;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w21 == 0) goto B363;
        if (x27 == 0) goto B313;
        if (w8 == 0) goto B368;
        // cmp w8, #1
        if (ArmCondition.NE) goto B379;
        if (x8 == 0) goto B313;
        if (x25 == 0) goto B117;
        // cmp w10, #1
        if (ArmCondition.LT) goto B374;
        goto B358;

    B102:

    B103:

    B104:
        // cmp w13, #0
        // cmp w12, #0
        // cmp w10, w9
        if (ArmCondition.EQ) goto B374;

    B358:
        if (x11 == 0) goto B313;
        // cmp w12, #1
        if (ArmCondition.NE) goto B361;
        // cmp w12, #1
        if (ArmCondition.NE) goto B109;
        goto B110;

    B109:

    B110:

    B361:
        // cmp w12, #1
        if (ArmCondition.NE) goto B104;
        // cmp w12, #1
        if (ArmCondition.NE) goto B102;
        goto B103;

    B363:
        if (x27 == 0) goto B313;
        // cmp w8, #2
        // cmp w9, #1
        if (ArmCondition.EQ) goto B380;

    B365:
        // cmp w9, #1
        if (ArmCondition.NE) goto B127;

    B366:
        // cmp w9, #0
        if (x25 != 0) goto B381;
        goto B313;

    B368:
        // cmp w8, #1
        if (ArmCondition.NE) goto B372;
        // cmp w8, #1
        if (ArmCondition.NE) goto B376;
        // cmp w8, #1
        if (ArmCondition.NE) goto B377;
        goto B373;

    B372:
        // cmp w8, #1
        if (ArmCondition.NE) goto B377;

    B373:
        // cmp w8, #1
        if (ArmCondition.NE) goto B120;
        goto B378;

    B117:
        // cmp w10, #1
        if (ArmCondition.GE) goto B312;

    B374:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B380;
        goto B365;

    B376:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B373;

    B377:
        if (x25 != 0) goto B128;
        goto B313;

    B120:

    B378:
        if (x25 == 0) goto B313;

    B128:
        // cmp w9, #0
        // cmp w9, #0

    B379:
        // cmp w9, #1
        if (ArmCondition.NE) goto B365;

    B380:
        // cmp w9, #0
        // cmp w9, #1
        if (ArmCondition.EQ) goto B366;

    B127:
        if (x25 == 0) goto B313;

    B381:
        // fcmp s0, #0.0
        // cmp w10, #0
        // cmp w9, #0
        // tst w21, w9
        if (w21 == 0) goto B356;
        if (w8 == 0) goto B387;
        // cmp w8, #1
        if (ArmCondition.NE) goto B355;
        if (x8 == 0) goto B313;
        // cmp w9, #1
        if (ArmCondition.LT) goto B392;
        goto B383;

    B140:
        if (ArmCondition.EQ) goto B391;

    B383:
        if (w26 == 0) goto B147;
        if (x24 == 0) goto B313;
        // cmp w8, #1
        if (ArmCondition.NE) goto B386;

    B386:
        // cmp w8, #1
        if (ArmCondition.NE) goto B140;
        UnresolvedCall();
        goto B140;

    B147:
        if (x24 == 0) goto B313;
        goto B140;

    B387:
        // cmp w8, #1
        if (ArmCondition.NE) goto B389;

    B389:
        // cmp w8, #1
        if (ArmCondition.NE) goto B356;
        UnresolvedCall();
        goto B355;

    B391:

    B392:
        goto B356;

    B393:
        if ((w8 & (1UL << 0)) == 0) goto B394;
        goto B177;

    B394:
        // cmp w8, #1
        if (ArmCondition.NE) goto B177;
        if (x25 == 0) goto B313;
        // cmp w8, #1
        if (ArmCondition.NE) goto B165;
        // cmp w8, #1
        if (ArmCondition.NE) goto B171;
        if (w20 == 0) goto B168;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B169;
        // cmp w20, #3
        if (ArmCondition.NE) goto B397;
        goto B176;

    B165:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B176;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B169;
        if (w20 != 0) goto B397;

    B168:

    B169:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B173;
        goto B397;

    B171:
        // cmp w20, #3
        if (ArmCondition.NE) goto B174;
        goto B397;

    B173:
        goto B397;

    B174:

    B397:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // cmp w20, #2

    B176:

    B177:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B400;
        // cmp w8, #1
        if (ArmCondition.NE) goto B400;

    B400:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        // cmp w9, w8
        if (ArmCondition.LT) goto B16;
        if (w8 != 0) goto B184;
        UnresolvedCall();

    B184:
        UnityEngine.Debug.Log(/* … */);
        goto B16;

    B185:
        if (x8 == 0) goto B310;
        goto B189;

    B187:

    B188:
        if (x8 == 0) goto B313;

    B189:
        // cmp w23, w9
        if (ArmCondition.GE) goto B310;
        if (x9 == 0) goto B313;
        if (x28 == 0) goto B313;
        // cmp w9, #1
        if (ArmCondition.NE) goto B402;
        if (x0 == 0) goto B313;
        _ = UnityEngine.Transform.localScale;
        if (x8 == 0) goto B313;

    B402:
        // cmp w23, w9
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        if (w10 == 0) goto B260;
        // cmp w10, #1
        if (ArmCondition.NE) goto B188;

    B202:
        // cmp w23, w9
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        if (x10 == 0) goto B313;
        // cmp x22, w11, sxtw
        if (ArmCondition.GE) goto B187;
        if (x11 == 0) goto B313;
        // cmp w12, #1
        if (ArmCondition.NE) goto B220;
        if ((w9 & (1UL << 0)) != 0) goto B210;
        UnresolvedCall();

    B210:
        if (x22 == 0) goto B313;
        // cmp w28, w8
        if (ArmCondition.HS) goto B311;
        if ((w9 & (1UL << 0)) != 0) goto B408;
        UnresolvedCall();

    B408:
        if (x22 == 0) goto B313;
        // cmp w9, w10
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        // cmp w10, w11
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        // cmp w10, w11
        if (ArmCondition.HS) goto B311;
        if (x8 != 0) goto B202;
        goto B313;

    B220:
        if (x10 == 0) goto B313;
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B410;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B226;

    B410:
        if ((w9 & (1UL << 0)) != 0) goto B225;
        UnresolvedCall();

    B225:
        if (x8 == 0) goto B313;

    B226:
        // cmp w23, w9
        if (ArmCondition.HS) goto B311;
        if (x8 == 0) goto B313;
        if (x9 == 0) goto B313;
        // cmp x22, x10
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B413;
        // cmp w8, w0, lsr #24
        if (ArmCondition.GT) goto B412;
        // cmp w9, w8
        if (ArmCondition.GE) goto B413;

    B412:
        if ((w8 & (1UL << 0)) != 0) goto B236;
        UnresolvedCall();

    B236:

    B413:
        // cmp w8, #1
        if (ArmCondition.NE) goto B239;

    B239:
        if (x8 == 0) goto B313;
        // cmp w23, w9
        if (ArmCondition.HS) goto B311;
        if (x8 == 0) goto B313;
        if (x8 == 0) goto B313;
        if ((w8 & (1UL << 0)) != 0) goto B250;
        UnresolvedCall();
        if (x9 == 0) goto B313;
        // cmp w28, w8
        if (ArmCondition.HS) goto B311;
        // cmp w10, w8
        if (ArmCondition.HS) goto B311;
        // cmp w10, w8
        if (ArmCondition.HS) goto B311;
        // cmp w10, w8
        if (ArmCondition.HS) goto B311;

    B250:
        if (x9 == 0) goto B313;
        // cmp w28, w8
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        // cmp w10, w11
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        // cmp w10, w11
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        // cmp w10, w11
        if (ArmCondition.HS) goto B311;
        if (x8 != 0) goto B202;
        goto B313;

    B260:
        if (x9 == 0) goto B313;
        // cmp w9, #1
        if (ArmCondition.NE) goto B273;
        if ((w9 & (1UL << 0)) != 0) goto B264;
        UnresolvedCall();

    B264:
        if (x22 == 0) goto B313;
        // cmp w21, w8
        if (ArmCondition.HS) goto B311;
        if ((w9 & (1UL << 0)) != 0) goto B426;
        UnresolvedCall();

    B426:
        if (x22 == 0) goto B313;
        // cmp w10, w11
        if (ArmCondition.HS) goto B311;
        if (x10 == 0) goto B313;
        // cmp w11, w12
        if (ArmCondition.HS) goto B311;
        if (x10 == 0) goto B313;
        // cmp w9, w11
        if (ArmCondition.HS) goto B311;
        if (x8 == 0) goto B313;

    B273:
        // cmp w23, w9
        if (ArmCondition.HS) goto B311;
        if (x9 == 0) goto B313;
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B428;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B280;

    B428:
        if ((w9 & (1UL << 0)) != 0) goto B279;
        UnresolvedCall();

    B279:
        if (x8 == 0) goto B313;

    B280:
        // cmp w23, w9
        if (ArmCondition.HS) goto B311;
        if (x8 == 0) goto B313;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B431;
        // cmp w8, w0, lsr #24
        if (ArmCondition.GT) goto B430;
        // cmp w9, w8
        if (ArmCondition.GE) goto B431;

    B430:
        if ((w8 & (1UL << 0)) != 0) goto B287;
        UnresolvedCall();

    B287:

    B431:
        // cmp w8, #1
        if (ArmCondition.NE) goto B290;

    B290:
        if (x8 == 0) goto B313;
        // cmp w23, w9
        if (ArmCondition.HS) goto B311;
        if (x8 == 0) goto B313;
        if (x8 == 0) goto B313;
        if ((w8 & (1UL << 0)) != 0) goto B301;
        UnresolvedCall();
        if (x8 == 0) goto B313;
        // cmp w21, w9
        if (ArmCondition.HS) goto B311;
        // cmp w11, w9
        if (ArmCondition.HS) goto B311;
        // cmp w11, w9
        if (ArmCondition.HS) goto B311;
        // cmp w10, w9
        if (ArmCondition.HS) goto B311;

    B301:
        if (x9 == 0) goto B313;
        // cmp w21, w8
        if (ArmCondition.HS) goto B311;
        if (x10 == 0) goto B313;
        // cmp w11, w12
        if (ArmCondition.HS) goto B311;
        if (x10 == 0) goto B313;
        // cmp w11, w12
        if (ArmCondition.HS) goto B311;
        if (x10 == 0) goto B313;
        // cmp w9, w11
        if (ArmCondition.HS) goto B311;
        goto B188;

    B310:
        return;

    B311:
        UnresolvedCall();

    B312:
        if (x8 != 0) goto B314;

    B313:
        UnresolvedCall();

    B314:
        UnresolvedCall();
    }

    public ComputeShader get_ComputeShader()
    {
        return Result();
    }

    public bool get_ComputeShaderInitialized()
    {
        return Result();
    }

    public int get_FlareElementCount()
    {
        return Result();
    }

    public Material get_InstanceMaterial()
    {
        return Result();
    }

    public void set_ComputeShader(ComputeShader value)
    {
        TailCall(Unresolved);
    }

    public void set_InstanceMaterial(Material value)
    {
        TailCall(Unresolved);
    }

}
