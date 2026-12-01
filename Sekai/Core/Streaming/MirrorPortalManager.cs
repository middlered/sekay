// Sekai.Core.Streaming.MirrorPortalManager
namespace Sekai.Core.Streaming;

class MirrorPortalManager
{
    static MirrorPortalManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public MirrorPortalManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddClone(GameObject root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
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
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        Core.Streaming.MirrorPortalManager.SaveAndSetLayerRecursive(/* … */);
        if (x0 == 0) goto B14;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add);

    B14:
        UnresolvedCall();
    }

    private void Awake()
    {
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.Initialize);
    }

    public void Disable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B9;

    B4:
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);

    B10:
        UnresolvedCall();
    }

    public void Enable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B9;

    B4:
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);

    B10:
        UnresolvedCall();
    }

    private void EnsureMirrorCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Object.set_hideFlags(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B9;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetupMirrorCamera);

    B9:
        UnresolvedCall();
    }

    public bool EnsureRT(int width, int height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.LT) goto B20;
        // cmp w20, #1
        if (ArmCondition.LT) goto B20;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        // cmp w0, w21
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B19;

    B12:
        Core.Streaming.MirrorPortalManager.ReleaseRT(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        if (x23 == 0) goto B26;
        UnityEngine.Object.set_name(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnityEngine.RenderTexture.Create(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B17:
        if (w8 == 0) goto B25;

    B18:
        Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture(/* … */);

    B19:

    B20:
        return Result();

    B21:
        Core.Streaming.MirrorPortalManager.WarnRTCreateFailedOnce(/* … */);
        Core.Streaming.MirrorPortalManager.ReleaseRT(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B23:
        if (x0 == 0) goto B26;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        goto B18;

    B26:
        UnresolvedCall();
    }

    private Camera FindMainCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Camera.allCamerasCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B35;
        if (x0 == 0) goto B5;
        // cmp w22, w8
        if (ArmCondition.LE) goto B6;

    B5:
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnityEngine.Camera.GetAllCameras(/* … */);
        goto B9;

    B7:

    B8:
        // cmp x27, x26
        if (ArmCondition.EQ) goto B36;

    B9:
        if (x8 == 0) goto B37;
        // cmp x26, x9
        if (ArmCondition.HS) goto B38;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B19:
        if (x22 == 0) goto B37;
        _ = UnityEngine.Camera.targetTexture;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B24;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Core.Rendering.RenderCameraSettings.GetSettingData(/* … */);
        if (x0 == 0) goto B37;
        if (w8 != 0) goto B8;
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B32;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B32:
        _ = UnityEngine.Camera.depth;
        if (x21 == 0) goto B37;
        _ = UnityEngine.Camera.depth;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B7;
        goto B8;

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public static MirrorPortalManager GetOrCreate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (w8 == 0) goto B11;
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B12;
        UnityEngine.Object.set_hideFlags(/* … */);
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B11:
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B17;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B11:
        if (w8 == 0) goto B24;
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B25;

    B13:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B37;
        TailCall(UnityEngine.Object.Destroy);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B22:
        Core.Streaming.MirrorPortalManager.AddClone(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B22;

    B23:
        Core.Streaming.MirrorPortalManager.EnsureMirrorCamera(/* … */);
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetupMirrorCamera);

    B24:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B13;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Object.name;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Debug.LogWarning(/* … */);
        TailCall(UnityEngine.Behaviour.set_enabled);

    B37:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private static void InitializeGlobalMirrorTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);
    }

    public bool IsClone(GameObject root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Streaming.MirrorPortalManager.SweepDestroyedClones(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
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
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SyncToTargetCamera);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        Core.Streaming.MirrorPortalManager.RemoveAllClones(/* … */);
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.ReleaseRT);
    }

    private void OnEnable()
    {
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.Initialize);
    }

    private void RegisterInspectorCloneRoots()
    {
        if (x20 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        Core.Streaming.MirrorPortalManager.AddClone(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;
    }

    private void ReleaseRT()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B5:
        if (w8 == 0) goto B23;

    B6:
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B24;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        if (x0 == 0) goto B24;
        UnityEngine.RenderTexture.Release(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Destroy(/* … */);
        goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B23:
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.SetGlobalMirrorTexture);

    B24:
        UnresolvedCall();
    }

    public void ReleaseResources()
    {
        Core.Streaming.MirrorPortalManager.Disable(/* … */);
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.ReleaseRT);
    }

    private void RemoveAllClones()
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
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        Core.Streaming.MirrorPortalManager.RestoreLayers(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B18:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B21:
        UnresolvedCall();
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveClone(GameObject root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Core.Streaming.MirrorPortalManager.RestoreLayers(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private Camera ResolveViewCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B18;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B10:
        if (w8 == 0) goto B23;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Debug.LogWarning(/* … */);

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B22:
        Core.Streaming.MirrorPortalManager.FindMainCamera(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B23:
        UnresolvedCall();
        goto B11;
    }

    private static void RestoreLayers(List<MirrorPortalManager.SavedLayer> saved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B6;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x22 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.set_layer(/* … */);
        goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private static void SaveAndSetLayerRecursive(Transform target, int layer, List<MirrorPortalManager.SavedLayer> saved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        _ = UnityEngine.GameObject.layer;
        if (x19 == 0) goto B42;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.set_layer(/* … */);
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B8;

    B7:
        Core.Streaming.MirrorPortalManager.SaveAndSetLayerRecursive(/* … */);

    B8:
        if (x21 == 0) goto B39;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B28;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B7;

    B28:
        UnresolvedCall();
        goto B41;

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x9);

    B37:
        if (x19 != 0) goto B43;
        return;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B30;
        goto B37;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void SetGlobalMirrorTexture(Texture texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B4:
        _ = UnityEngine.Texture2D.blackTexture;

    B5:
        TailCall(UnityEngine.Shader.SetGlobalTexture);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B5;
    }

    public void SetViewCamera(Camera camera)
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
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        UnresolvedCall();
        return;
    }

    private void SetupMirrorCamera()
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
        if (x0 == 0) goto B12;
        UnityEngine.Camera.set_cullingMask(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Camera.set_clearFlags(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Camera.set_backgroundColor(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Camera.set_depth(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        UnresolvedCall();
    }

    private void SweepDestroyedClones()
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

    B2:
        if (x0 == 0) goto B38;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B43;
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B44;
        UnresolvedCall();
        goto B11;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x0 == 0) goto B38;

    B35:
        // cmp w20, w8
        if (ArmCondition.GE) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 != 0) goto B35;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        if (w0 == 0) goto B42;
        // cmp w2, #1
        if (ArmCondition.LT) goto B43;
        System.Array.Clear(/* … */);
        goto B43;

    B42:

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void SyncCamera(Camera src, Camera dst)
    {
        if (x1 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.rotation;
        if (x21 == 0) goto B6;
        UnityEngine.Transform.SetPositionAndRotation(/* … */);
        _ = UnityEngine.Camera.fieldOfView;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        _ = UnityEngine.Camera.aspect;
        UnityEngine.Camera.set_aspect(/* … */);
        _ = UnityEngine.Camera.nearClipPlane;
        UnityEngine.Camera.set_nearClipPlane(/* … */);
        _ = UnityEngine.Camera.farClipPlane;
        TailCall(UnityEngine.Camera.set_farClipPlane);

    B6:
        UnresolvedCall();
    }

    public bool SyncToTargetCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Core.Streaming.MirrorPortalManager.ResolveViewCamera(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Core.Streaming.MirrorPortalManager.ResolveViewCamera(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Core.Streaming.MirrorPortalManager.SyncCamera(/* … */);
        if (x20 == 0) goto B10;
        _ = UnityEngine.Camera.pixelWidth;
        _ = UnityEngine.Camera.pixelHeight;
        TailCall(Sekai.Core.Streaming.MirrorPortalManager.EnsureRT);

    B10:
        UnresolvedCall();
    }

    public bool SyncTransformToTargetCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Core.Streaming.MirrorPortalManager.ResolveViewCamera(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Core.Streaming.MirrorPortalManager.ResolveViewCamera(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Core.Streaming.MirrorPortalManager.SyncCamera(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    private void WarnRTCreateFailedOnce(int width, int height)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Debug.LogWarning(/* … */);
        return;
    }

    private void WarnTargetCameraMissingOnce()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Debug.LogWarning);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);
    }

    public GameObject[] get_CloneRoots()
    {
        return Result();
    }

    public bool get_HasClones()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public static MirrorPortalManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public bool get_IsEnabled()
    {
        return Result();
    }

    public Camera get_MirrorCamera()
    {
        return Result();
    }

    public RenderTexture get_MirrorRT()
    {
        return Result();
    }

    public Camera get_TargetCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Core.Streaming.MirrorPortalManager.FindMainCamera(/* … */);
        UnresolvedCall();
        return Result();
    }

}
