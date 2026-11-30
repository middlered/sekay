// Sekai.Live.CameraNodeBase
namespace Sekai.Live;

class CameraNodeBase
{
    static CameraNodeBase()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #9
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #0xa
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #0xb
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #0xc
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #0xd
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // cmp w8, #0xe
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.Array.AsReadOnly<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    protected CameraNodeBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(NodeBase..ctor);
    }

    public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        if (w8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCameraModel>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B14;
        Live.Model.MusicVideoModel.RegisterMainCameraModel(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        Live.Model.MusicVideoModel.RegisterCutInCameraModel(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public virtual void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Core.LiveMonitorManager.IsRequestSubCameraRendering(/* … */);
        if (w8 == 0) goto B6;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        TailCall(Sekai.Live.CameraNodeBase.UpdateSubCameraActive);

    B6:
        return;

    B7:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        // cmp w8, #0
        TailCall(Sekai.Live.CameraNodeBase.UpdateSubCameraActive);

    B9:
        UnresolvedCall();
    }

    protected virtual void SetupMainCameraObject(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData, int rendererType)
    {
        // Generated implementations: 1, 148 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B96;
        if (w8 == 0) goto B5;
        goto B6;

    B5:
        // cmp w8, #0

    B6:
        Core.Setup3DUtility.SetupCameraUtility.SetupMainCameraObject(/* … */);
        if (w8 == 0) goto B8;
        Core.Setup3DUtility.CameraFactory.SetupMeshFlarePara(/* … */);
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B14;
        Core.Setup3DUtility.CameraFactory.SetupCameraDecoration(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 != 0) goto B15;

    B13:
        goto B18;

    B14:
        if (w8 == 0) goto B13;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);

    B18:
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        _ = UnityEngine.Object.name;
        if (x23 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B28;
        goto B27;

    B22:
        CallIndirect(x9);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B96;
        System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B96;
        _ = System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.Count;
        // cmp w23, w0
        if (ArmCondition.LT) goto B22;
        if (w22 == 0) goto B33;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B33:
        if (w21 == 0) goto B82;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        _ = UnityEngine.Object.name;
        if (x23 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B40;
        if (x24 != 0) goto B44;
        goto B41;

    B40:
        UnresolvedCall();
        if (x24 != 0) goto B44;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B96;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x23 == 0) goto B97;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (x23 == 0) goto B99;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        CallIndirect(x9);
        if (x23 == 0) goto B100;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B98;
        _ = UnityEngine.Object.name;
        if (x24 == 0) goto B101;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B52;

    B71:
        if (x24 == 0) goto B79;

    B72:
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B78;

    B77:

    B78:
        CallIndirect(x8);

    B79:
        if (x23 != 0) goto B103;
        // cmp w20, #0xd
        if (ArmCondition.EQ) goto B82;
        if (w20 != 0) goto B95;

    B82:
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (w22 == 0) goto B89;
        if (x0 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B89:
        if (w21 == 0) goto B93;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B93:
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCameraModel.MusicVideoMainCameraModel>(/* … */);
        UnresolvedCall();

    B95:
        return;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        goto B102;

    B98:
        UnresolvedCall();
        goto B102;

    B99:
        UnresolvedCall();
        goto B102;

    B100:
        UnresolvedCall();
        goto B102;

    B101:
        UnresolvedCall();

    B102:

    B103:
        UnresolvedCall();
        goto B111;
        goto B111;
        goto B113;
        goto B113;
        goto B111;
        goto B113;
        goto B113;
        goto B111;

    B111:
        goto B114;
        goto B113;

    B113:

    B114:
        // cmp w1, #1
        if (ArmCondition.NE) goto B118;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B72;
        goto B79;

    B118:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void SetupSubCameraObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Setup3DUtility.SetupCameraUtility.SetupSubCameraObject(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCameraModel.MusicVideoSubCameraModel>(/* … */);
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        NodeBase.Unload(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        Core.MeshFlareParaController.Unload(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateSubCameraActive(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override string get_NodeName()
    {
        return Result();
    }

    protected SubCamera get_SubCamera()
    {
        return Result();
    }

    protected override Dictionary<string, Object> get_TimelineBindingObject()
    {
        return Result();
    }

    protected override void set_TimelineBindingObject(Dictionary<string, Object> value)
    {
        TailCall(Unresolved);
    }

}
