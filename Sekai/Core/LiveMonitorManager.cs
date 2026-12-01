// Sekai.Core.LiveMonitorManager
namespace Sekai.Core;

class LiveMonitorManager
{
    public LiveMonitorManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Rendering.Utility.System.SingletonMonoBehaviour<object>..ctor);
    }

    public void Begin()
    {
        return;
    }

    public RenderTexture CreateMainCameraRenderTexture(int width, int height, int depth)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.LiveMonitorManager.ReleaseMainCameraRenderTexture(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.RenderTexture.Create(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public RenderTexture CreateSubCameraRenderTexture(SubCameraResolution resolution, int width = 256, int height = 128)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.LiveMonitorManager.ReleaseSubCameraRenderTexture(/* … */);
        // cmp w22, #1
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.RenderTexture.Create(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Rendering.CoreUtils.Destroy);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.CoreUtils.Destroy);
    }

    public void End()
    {
        return;
    }

    public bool GetIsUpdateLocalTime()
    {
        return Result();
    }

    public override bool IsDontDestroy()
    {
        return Result();
    }

    public bool IsMonitorExist(LiveMonitor.ImageType type)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B10;
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B5;

    B10:
        UnresolvedCall();
    }

    public bool IsRequestSubCameraRendering()
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B41;

    B39:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B3:
        if (w8 == 0) goto B24;

    B4:
        if (x0 == 0) goto B25;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x20 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B24:
        UnresolvedCall();
        if (x0 != 0) goto B5;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsUpdateMainCameraRenderTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        _ = UnityEngine.Screen.width;
        // cmp w20, w0
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        _ = UnityEngine.Screen.height;
        // cmp w19, w0
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool IsUpdateSubCameraRenderTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Equality);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (w8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B5:
        if (w8 == 0) goto B25;

    B6:
        if (x0 == 0) goto B26;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B22;
        if (x20 == 0) goto B27;
        Core.LiveMonitor.Execute(/* … */);
        goto B8;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:

    B21:
        return;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B25:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B35;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B3:
        if (w8 == 0) goto B22;

    B4:
        if (x0 == 0) goto B23;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x19 == 0) goto B24;
        Core.LiveMonitor.Execute(/* … */);
        goto B6;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B22:
        UnresolvedCall();
        if (x0 != 0) goto B5;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ReleaseMainCameraRenderTexture()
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
        if (x0 == 0) goto B8;
        UnityEngine.RenderTexture.Release(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void ReleaseSubCameraRenderTexture()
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
        if (x0 == 0) goto B8;
        UnityEngine.RenderTexture.Release(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void SetTime(float time)
    {
        return;
    }

}
