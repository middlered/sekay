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
        // tst w8, #0xfffffff0
        if (ArmCondition.EQ) goto B19;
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
        if ((w8 & (1UL << 0)) == 0) goto B16;
        CallIndirect(x9);

    B16:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCameraModel>(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        Live.Model.MusicVideoModel.RegisterCutInCameraModel(/* … */);
        return;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B14;
        Live.Model.MusicVideoModel.RegisterMainCameraModel(/* … */);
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        TailCall(Sekai.Live.CameraNodeBase.UpdateSubCameraActive);

    B6:
        return;

    B7:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Live.CameraNodeBase.UpdateSubCameraActive);

    B9:
        UnresolvedCall();
    }

    protected virtual void SetupMainCameraObject(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData, int rendererType)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B119;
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

    B119:
        if (x20 == 0) goto B96;
        if ((w8 & (1UL << 0)) == 0) goto B121;
        goto B122;

    B121:

    B122:
        Core.Setup3DUtility.SetupCameraUtility.SetupMainCameraObject(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B123;
        Core.Setup3DUtility.CameraFactory.SetupMeshFlarePara(/* … */);
        UnresolvedCall();

    B123:
        if ((w8 & (1UL << 0)) == 0) goto B127;
        Core.Setup3DUtility.CameraFactory.SetupCameraDecoration(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B127;
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B128;

    B13:
        goto B18;

    B127:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B128:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);

    B18:
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B96;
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
        if (x21 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B96;
        _ = System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.Count;
        // cmp w20, w0
        if (ArmCondition.LT) goto B22;
        if ((w27 & (1UL << 0)) != 0) goto B134;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B134:
        if ((w23 & (1UL << 0)) != 0) goto B150;
        CallIndirect(x9);
        if (x0 == 0) goto B96;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B96;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B138;
        if (x21 != 0) goto B44;
        goto B41;

    B138:
        UnresolvedCall();
        if (x21 != 0) goto B44;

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
        if (x9 == 0) goto B140;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B140:
        UnresolvedCall();
        goto B141;

    B50:

    B141:
        CallIndirect(x9);

    B142:
        if (x20 == 0) goto B97;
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
        if ((w0 & (1UL << 0)) == 0) goto B146;
        if (x20 == 0) goto B99;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B144;

    B66:

    B144:
        CallIndirect(x8);
        CallIndirect(x9);
        if (x20 == 0) goto B100;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B98;
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B101;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B142;

    B146:
        if (x21 == 0) goto B147;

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

    B147:
        if (x20 != 0) goto B103;
        // cmp w22, #0xd
        if (ArmCondition.EQ) goto B150;
        if (w22 != 0) goto B95;

    B150:
        if (w8 != 0) goto B151;
        UnresolvedCall();

    B151:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if ((w27 & (1UL << 0)) != 0) goto B155;
        if (x0 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B154;
        UnresolvedCall();

    B154:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B155:
        if ((w23 & (1UL << 0)) != 0) goto B156;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B156:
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
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;

    B114:
        // cmp w1, #1
        if (ArmCondition.NE) goto B159;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B72;
        goto B147;

    B159:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void SetupSubCameraObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        Core.Setup3DUtility.SetupCameraUtility.SetupSubCameraObject(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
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
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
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
