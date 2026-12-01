// Sekai.Core.Setup3DUtility.SetupCameraUtility
namespace Sekai.Core.Setup3DUtility;

class SetupCameraUtility
{
    public static void CreateMainCameraRenderTexture(int width, int height, int depth)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.LiveMonitorManager.CreateMainCameraRenderTexture);

    B4:
        UnresolvedCall();
    }

    public static void CreateSubCameraRenderTexture(SubCameraResolution resolution, int width = 256, int height = 128)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.LiveMonitorManager.CreateSubCameraRenderTexture);

    B4:
        UnresolvedCall();
    }

    public static void ReleaseCameraRenderTextures()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Core.LiveMonitorManager.ReleaseMainCameraRenderTexture(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.LiveMonitorManager.ReleaseSubCameraRenderTexture);

    B5:
        UnresolvedCall();
    }

    private static void SetCharacterHeight(CameraAdjustment cameraAdjustment, float[] heights, float[] heightOffsets, float[] defaultHeightOffsets)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x22 == 0) goto B8;
        TailCall(Sekai.Core.CameraAdjustment.SetCharacterHeight);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static void SetMainCameraRenderTarget(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_targetTexture);

    B5:
        UnresolvedCall();
    }

    public static void SetMainCameraRenderTexture(RenderTexture rt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public static void SetSubCameraRenderTarget(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_targetTexture);

    B5:
        UnresolvedCall();
    }

    public static void SetupCameraOffset(MusicVideoCameraModel cameraModel, MusicVideoCharacterModel characterModel)
    {
        // Generated implementations: 3, 56 bytes total.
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
        if (x19 == 0) goto B41;
        if (x21 == 0) goto B41;
        if (w8 == 0) goto B46;
        if (x22 != 0) goto B50;
        goto B47;

    B46:
        UnresolvedCall();
        if (x22 != 0) goto B50;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B53;
        if (x23 != 0) goto B10;
        goto B7;

    B53:
        UnresolvedCall();
        if (x23 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x23 != 0) goto B54;
        goto B14;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B54;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B28:
        if (x8 != 0) goto B34;
        goto B41;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B32:
        if (x23 == 0) goto B42;
        Core.CameraAdjustment.SetCharacterHeight(/* … */);
        if (x8 == 0) goto B41;

    B34:
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (w8 == 0) goto B40;

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B37:
        if (x19 == 0) goto B42;
        TailCall(Sekai.Core.CameraAdjustment.SetCharacterHeight);

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B41:
        return;

    B42:
        UnresolvedCall();
    }

    public static void SetupMainCameraObject(PostEffectInfo postEffectInfo, MVQualityType qualityType, bool useUnityDepthTex, AntialiasingMode antialiasingMode, int rendererType, Transform root, out Camera mainCamera, out GameObject mainCameraRootObj, out PostEffectV2 postEffectV2)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.CameraUtility.CreateMVMainCamera(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B8:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B17;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (x27 == 0) goto B32;
        if (w26 == 0) goto B16;
        UnityEngine.Rendering.Universal.UniversalAdditionalCameraData.set_requiresDepthTexture(/* … */);

    B16:

    B17:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        // cmp w23, #1
        Core.Graphics.PostEffectV2.Setup(/* … */);
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        LayerID.GetMVMainCameraLayerMask(/* … */);
        if (x20 == 0) goto B32;
        UnityEngine.Camera.set_cullingMask(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x19 == 0) goto B32;
        UnityEngine.Camera.set_targetTexture(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    public static void SetupMainCameraRenderTexture(Camera mainCamera, int width, int height, int depth)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Core.LiveMonitorManager.CreateMainCameraRenderTexture(/* … */);
        if (x23 == 0) goto B6;
        UnresolvedCall();
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.Camera.set_targetTexture);

    B6:
        UnresolvedCall();
    }

    public static void SetupSubCameraObject(MVQualityType qualityType, Transform root, out SubCamera _subCamera, out GameObject _subCameraRootObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.CameraUtility.CreateSubCamera(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        Core.SubCamera.Setup(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        LayerID.GetMVSubCameraLayerMask(/* … */);
        if (x21 == 0) goto B15;
        Core.SubCamera.ApplyCulling(/* … */);
        if (x0 == 0) goto B15;
        // cmp w19, #1
        _ = Core.SubCamera.CurrentCamera;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B15;
        UnityEngine.Camera.set_targetTexture(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

}
