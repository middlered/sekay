// Sekai.Mysekai.MysekaiUtility
namespace Sekai.Mysekai;

class MysekaiUtility
{
    static MysekaiUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static void ChangeActiveMultiPlayUI(bool show)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (x20 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private static UniTask ChangeSite(MysekaiSiteType nextSiteType, Func<UniTask> onPlayAnimationAsync, CancellationToken token)
    {
        // Async MoveNext: 1636 bytes, 107 blocks, 42 conditional branches.
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.IsExistInScreenMap x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Generated implementations: 2, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ChangeSiteProcessAsync(MysekaiSiteType nextSiteType, Func<UniTask> onPlayAnimationAsync, CancellationToken token, Object commandObject)
    {
        // Async MoveNext: 1548 bytes, 95 blocks, 39 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ChangeSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static Bounds CombineBounds(IEnumerable<MeshFilter> meshFilters, IEnumerable<SkinnedMeshRenderer> skinnedMeshRenderers)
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
        if (x21 == 0) goto B96;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x21 == 0) goto B90;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x21 == 0) goto B91;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B92;
        _ = UnityEngine.MeshFilter.sharedMesh;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if ((w27 & (1UL << 0)) == 0) goto B32;
        _ = UnityEngine.MeshFilter.sharedMesh;
        if (x0 == 0) goto B100;
        _ = UnityEngine.Mesh.bounds;
        // fcmp s4, s2
        // fcmp s6, s2
        // fcmp s1, s0
        // fcmp s2, s0
        goto B10;

    B32:
        _ = UnityEngine.MeshFilter.sharedMesh;
        if (x0 == 0) goto B99;
        _ = UnityEngine.Mesh.bounds;
        goto B10;

    B34:
        if (x22 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x21 != 0) goto B97;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B45;
        if (w23 != 0) goto B89;

    B45:
        if (x20 == 0) goto B96;
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x20 == 0) goto B93;
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B77;
        if (x20 == 0) goto B94;
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);
        if (x0 == 0) goto B95;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w27 & (1UL << 0)) == 0) goto B75;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B101;
        _ = UnityEngine.Mesh.bounds;
        // fcmp s4, s2
        // fcmp s6, s2
        // fcmp s1, s0
        // fcmp s2, s0
        goto B53;

    B75:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B102;
        _ = UnityEngine.Mesh.bounds;
        goto B53;

    B77:
        if (x21 == 0) goto B85;

    B78:
        if (x9 == 0) goto B82;

    B80:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B80;

    B82:
        UnresolvedCall();
        goto B84;

    B83:

    B84:
        CallIndirect(x8);

    B85:
        if (x20 != 0) goto B98;
        // cmp w22, #9
        if (ArmCondition.EQ) goto B88;
        if (w22 != 0) goto B89;

    B88:

    B89:
        return Result();

    B90:
        UnresolvedCall();
        goto B103;

    B91:
        UnresolvedCall();
        goto B103;

    B92:
        UnresolvedCall();
        goto B103;

    B93:
        UnresolvedCall();
        goto B103;

    B94:
        UnresolvedCall();
        goto B103;

    B95:
        UnresolvedCall();
        goto B103;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        goto B103;

    B100:
        UnresolvedCall();
        goto B103;

    B101:
        UnresolvedCall();
        goto B103;

    B102:
        UnresolvedCall();

    B103:
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B125;

    B125:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B78;
        goto B85;

    B128:
        UnresolvedCall();
        goto B135;
        goto B131;
        goto B131;

    B131:
        // cmp w1, #1
        if (ArmCondition.NE) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B35;
        goto B42;

    B134:
        UnresolvedCall();

    B135:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UniTask<bool> ConfirmExpireSiteHousingPresetExtendSlotProcessAsync(bool isExpireMysekaiSiteHousingPresetExtendSlot)
    {
        // Async MoveNext: 1412 bytes, 73 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static MysekaiFixtureTabViewType ContentListTypeToMysekaiFixtureTabViewType(ContentListType contentListType)
    {
        // cmp w0, #0x17
        if (ArmCondition.HS) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static PlayerPropertyConst.PlayerStatusIconType ConvertActionButtonTypeToStatusIconType(PlayerActionButtonType actionButtonType)
    {
        // cmp w8, #0x18
        if (ArmCondition.HS) goto B6;
        if ((w9 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static EventTrigger.Entry CreateEventTriggerEntry(EventTriggerType eventID, Action<BaseEventData> action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.EventTrigger.Entry>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static void DefaultNotice(string description, string assetBundleName, string resourceName, ColorEntry colorEntry, string seName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.DefaultNotice);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    public static void DisableJoyStick()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableJoyStick);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableJoyStick);
    }

    public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration)
    {
        return;
    }

    public static void EnableGestureLayer(bool isEnable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x20 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCommon.EnableGestureLayer);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void EnableJoyStick()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableJoyStick);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableJoyStick);
    }

    public static void EnableJoyStick(bool isEnable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x20 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCommon.EnableJoyStick);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static UniTask ExecuteGetModuleMaintenance(Action maintenanceMysekaiAction, Action maintenanceMysekaiMultiAction, Action onError, bool throughMultiMaintenance = false)
    {
        // Async MoveNext: 2088 bytes, 113 blocks, 45 conditional branches.
        // Async call: CP.API.APIUtility.ExecuteGetModuleMaintenance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void FitObjectToCameraView(Camera camera, GameObject targetObject, Quaternion rotation, float scale, float minLength = 0, Nullable<Vector3> setPosition)
    {
        // Generated implementations: 2, 192 bytes total.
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
        if (x19 == 0) goto B138;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B176;
        UnresolvedCall();

    B176:
        if (x0 == 0) goto B138;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B138;
        UnityEngine.Transform.set_rotation(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B180;
        UnresolvedCall();

    B180:
        if (x1 != 0) goto B183;
        if (w9 != 0) goto B182;
        UnresolvedCall();

    B182:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B183:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B186;
        if (x1 == 0) goto B187;

    B185:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B21;
        goto B138;

    B186:
        UnresolvedCall();
        if (x1 != 0) goto B185;

    B187:
        if (w9 != 0) goto B188;
        UnresolvedCall();

    B188:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B138;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);

    B28:
        if (x23 == 0) goto B125;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x23 == 0) goto B127;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B128;
        _ = UnityEngine.MeshFilter.sharedMesh;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x24 == 0) goto B131;
        _ = UnityEngine.Mesh.vertices;
        if (x0 == 0) goto B132;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B51:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B135;
        UnityEngine.Transform.TransformPoint(/* … */);
        // fcmp s14, s1
        // fcmp s13, s1
        // fcmp s12, s0
        // fcmp s15, s0
        // cmp x20, x8
        if (ArmCondition.LT) goto B51;
        goto B28;

    B54:
        if (x24 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x23 != 0) goto B139;
        if (x22 == 0) goto B138;
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x8);

    B71:
        if (x23 == 0) goto B126;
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
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if (x23 == 0) goto B129;
        if (x9 == 0) goto B84;

    B82:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B82;

    B84:
        UnresolvedCall();
        goto B86;

    B85:

    B86:
        CallIndirect(x8);
        if (x0 == 0) goto B130;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B71;
        if (x24 == 0) goto B133;
        _ = UnityEngine.Mesh.vertices;
        if (x0 == 0) goto B134;
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;

    B94:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B136;
        UnityEngine.Transform.TransformPoint(/* … */);
        // fcmp s14, s1
        // fcmp s13, s1
        // fcmp s12, s0
        // fcmp s15, s0
        // cmp x20, x8
        if (ArmCondition.LT) goto B94;
        goto B71;

    B97:
        if (x24 == 0) goto B105;

    B98:
        if (x9 == 0) goto B102;

    B100:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B103;
        if (ArmCondition.NE) goto B100;

    B102:
        UnresolvedCall();
        goto B104;

    B103:

    B104:
        CallIndirect(x8);

    B105:
        if (x23 != 0) goto B139;
        // cmp w25, #0xd
        if (ArmCondition.EQ) goto B108;
        if (w25 != 0) goto B124;

    B108:
        if (x20 == 0) goto B138;
        // fcmp s0, s8
        // fcmp s0, s8
        _ = UnityEngine.Camera.orthographicSize;
        _ = UnityEngine.Camera.aspect;
        // fcmp s0, s1
        // fcmp s1, s2
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();

    B193:
        if (x0 == 0) goto B138;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B195;
        UnresolvedCall();

    B195:
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if ((w20 & (1UL << 0)) == 0) goto B197;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B138;
        goto B123;

    B197:
        if (x0 == 0) goto B138;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B138;
        UnityEngine.Transform.set_position(/* … */);
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        Mysekai.MysekaiUtility.CombineBounds(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Transform.position;

    B123:
        UnityEngine.Transform.set_position(/* … */);

    B124:
        return;

    B125:
        UnresolvedCall();
        goto B137;

    B126:
        UnresolvedCall();
        goto B137;

    B127:
        UnresolvedCall();
        goto B137;

    B128:
        UnresolvedCall();
        goto B137;

    B129:
        UnresolvedCall();
        goto B137;

    B130:
        UnresolvedCall();
        goto B137;

    B131:
        UnresolvedCall();
        goto B137;

    B132:
        UnresolvedCall();
        goto B137;

    B133:
        UnresolvedCall();
        goto B137;

    B134:
        UnresolvedCall();
        goto B137;

    B135:
        UnresolvedCall();
        goto B137;

    B136:
        UnresolvedCall();

    B137:

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();
        goto B165;
        goto B169;
        goto B165;
        goto B165;
        goto B165;
        goto B169;
        goto B169;
        goto B169;
        goto B165;
        goto B165;
        goto B165;
        goto B169;
        goto B169;
        goto B169;
        goto B165;
        goto B165;
        goto B165;
        goto B165;
        goto B169;
        goto B169;
        goto B169;
        goto B169;
        goto B165;
        goto B169;
        goto B165;
        goto B169;

    B165:
        // cmp w1, #1
        if (ArmCondition.NE) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B98;
        goto B105;

    B168:
        UnresolvedCall();
        goto B173;

    B169:
        // cmp w1, #1
        if (ArmCondition.NE) goto B172;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B55;
        goto B62;

    B172:
        UnresolvedCall();

    B173:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ForceResetJoyStick()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCommon.ForceResetJoyStick);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static string GetCharacterName(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterGameCharacter.get_FullName);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static IEnumerable<int> GetCharacterUnitIdsFromCharacterGroupId(int characterGroupId)
    {
        // Generated implementations: 8, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<GetCharacterUnitIdsFromCharacterGroupId>d__42>(/* … */);
        if (x20 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static IEnumerable<int> GetCharacterUnitIdsFromCharacterGroupIds(ICollection<int> groupIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B62;

    B8:

    B62:
        CallIndirect(x8);

    B10:
        if (x21 == 0) goto B41;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x21 == 0) goto B42;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<GetCharacterUnitIdsFromCharacterGroupId>d__42>(/* … */);
        if (x22 == 0) goto B43;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B10;

    B31:
        if (x21 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x20 != 0) goto B46;
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B66:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetContentListTabWordingKey(ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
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
        UnresolvedCall();
        UnresolvedCall();

    B7:
        // cmp w19, #0x17
        if (ArmCondition.HS) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static GameCharacterUnitId GetFirstMatchCharacterUnitId(int characterGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B7;

    B5:
        TailCall(Sekai.GameCharacterUnitId.op_Explicit);

    B6:
        TailCall(Sekai.GameCharacterUnitId.op_Explicit);

    B7:
        if (w8 != 0) goto B5;
        if (w8 != 0) goto B5;
        if (w8 != 0) goto B5;
        TailCall(Sekai.GameCharacterUnitId.op_Explicit);

    B11:
        UnresolvedCall();
    }

    public static IEnumerable<int> GetFixtureTagIdsFromTagGroupId(int tagGroupId)
    {
        // Generated implementations: 8, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<GetFixtureTagIdsFromTagGroupId>d__43>(/* … */);
        if (x20 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static IEnumerable<int> GetFixtureTagIdsFromTagGroupIds(ICollection<int> groupIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B62;

    B8:

    B62:
        CallIndirect(x8);

    B10:
        if (x21 == 0) goto B41;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x21 == 0) goto B42;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<GetFixtureTagIdsFromTagGroupId>d__43>(/* … */);
        if (x22 == 0) goto B43;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B10;

    B31:
        if (x21 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x20 != 0) goto B46;
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B66:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterMysekaiRank GetMasterMysekaiRank(int rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterMysekaiRank);

    B4:
        UnresolvedCall();
    }

    public static int GetMaxMysekaiRank()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = MasterDataManager.MasterMysekaiRanks;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static int GetMysekaiAgentTypeId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B7;

    B3:
        if (w8 == 0) goto B14;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        // cmn w8, #1
        if (ArmCondition.NE) goto B3;

    B7:
        UnityEngine.AI.NavMesh.GetSettingsCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B13;

    B20:
        UnityEngine.AI.NavMesh.GetSettingsByIndex(/* … */);
        _ = UnityEngine.AI.NavMeshBuildSettings.agentTypeID;
        UnityEngine.AI.NavMesh.GetSettingsNameFromID(/* … */);
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        UnityEngine.AI.NavMesh.GetSettingsCount(/* … */);
        // cmp w19, w0
        if (ArmCondition.LT) goto B20;

    B13:
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        goto B4;

    B15:
        if (w8 == 0) goto B18;
        if (w8 != 0) goto B4;
        goto B14;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B14;
    }

    public static int GetMysekaiRank()
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B44;
        if (w8 == 0) goto B30;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 == 0) goto B31;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.get_MysekaiRank);

    B42:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        goto B29;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B44:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B23:
        if (w8 == 0) goto B49;

    B45:
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B46:
        if (w8 == 0) goto B51;

    B47:

    B29:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B30:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 != 0) goto B7;

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B38;
        return Result();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B51:
        UnresolvedCall();
        goto B47;

    B38:
        UnresolvedCall();
    }

    public static int GetMysekaiRank(int totalExp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<>c__DisplayClass56_0>(/* … */);
        if (x19 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = MasterDataManager.MasterMysekaiRanks;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        goto B13;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static int GetMysekaiSiteLevel(int siteId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;

    B3:
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    public static int GetMysekaiSiteUnlockLevel(int siteId)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMysekaiSiteLevels(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMysekaiRankReleaseByMysekaiLvId(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B7:
        UnresolvedCall();
        goto B9;

    B8:
        UnresolvedCall();

    B9:
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public static int GetMysekaiSiteUnlockedLevel(int siteId, MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiTopicsManager.HasTopic(/* … */);
        // cmp w20, #1
        if (ArmCondition.HI) goto B8;
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiTopicsManager.GetSiteUnlockedLevel);

    B8:
        if (w8 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiUtility.GetMysekaiSiteLevel);

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.GetMysekaiSiteLevel);

    B11:
        UnresolvedCall();
    }

    public static string GetOriginAnimationName(string animationName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        System.String.Substring(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B7:
        TailCall(System.String.Substring);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static ValueTuple<bool, string> GetPlayerHUDIconName(PlayerPropertyConst.PlayerStatusIconType lobbyStatus)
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
        UnresolvedCall();

    B2:
        // cmp w19, #0x14
        if (ArmCondition.HI) goto B8;
        TailJumpIndirect(x10);
        goto B29;
        goto B28;
        goto B28;
        goto B30;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B10:
        if (w8 == 0) goto B33;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
        goto B28;
        goto B28;

    B28:

    B29:

    B30:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    public static Vector3 GetPlayerPos()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B13;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        return Result();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        return Result();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static TimeSpan GetRemainingTimeValidMysekaiColorfulPass()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.DateTime.op_Subtraction(/* … */);
        if (w8 == 0) goto B15;
        System.TimeSpan.op_LessThan(/* … */);
        if (w0 != 0) goto B16;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        System.TimeSpan.op_LessThan(/* … */);
        if (w0 == 0) goto B14;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static float GetRotateTime(NPCAvatarPresenter npc, Vector3 targetVector)
    {
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.forward;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private static ScreenLayerMysekaiNotice GetScreenLayerMysekaiNotice()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.GetLayerComponent<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static DateTime GetWeeklyRefreshDateTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (w9 == 0) goto B14;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B10;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetNextWeekFirst(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static DayOfWeek GetWeeklyRefreshDayOfWeek()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool HasCrossedMonthlyRefresh(long targetAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.TimeUtility.HasCrossedMonthlyRefresh);

    B6:
        UnresolvedCall();
    }

    public static bool HasCrossedWeeklyRefresh(long targetAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 == 0) goto B6;
        Mysekai.MysekaiUtility.GetWeeklyRefreshDayOfWeek(/* … */);
        if (w8 == 0) goto B7;

    B5:
        TailCall(Sekai.TimeUtility.HasCrossedWeeklyRefresh);

    B6:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetWeeklyRefreshDayOfWeek(/* … */);
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        goto B5;

    B8:
        UnresolvedCall();
    }

    public static bool HasMysekaiColorfulPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x19
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static void HideHUD()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B3:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B8;
    }

    public static UniTask HideHUDAsync(float duration)
    {
        // Async MoveNext: 1112 bytes, 68 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHUD.HideAsync x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void HideMysekaiMultiplayUI()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.Hide);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void HideMysekaiOwnerProfileButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.ToggleOwnerProfileButtonVisibility);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static bool IsAllowedToChangeDashMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #1

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsAllowedToOpenCrystalShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        if (x8 == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return Result();
    }

    public static bool IsDropMaterialSite(int resourceId, string resourceType, MasterMysekaiSite site)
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
        if (x19 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B21;
        if (w8 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMysekaiPhenomenaGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x19 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;
        // cmp w8, w21
        if (ArmCondition.NE) goto B12;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B22;

    B21:

    B22:
        return Result();

    B23:
        goto B22;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UniTask<bool> IsMaintenanceMysekaiAsync()
    {
        // Async MoveNext: 1096 bytes, 55 blocks, 21 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.ExecuteGetModuleMaintenance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool IsMysekaiGateActivateTime()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<>c__DisplayClass62_0>(/* … */);
        if (w8 == 0) goto B11;
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B12;

    B4:
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMysekaiGateRefreshSchedules(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;

    B13:
        UnresolvedCall();
    }

    public static bool IsNormalGameAtOwnerMysekai()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsPhotoShotMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #8

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsPlaySitePhenomenaSound(MysekaiSiteType mysekaiSiteType)
    {
        // cmp w0, #9
        if (ArmCondition.HS) goto B2;
        return Result();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsPlayVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsReleasedSiteType(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.MysekaiOtherPlayerRoomEntryModel.IsPublishedSite);

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool IsWithinSchedule(int currentMinute, int leaveAtMinute, MasterMysekaiGateRefreshSchedule schedule)
    {
        if (x2 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        // cmp w9, w8
        // cmp w8, w0
        // ccmp w9, w0, #4, le
        if (ArmCondition.GT) goto B10;
        return Result();

    B10:
        // cmp w8, w1
        // ccmp w9, w1, #4, le
        return Result();

    B11:
        UnresolvedCall();
    }

    public static UniTask JoinMysekaiHousingCompetitionSubmitAsync(SubmitEntryData submitEntryData, Action onMatchingSuccess, Action onMatchingFailed, Action onMaintenanceCallback)
    {
        // Async MoveNext: 2376 bytes, 116 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.LoginHelper..ctor x1
        // Async call: Sekai.Mysekai.LoginHelper.Execute x1
        // Async call: Sekai.Mysekai.MysekaiUtility.IsMaintenanceMysekaiAsync x1
        // Async call: Sekai.Mysekai.MysekaiUtility.SetEnableTapScreen x2
        // Async call: Sekai.Mysekai.MysekaiUtility.StartSelectRoomMatching x1
        // Async call: Sekai.Mysekai.MysekaiUtility.TryDisconnectRoomAsync x1
        // Async call: Sekai.MysekaiBootData..ctor x1
        // Async call: Sekai.ScreenManager.ShowModuleMaintenanceDialog x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2680 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask JoinRandomMysekai(Action onMatchingSuccess, Action onMatchingFailed, MultiRoomMatchingOrganizer.Mode mode)
    {
        // Async MoveNext: 1852 bytes, 101 blocks, 38 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ExecuteGetModuleMaintenance x1
        // Async call: Sekai.Mysekai.MysekaiUtility.StartRandomRoomMatching x1
        // Async call: Sekai.MysekaiBootData..ctor x1
        // Async call: System.Action..ctor x3
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask JoinSelectModelRoom(int exhibitionId, Action onMatchingSuccess, Action onMatchingFailed, Action onMaintenanceCallback)
    {
        // Async MoveNext: 2664 bytes, 140 blocks, 52 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Sekai.Mysekai.LoginHelper..ctor x1
        // Async call: Sekai.Mysekai.LoginHelper.Execute x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ExecuteGetModuleMaintenance x1
        // Async call: Sekai.Mysekai.MysekaiUtility.SetEnableTapScreen x1
        // Async call: Sekai.Mysekai.MysekaiUtility.StartSelectRoomMatching x1
        // Async call: Sekai.MysekaiBootData..ctor x1
        // Async call: System.Action..ctor x4
        // Async call: System.Object..ctor x1
        // Generated implementations: 8, 3940 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask JoinSelectMysekai(long userId, Action onMatchingSuccess, Action onMatchingFailed, MultiRoomMatchingOrganizer.Mode mode, MysekaiVisitType mysekaiVisitType, bool homeToMysekai = false, Action onMaintenanceCallback, Action onMatchingCancelled)
    {
        // Async MoveNext: 6280 bytes, 383 blocks, 136 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x13
        // Async call: Sekai.ApiData.UserMysekaiResponse.GetLatestMysekaiHousingCompetitionBackNumber x1
        // Async call: Sekai.ApiData.UserMysekaiResponse.get_HasMysekaiHousingCompetitionBackNumberNewArrival x1
        // Async call: Sekai.ApiData.UserMysekaiResponse.get_HasMysekaiHousingCompetitionReviewed x1
        // Async call: Sekai.ApiData.UserMysekaiResponse.get_HasUnreadBanInfo x1
        // Async call: Sekai.Mysekai.LoginHelper..ctor x1
        // Async call: Sekai.Mysekai.LoginHelper.Execute x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.NewArrivalBackNumberNotificationData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ReviewedNotificationData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.UnreadBanInfoNotificationData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.IsVisiting x2
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.AddTopicIfNeeded x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ConfirmExpireSiteHousingPresetExtendSlotProcessAsync x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ExecuteGetModuleMaintenance x1
        // Async call: Sekai.Mysekai.MysekaiUtility.SetEnableTapScreen x4
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowTutorialStory x1
        // Async call: Sekai.Mysekai.MysekaiUtility.StartSelectRoomMatching x1
        // Async call: Sekai.Mysekai.Notification.NotificationStore.Push<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.Mysekai.Notification.NotificationStore.get_Instance x3
        // Async call: Sekai.MysekaiBootData..ctor x2
        // Async call: Sekai.UserDataManager.AddTemporaryCache x1
        // Async call: Sekai.UserInformationModel.get_UserId x2
        // Async call: System.Action..ctor x6
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 10, 7748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool MatchContentListTypeFixtureTabViewType(string mysekaiFixtureTabViewType, ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Enum.Parse(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiUtility.ContentListTypeToMysekaiFixtureTabViewType(/* … */);
        if (x20 == 0) goto B11;
        // cmp x8, x9
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        // cmp w8, w19
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public static void NoticeBrokenTool(MasterMysekaiTool mysekaiTool)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.NoticeBrokenTool);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    public static void NoticeCollectItem(string itemName, string assetBundleName, string resourceName, int getCount, bool isLimit, bool isNew, bool isRare)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B3:
        if (w8 == 0) goto B11;

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.ScreenLayerMysekaiNotice.NoticeCollectItem(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;

    B12:
        UnresolvedCall();
    }

    public static void NoticeSaveLayout()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.NoticeSaveLayout);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    public static void NoticeWearOutTool(MasterMysekaiTool mysekaiTool)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.NoticeWearOutTool);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    public static void OnBackKey()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        if (w0 != 0) goto B8;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B8;
        if (w8 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiUtility.TransitionToOutGame);

    B8:
        return;

    B9:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.TransitionToOutGame);

    B10:
        UnresolvedCall();
    }

    private static UniTaskVoid OnJoinComplete(Action onMatchingSuccess)
    {
        // Async MoveNext: 1636 bytes, 93 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.UIUtility.PlayLiveTransition x1
        // Async call: Sekai.UserDataManager.ContainsTemporaryCache x1
        // Async call: Sekai.UserDataManager.RemoveTemporaryCache x1
        // Async call: System.Action..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private static void OnUnlockSiteLevelCutSceneSkip(int siteLevel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = Mysekai.Site.SiteManager.Instance;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x20 == 0) goto B16;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;

    B9:
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B11:
        return;

    B12:
        // cmp x9, x8
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B14:
        if (x20 == 0) goto B16;
        TailCall(Sekai.Mysekai.HomeSiteController.UpdateObstacle);

    B16:
        UnresolvedCall();
    }

    public static void OnUpdateGateModel()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B23;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B9:
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B21;
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B19:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B21:
        return;

    B22:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B26;
    }

    public static UniTask PlaySiteMapOpenDirectionIfNeeded(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1116 bytes, 69 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Mysekai.HarvestUtility.GetLatestReleaseSiteId x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiNewHarvestReleaseDialogAsync x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.HasTopic x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.RemoveTopic x1
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask PlayUnlockSiteLevelCutScene(MasterMysekaiSiteLevel unlockMysekaiSiteLevel)
    {
        // Async MoveNext: 2216 bytes, 139 blocks, 51 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCutScene x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.HideFixtureAll x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.PlayAsync x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.MysekaiRankUpEventData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.SaveUnlockSiteLevel x2
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSiteId x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: Sekai.Mysekai.Site.SiteObjectManager.SetCanUpdateDitherController x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 3, 2356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static GridPosition PositionToGridPosition(Vector3 pos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w9 == 0) goto B29;

    B26:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B1:
        if (w8 == 0) goto B30;

    B27:
        goto B15;

    B28:
        UnresolvedCall();
        if (w9 != 0) goto B26;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s1, s2
        // fcmp s3, s2
        // fcmp s1, s2
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    private static void PublishMoveMapEvent(MysekaiSiteType nextSiteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B19;
        // cmp w21, #8
        if (ArmCondition.HI) goto B20;
        // tst w8, w9
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #3
        if (ArmCondition.NE) goto B13;
        _ = ClientConfig.Mysekai.DeliveryPhenomenaId;
        goto B15;

    B9:
        Mysekai.SiteEnvironmentUtility.GetSiteEnvironment(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        goto B17;

    B13:
        Mysekai.SiteEnvironmentUtility.GetSiteEnvironment(/* … */);
        if (x0 == 0) goto B18;

    B15:
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;

    B17:
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void RemovePutData(ISiteController homeSite, FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B23;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B10:
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B23;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B19;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        return;

    B20:

    B21:
        CallIndirect(x8);
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B23;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.RemoveTileData);

    B23:
        UnresolvedCall();
    }

    public static void ResetScreenShotMode()
    {
        // Generated implementations: 1, 280 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.FadeInLayer(/* … */);
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B10;
        if (x20 == 0) goto B11;

    B8:
        if (x19 == 0) goto B14;

    B9:
        TailCall(Sekai.ScreenManager.FadeInLayer);

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B9;

    B14:
        UnresolvedCall();
    }

    private static void SetEnableTapScreen(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B21;
        ScreenManager.EnableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B21;
        ScreenManager.EnableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B21;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B21;
        ScreenManager.DisableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B21;
        ScreenManager.DisableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B21;
        TailCall(Sekai.ScreenManager.DisableTapScreen);

    B21:
        UnresolvedCall();
    }

    public static void SetMysekaiCommonEnable(bool isEnable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x20 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCommon.SetEnable);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void SetScreenShotMode(OnUIScreenShotModeEventData.SituationType situationType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.SetLayerCanvasGroup(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.SetLayerCanvasGroup(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.FadeOutLayer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.OnUIScreenShotModeEventData>(/* … */);
        if (x21 == 0) goto B11;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B11:
        UnresolvedCall();
    }

    public static void ShowHUD()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B3:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B8;
    }

    public static UniTask ShowHUDAsync(float duration)
    {
        // Async MoveNext: 1112 bytes, 68 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHUD.ShowAsync x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ShowJoinOtherPlayerMysekaiVisitDialog(long userId, string userName, Action onMatchingSuccess, Action onMatchingFailed, MysekaiVisitType mysekaiVisitType)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<>c__DisplayClass74_0>(/* … */);
        if (x24 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.Common2ButtonDialog.SetMessageBodyText);

    B10:
        UnresolvedCall();
    }

    public static void ShowJoinRandomMysekaiVisitDialog(Action onMatchingSuccess, Action onMatchingFailed)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<>c__DisplayClass75_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowMysekaiMultiplayUI()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.Show);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static UniTask ShowPlayerRankUpDialogIfNeededAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1924 bytes, 88 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.Mysekai.MysekaiPlayerRankUpData.ClearData x1
        // Async call: Sekai.Mysekai.MysekaiPlayerRankUpData.LoadFromStorage x1
        // Async call: Sekai.RankUpDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ShowSimpleMessageDialog(string titleKey, string messageKey, Action callback)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static UniTask ShowTutorialStory(GameObject commandObj)
    {
        // Async MoveNext: 1484 bytes, 84 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.UIUtility.PlayLiveTransition x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 7, 2468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ShowVoiceDownloadDialog()
    {
        // Generated implementations: 1, 116 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Enum.ToString(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        AssetBundleManager.InitCategoryDownloadInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = AssetBundleManager.TotalDownloadFileSize;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Round(/* … */);
        if (w8 == 0) goto B12;
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B13;

    B9:
        if (x20 == 0) goto B14;

    B10:
        if (x19 != 0) goto B17;
        goto B19;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B9;

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B19;

    B17:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        System.Double.ToString(/* … */);
        if (x19 == 0) goto B19;
        AdditionalDownloadConfirmDialog.Setup(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private static void StartRandomRoomMatching(Action onMatchingSuccess, Action onMatchingFailed, MultiRoomMatchingOrganizer.Mode mode, bool showsCancelButton)
    {
        // Generated implementations: 3, 764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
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

    B17:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<>c__DisplayClass78_0>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UserDataManager.HasUserMysekaiReleaseElement(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<MysekaiBootData>(/* … */);
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MultiRoomMatchingOrganizer>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        ConnectingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 != 0) goto B13;
        goto B15;

    B11:
        if (x22 == 0) goto B15;

    B13:
        ConnectingSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.StartRandomRoomMatching);

    B15:
        UnresolvedCall();
    }

    private static void StartSelectRoomMatching(long userId, Action onMatchingSuccess, Action onMatchingFailed, Action onCanceled, MultiRoomMatchingOrganizer.Mode mode, bool showsCancelButton, string waitingDialogKey = "MSG_MYSEKAI_MATCHING_NOW_DESCRIPTION")
    {
        // Generated implementations: 3, 816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUtility.<>c__DisplayClass76_0>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MultiRoomMatchingOrganizer>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        ConnectingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        if (w22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 != 0) goto B10;
        goto B12;

    B8:
        if (x23 == 0) goto B12;

    B10:
        ConnectingSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        TailCall(Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.StartSelectRoomMatching);

    B12:
        UnresolvedCall();
    }

    public static void TransitionToOutGame()
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B6;
        if (x20 == 0) goto B7;

    B4:
        if (x19 == 0) goto B10;

    B5:
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect);

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B10:
        UnresolvedCall();
    }

    public static void TransitionToTitle()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B6;
        if (x20 == 0) goto B7;

    B4:
        if (x19 == 0) goto B10;

    B5:
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect);

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B10:
        UnresolvedCall();
    }

    private static UniTask<bool> TryDisconnectRoomAsync()
    {
        // Async MoveNext: 1740 bytes, 98 blocks, 34 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_ExistsInstance x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.TimeoutController..ctor x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Timeout x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 1956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask UpdateGateModelAsync(ISiteController homeSite, FixtureController currentFixtureController)
    {
        // Async MoveNext: 1392 bytes, 78 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureController.get_ColorId x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x2
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.UpdateFixture x1
        // Async call: Sekai.Mysekai.MysekaiUtility.RemovePutData x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.ForceUpdate x1
        // Generated implementations: 2, 1404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_RequireTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        // cmp x8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
