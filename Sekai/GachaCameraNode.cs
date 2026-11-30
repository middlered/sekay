// Sekai.GachaCameraNode
namespace Sekai;

class GachaCameraNode
{
    public GachaCameraNode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Live.CameraNodeBase..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Live.CameraNodeBase..ctor);
    }

    public void OnLoadCameraObject(Camera mainCamera)
    {
        GachaCameraNode.SetupMainCameraObject(/* … */);
        GachaCameraNode.SetupMeshFlarePara(/* … */);
        TailCall(Sekai.GachaCameraNode.RegisterBindingPostEffectObject);
    }

    public override void OnUpdate()
    {
        TailCall(Sekai.Live.CameraNodeBase.OnUpdate);
    }

    private void RegisterBindingPostEffectObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B13;
        _ = System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.Count;
        // cmp w20, w0
        if (ArmCondition.GE) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B13;
        System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B4;
        goto B3;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetupMainCameraObject(Camera mainCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Core.Setup3DUtility.SetupCameraUtility.SetMainCameraRenderTarget(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        // cmp w8, #1
        Core.Graphics.PostEffectV2.Setup(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        LayerID.GetGachaMainCameraLayerMask(/* … */);
        if (x19 == 0) goto B18;
        UnityEngine.Camera.set_cullingMask(/* … */);
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x19 == 0) goto B18;

    B13:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Behaviour.enabled;
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupMeshFlarePara()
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
        Core.MVDataLoader.LoadMeshFlareParaTexData(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B6:
        if (w8 == 0) goto B25;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B13:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Core.MeshFlareParaController.Setup(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Behaviour.enabled;
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B21:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B25:
        UnresolvedCall();
        goto B7;

    B26:
        UnresolvedCall();
    }

    private void SetupPostEffectV2Function()
    {
        TailCall(Sekai.GachaCameraNode.SetupMeshFlarePara);
    }

}
