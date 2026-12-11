// Sekai.ScreenManager
namespace Sekai;

class ScreenManager
{
    static ScreenManager()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public ScreenManager()
    {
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public void ActiveArea(bool isActive, bool isRenderAreaSync = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (w19 == 0) goto B14;
        if (x22 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B25;
        ScreenLayerArea.Play(/* … */);

    B25:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<ScreenManager.<RemoveScreenCore>d__144>(/* … */);
        if (x23 == 0) goto B22;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B11:
        if (w20 == 0) goto B16;

    B12:
        if (x0 == 0) goto B22;
        TailCall(Sekai.AreaController.set_IsRenderArea);

    B14:
        if (x22 == 0) goto B22;
        ScreenLayerArea.Stop(/* … */);
        if (w20 != 0) goto B12;

    B16:
        return;

    B22:
        UnresolvedCall();
    }

    public void AddEffectOverlayLayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        ScreenManager.GetUICamera(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x19 == 0) goto B6;

    B3:
        _ = UnityEngine.Camera.cullingMask;
        TailCall(UnityEngine.Camera.set_cullingMask);

    B9:
        UnresolvedCall();
        ScreenManager.GetUICamera(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void AddScreen(MenuScreenType screenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void AddScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void AddScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isForward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void AddScreen(MenuScreenType screenType, bool isForward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator AddScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isForward = true, bool applyHeaderSetting = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator AddScreenCore(MenuScreenType screenType, bool isForward = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator AddScreenCore(ScreenLayerState layer, ScreenLayer.BootArgBase bootArg, bool isForward = true, object layerObject, bool applyHeaderSetting = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask AddScreenWithoutHeaderSetting(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, CancellationToken ct)
    {
        // Async MoveNext: 1068 bytes, 60 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1080 bytes total.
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

    private void AddTarget(ScreenManager.BlurLayerTarget target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenManager.IsStacked(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void AddToUICameraStack(Camera camera, int priority)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenCameraStack.AddToStack);

    B5:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B109;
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

    B109:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        ScreenManager.LoadEntryScreenLayers(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B86;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B86;
        APIExecutor.SetupInstance(/* … */);
        if (w9 == 0) goto B113;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B120;

    B113:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B120;

    B16:
        if (x8 == 0) goto B86;
        goto B19;

    B18:
        if (x8 == 0) goto B86;

    B19:
        if (x0 == 0) goto B86;
        // cmp w21, w8
        if (ArmCondition.GE) goto B120;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        goto B116;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B116:
        if (x22 == 0) goto B86;
        if (x0 == 0) goto B86;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        CallConstructor<ScreenLayerState>(/* … */);
        if (x23 == 0) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B86;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B18;

    B120:
        if (w9 == 0) goto B124;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B125;

    B122:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B35;
        goto B86;

    B124:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B122;

    B125:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B86;

    B35:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B87;
        goto B38;

    B37:
        if (x21 == 0) goto B87;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (x21 == 0) goto B89;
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
        if (x0 == 0) goto B88;
        // cmp x8, x9
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B37;
        if (x21 == 0) goto B92;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B91;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B37;

    B60:

    B61:
        UnresolvedCall();
        if (x0 == 0) goto B69;
        if (x9 == 0) goto B127;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B127:
        UnresolvedCall();
        goto B128;

    B67:

    B128:
        CallIndirect(x9);

    B69:
        if (x21 != 0) goto B94;
        // cmp w23, #9
        if (ArmCondition.EQ) goto B131;
        if (w23 != 0) goto B85;

    B131:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B86;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        ScreenManager.SetUpScreenResolution(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenCameraStack>(/* … */);
        UnresolvedCall();
        ScreenManager.GetUICamera(/* … */);
        if (w8 == 0) goto B76;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B77;
        goto B132;

    B76:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B132;

    B77:
        if (x0 == 0) goto B86;
        ScreenCameraStack.SetBaseCamera(/* … */);

    B132:
        UnresolvedCall();
        CallConstructor<CP.LimitedStack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Device.Screen.width;
        _ = UnityEngine.Device.Screen.height;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B83;
        UnresolvedCall();
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x0 != 0) goto B84;

    B82:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();

    B85:
        return;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B93;

    B88:
        UnresolvedCall();
        goto B93;

    B89:
        UnresolvedCall();
        goto B93;

    B90:
        UnresolvedCall();
        goto B93;

    B91:
        UnresolvedCall();
        goto B93;

    B92:
        UnresolvedCall();

    B93:

    B94:
        UnresolvedCall();
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;

    B133:
        // cmp w1, #1
        if (ArmCondition.NE) goto B135;
        UnresolvedCall();
        UnresolvedCall();
        goto B61;

    B135:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BackUIScreen(bool isWaitExitAnimation = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = ColorFader.IsPlayFading;
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        TailCall(UnityEngine.Debug.LogWarning);

    B12:
        if (x0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();

    B23:
        return;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<ScreenManager.<PopUIScreen>d__137>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B17:
        UnresolvedCall();
    }

    private void CalcContentsSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Device.Screen.width;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Device.Screen.height;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        return;

    B14:
        UnresolvedCall();
    }

    public bool CanTapByDisplayLayerType(DisplayLayerType layer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:

    B5:
        return Result();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x19 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        if (x19 == 0) goto B14;
        _ = UnityEngine.CanvasGroup.interactable;
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool CanTapByRootCanvas()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.get_interactable);

    B5:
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

    public void ChangeUIScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = false, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B19;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B24;
        // cmp w8, w21
        if (ArmCondition.NE) goto B16;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B9:
        if (w8 == 0) goto B22;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        goto B19;

    B15:

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        UnresolvedCall();
    }

    public void ChangeUIScreen(MenuScreenType screenType, bool isWaitExitAnimation = false, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
    {
        TailCall(Sekai.ScreenManager.ChangeUIScreen);
    }

    private IEnumerator ChangeUIScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = true, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ChangeUIScreenCore(MenuScreenType screenType, bool isWaitExitAnimation = true, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private UniTask CheckModuleMaintenance(MenuScreenType type, Action onAllow)
    {
        // Async MoveNext: 724 bytes, 39 blocks, 13 conditional branches.
        // Async call: CP.API.APIUtility.ExecuteGetModuleMaintenance x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1184 bytes total.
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

    public void ClearScreenStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(CP.LimitedStack<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public void CloseCommonWebviewDialog(WebviewPageType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetActiveDialogs<object>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B11;

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;

    B11:
        if (x0 == 0) goto B15;
        // cmp w9, w19
        if (ArmCondition.NE) goto B10;
        CallIndirect(x9);
        goto B10;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void CloseDialogs(DisplayLayerType layerType = (DisplayLayerType)4)
    {
        ScreenManager.GetActiveDialogs(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public ChainDialogPlayer CreateChainDialogPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B26;
        if (w8 != 0) goto B4;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B38;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        UnresolvedCall();
        CallConstructor<ChainDialogPlayer>(/* … */);
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B27;

    B38:
        ChainDialogPlayer.Initialize(/* … */);
        return Result();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Camera CreateEmptyBaseCamera()
    {
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B2;
        ScreenCameraStack.CreateEmptyBaseCamera(/* … */);
        ScreenManager.SetBaseCamera(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private UniTask DequeueBlur()
    {
        // Async MoveNext: 1344 bytes, 78 blocks, 31 conditional branches.
        // Async call: System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue x1
        // Async call: System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Generated implementations: 2, 1356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void DisableBlur(ScreenManager.BlurLayerTarget target)
    {
        ScreenManager.RemoveTarget(/* … */);
        TailCall(Sekai.ScreenManager.DisableBlur);
    }

    public void DisableBlur()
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask DisableBlurAsync()
    {
        // Async MoveNext: 1040 bytes, 71 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x1
        // Async call: Sekai.ScreenManager.SetUICameraCullingMask x1
        // Async call: Sekai.UIBlurLayerManager.Disable x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DisableTapScreen(Object commandObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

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
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        ScreenManager.GetDisableCommandMap(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void DisableTapScreen(Object commandObject, DisplayLayerType layer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x21 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B11:
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B15;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        ScreenManager.GetDisableCommandMap(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void EnableBlur(ScreenManager.BlurLayerTarget target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B29;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;

    B6:
        if (x21 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B28;
        ScreenManager.IsStacked(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x20 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x21 == 0) goto B29;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B20;
        goto B22;

    B40:
        CallIndirect(x8);
        if (w0 == 0) goto B22;

    B20:
        // cmp w8, #2
        if (ArmCondition.LT) goto B22;
        ScreenManager.HideCommonBgParticle(/* … */);

    B22:
        ScreenManager.SetUIBlurLayerManager(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        ScreenManager.IsStacked(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B27:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ScreenManager.EnqueueBlur(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void EnableBlur()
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
        ScreenManager.SetUICameraCullingMask(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIBlurLayerManager.Enable);

    B8:
        UnresolvedCall();
    }

    public void EnableBlurByScreenLayer(ScreenLayer screenLayer, DisplayLayerType layerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        TailCall(Sekai.ScreenManager.EnableBlurCore);

    B4:
        UnresolvedCall();
    }

    private void EnableBlurCore(ScreenManager.BlurLayerTarget target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B50;
        if (x8 == 0) goto B26;
        // cmp w8, #0
        if (ArmCondition.GT) goto B50;
        if (x19 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x21 == 0) goto B26;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B16;
        goto B50;

    B48:
        CallIndirect(x8);
        if (w0 == 0) goto B50;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B26;
        goto B22;

    B21:

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B50:
        ScreenManager.EnableBlur(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    public void EnableRenderArea(bool isRendering)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.AreaController.set_IsRenderArea);

    B9:
        UnresolvedCall();
    }

    public void EnableTapScreen(Object commandObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.EnableTapScreenCore);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public void EnableTapScreen(Object commandObject, DisplayLayerType layer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B11:
        _ = UnityEngine.Object.name;
        ScreenManager.EnableTapScreenCore(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void EnableTapScreenCore(string key, CanvasGroup canvasGroup, Object commandObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        ScreenManager.GetDisableCommandMap(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        if (ArmCondition.LE) goto B7;

    B5:
        return;

    B6:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B9:
        UnresolvedCall();
    }

    public void EnableTapScreenForce()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        ScreenManager.GetDisableCommandMap(/* … */);
        if (x0 == 0) goto B9;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B6:
        UnresolvedCall();
        UnresolvedCall();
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

    public void EnableTapScreenForce(DisplayLayerType layer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x20 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B11:
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B14;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        ScreenManager.GetDisableCommandMap(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void EnqueueBlur(ValueTuple<ScreenManager.BlurLayerTarget, ScreenManager.BlurStackDirection> blurParam)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void ExecuteBackUIScreenOverride(bool isWaitExitAnimation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public bool ExistsDialog(DisplayLayerType layerType = (DisplayLayerType)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return Result();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x19 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public void ExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B19;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B20;
        ScreenLayer.OnScreenLayerExitScene(/* … */);
        goto B5;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator ExitScreen(ScreenLayerState layer, bool executeOnWillExit, bool isForward = true, bool isClearBootDataOnExitCancel = false)
    {
        // Generated implementations: 6, 688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenManager.<ExitScreen>d__145>(/* … */);
        if (x24 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void FadeIn(Color color, float delay, float duration, Action onFinish)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ColorFader.Play);

    B5:
        UnresolvedCall();
    }

    public void FadeIn(float delay, float duration, Action onFinish)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ColorFader.Play);

    B5:
        UnresolvedCall();
    }

    public void FadeInLayer(DisplayLayerType layer, float delay, float duration, Action onFinish)
    {
        // Generated implementations: 3, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B7:
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.Kill(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void FadeOut(Color color, float delay, float duration, Action onFinish)
    {
        if (x21 == 0) goto B3;
        _ = ColorFader.CurrentColor;
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ColorFader.Play);

    B3:
        UnresolvedCall();
    }

    public void FadeOut(float delay, float duration, Action onFinish)
    {
        if (x21 == 0) goto B3;
        _ = ColorFader.CurrentColor;
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ColorFader.Play);

    B3:
        UnresolvedCall();
    }

    public UniTask FadeOutAsync(float duration, CancellationToken token)
    {
        // Async MoveNext: 1972 bytes, 125 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ColorFader.Set x1
        // Async call: Sekai.ColorFader.get_CurrentColor x1
        // Async call: Sekai.ColorFader.set_CurrentColor x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1984 bytes total.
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

    public void FadeOutLayer(DisplayLayerType layer, float delay, float duration, Action onFinish)
    {
        // Generated implementations: 3, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B7:
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.Kill(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void FadeRoot(bool isShow, bool interactable, bool blockRaycasts = true, float duration = 0.2, float delay = 0, Action onFinish)
    {
        // Generated implementations: 3, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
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

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B7:
        if (w8 == 0) goto B23;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.Kill(/* … */);
        // cmp w23, #0
        if (x0 == 0) goto B25;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        ScreenManager.SetAllLayerCanvasGroup(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        UnresolvedCall();
    }

    public void ForceBackUIScreen(bool isWaitExitAnimation = false)
    {
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B4:
        if (x0 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();

    B14:
        return;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<ScreenManager.<PopUIScreen>d__137>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B21:
        UnresolvedCall();
    }

    private void ForceUpdateScreenResolution(ScreenConfig.ScreenSize screenSize)
    {
        ScreenManager.SetUpScreenResolution(/* … */);
        TailCall(Sekai.ScreenManager.CalcContentsSize);
    }

    public DialogBase GetActiveDialog(string dialogName, DisplayLayerType layerType = (DisplayLayerType)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B22;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B5:
        if (x20 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B22:
        return Result();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B10:
        if (x19 == 0) goto B8;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__GetActiveDialog_object_ (Sekai_ScreenManager_o* __this, int32_t layerType, const MethodInfo_47F7BF4* method) // Native signature
    {
        if (x8 != 0) goto B15;
        UnresolvedCall();
        if (x8 != 0) goto B15;
        UnresolvedCall();

    B15:
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public DialogBase[] GetActiveDialogs(DisplayLayerType layerType = (DisplayLayerType)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return Result();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x19 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
    }

    System_Object_array* Sekai_ScreenManager__GetActiveDialogs_object_ (Sekai_ScreenManager_o* __this, int32_t layerType, const MethodInfo_47F7CE8* method) // Native signature
    {
        if (x8 != 0) goto B13;
        UnresolvedCall();
        if (x8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
    }

    public Camera GetBackCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x20 == 0) goto B13;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public T GetBootData<T>()
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Object.GetType(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public ScreenLayerBackground.BackgroundType GetCurrentBackgroundType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B5;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public MenuScreenType GetCurrentUIScreenType()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private Dictionary<Object, bool> GetDisableCommandMap(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public string GetDisplayLayerName(DisplayLayerType layerTye)
    {
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B2;
        _ = UnityEngine.GameObject.layer;
        TailCall(UnityEngine.LayerMask.LayerToName);

    B2:
        UnresolvedCall();
    }

    public T GetLayerComponent<T>(MenuScreenType screenType)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        if (w8 == 0) goto B28;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        return Result();

    B15:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        if (w8 != 0) goto B14;

    B28:
        UnresolvedCall();
        goto B14;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public GameObject GetLayerObject(DisplayLayerType layerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        _ = UnityEngine.Component.transform;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B12:
        if (x21 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public int GetLoadingScreenHoldingCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenLayerLoading.get_CurrentHoldObjectCount);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public ScreenLayerLoading.DownloadStatus GetLoadingScreenState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public MenuScreenType GetNextUIScreenType()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public MenuScreenType GetPeekScreenType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public MenuScreenType GetPrevUIScreenType()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public ScreenManager.SceneBackKeyHandler GetSceneBackKeyHandler(SceneManager.Scene scene)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool GetSceneEnableBackKeyProcess(SceneManager.Scene scene)
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Action GetSceneExecuteBackKeyProcess(SceneManager.Scene scene)
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public List<MenuScreenType> GetScreenStackList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B15;
        _ = CP.LimitedStack<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B15;
        if (x0 == 0) goto B13;
        if (x20 == 0) goto B14;

    B7:
        _ = CP.LimitedStack<__Il2CppFullySharedGenericType>.Count;
        // cmp w21, w0
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B13;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B13:
        UnresolvedCall();

    B14:
        _ = CP.LimitedStack<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.GE) goto B16;

    B15:
        return Result();

    B16:
        if (x0 == 0) goto B13;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
    }

    public Camera GetUICamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x20 == 0) goto B13;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public void HideBackground(Action<CrossFader.FinishedStatus> onFinished, bool isPlayArea = true)
    {
        // Generated implementations: 1, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B6;
        ScreenManager.GetLayerComponent<object>(/* … */);
        ScreenManager.HideBackgroundDisableBlur(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B9;
        ScreenLayerBackground.HideBackground(/* … */);

    B6:
        if (w20 == 0) goto B8;
        ScreenManager.ActiveArea(/* … */);
        TailCall(Sekai.ScreenManager.PlayArea);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void HideBackgroundDisableBlur()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        ScreenManager.RemoveTarget(/* … */);
        TailCall(Sekai.ScreenManager.DisableBlur);

    B4:
        UnresolvedCall();
    }

    private void HideCommonBgParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenLayerBackground.HideCommonParticle);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__InstantiateDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, UnityEngine_Transform_o* parent, const MethodInfo_47F8568* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;

    B5:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B11;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B9:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        goto B15;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        DialogBase.add_OnOpen(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__InstantiateDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, int32_t layerType, const MethodInfo_47F826C* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<ScreenManager.<>c__DisplayClass196_0<object>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B24;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B11:
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B14:
        goto B20;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B23;
        DialogBase.add_OnOpenPreprocess(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B23;
        DialogBase.add_OnOpen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B23;
        DialogBase.add_OnClose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private bool InstantiateLayerScreen(ScreenLayerState layer)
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
        if (x20 == 0) goto B47;
        if (x8 == 0) goto B47;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B9;
        if (x0 == 0) goto B47;
        System.Enum.ToString(/* … */);
        goto B23;

    B9:
        if (x0 == 0) goto B47;
        ScreenLayerData.LoadScreenLayerPrefab(/* … */);
        if (x21 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x0 == 0) goto B47;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x0 == 0) goto B47;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Object.name;
        UnityEngine.Object.set_name(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B35;
        _ = UnityEngine.Object.name;

    B23:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B25:
        if (w8 == 0) goto B33;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        CP.LogUtility.LogError(/* … */);
        goto B46;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B35:
        if (x8 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        if (x8 == 0) goto B47;
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;
        goto B45;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B42:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        ScreenCameraStack.AddToStack(/* … */);

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    private void InstantiateScreen(ScreenLayerState layer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        ScreenManager.InstantiateLayerScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B6:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public bool IsActiveDialog(string dialogName, DisplayLayerType layerType = (DisplayLayerType)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return Result();

    B14:
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x20 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.Find(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    bool Sekai_ScreenManager__IsActiveDialog_object_ (Sekai_ScreenManager_o* __this, int32_t layerType, const MethodInfo_47F8758* method) // Native signature
    {
        if (x8 != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B63;
        UnresolvedCall();

    B63:
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        goto B43;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x20 == 0) goto B49;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B10:
        if (x20 == 0) goto B45;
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
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x21 == 0) goto B46;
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
        if (x0 == 0) goto B47;
        // cmp w10, w9
        if (ArmCondition.LO) goto B44;
        // cmp x8, x1
        if (ArmCondition.NE) goto B44;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B33;

    B32:

    B33:

    B34:
        UnresolvedCall();
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B65;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B65:
        UnresolvedCall();
        goto B66;

    B40:

    B66:
        CallIndirect(x9);

    B42:
        if (x19 != 0) goto B50;

    B43:
        return Result();

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        goto B34;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsActiveScreen(MenuScreenType screenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;

    B9:
        return Result();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B17:
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B11:
        if (x19 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        return Result();

    B13:
        UnresolvedCall();
    }

    public bool IsExistInScreenMap(MenuScreenType screenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool IsInstantiatedScreen(MenuScreenType screenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;

    B9:
        return Result();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool IsStacked(ScreenManager.BlurLayerTarget target)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private static ScreenLayerDataList LoadEntryScreenLayers()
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
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B6:
        if (w8 == 0) goto B51;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        return Result();

    B14:
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        goto B19;

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        if (x0 == 0) goto B39;

    B19:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;
        goto B45;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B45:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B26:
        if (w8 == 0) goto B37;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B17;
        UnresolvedCall();
        goto B17;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B39:
        UnresolvedCall();
    }

    private void OnCloseDialog(DialogBase dialog, DisplayLayerType layerType)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x22 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B3;
        if (x21 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        ScreenManager.RemoveBlurTarget(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B4:
        TailCall(Unresolved);
    }

    private void OnOpenPreprocessDialog(DialogBase dialog, DisplayLayerType layerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        TailCall(Sekai.ScreenManager.EnableBlurCore);

    B4:
        UnresolvedCall();
    }

    private void OnOpenedDialog()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        // cmn w19, #1
        if (ArmCondition.EQ) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B10:

    B11:
        return;
    }

    public void PauseArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (x19 == 0) goto B10;
        ScreenLayerArea.Pause(/* … */);
        ScreenLayerArea.SleepCharacters(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.MemoryEffectController.Hide);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void PlayArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        ScreenLayerArea.Play(/* … */);
        ScreenLayerArea.WakeUpCharacters(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.MemoryEffectController.UpdateEffect);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void PopScreenStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private IEnumerator PopUIScreen(bool isWaitExitAnimation = true)
    {
        // Generated implementations: 6, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenManager.<PopUIScreen>d__137>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void PreloadUIScreen(MenuScreenType screenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B20;
        // cmp w8, w20
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        if (w8 == 0) goto B18;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<ScreenManager.<PreloadUIScreenCore>d__138>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        UnresolvedCall();
    }

    private IEnumerator PreloadUIScreenCore(MenuScreenType screenType)
    {
        // Generated implementations: 6, 676 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenManager.<PreloadUIScreenCore>d__138>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void PushScreenStack(MenuScreenType screenType, object screenObject)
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
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        System.Tuple.Create<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CP.LimitedStack<__Il2CppFullySharedGenericType>.Push(/* … */);
        return;

    B7:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    public void PushUIScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B4;
        return;

    B4:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B24;
        // cmp w8, w21
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B9:
        if (w8 == 0) goto B22;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogError);

    B15:

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        UnresolvedCall();
    }

    public void PushUIScreen(MenuScreenType screenType, bool isWaitExitAnimation = false)
    {
        TailCall(Sekai.ScreenManager.PushUIScreen);
    }

    private IEnumerator PushUIScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenManager.<PushUIScreenCore>d__135>(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private IEnumerator PushUIScreenCore(MenuScreenType screenType, bool isWaitExitAnimation = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenManager.<PushUIScreenCore>d__134>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void RebuildScreen(MenuScreenType screenType, Action<ScreenLayer> onFinished, bool isFoward = true, bool isClearBootDataOnExitCancel = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenManager.<RebuildUIScreenCore>d__139>(/* … */);
        if (x24 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    public UniTask RebuildScreenAsync(MenuScreenType screenType, Action<ScreenLayer> onFinished, bool isFoward = true, bool isClearBootDataOnExitCancel = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<ScreenManager.<RebuildUIScreenCore>d__139>(/* … */);
        if (x24 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask);

    B4:
        UnresolvedCall();
    }

    private IEnumerator RebuildUIScreenCore(MenuScreenType screenType, Action<ScreenLayer> onFinished, bool isFoward = true, bool isClearBootDataOnExitCancel = false)
    {
        // Generated implementations: 6, 872 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenManager.<RebuildUIScreenCore>d__139>(/* … */);
        if (x24 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void ReleaseAssetRemovingScreen(Object holdObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenLayerAssetRemoving.Release);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ReleaseLoadingScreen(Object holdObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenLayerLoading.Release);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ReleaseLoadingScreenForce()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenLayerLoading.ForceRelease);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ReleaseNetworkIndicatorScreen(Object holdObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenLayerNetworkIndicator.Release);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ReleaseNetworkIndicatorScreenForce()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenLayerNetworkIndicator.ForceRelease);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void RemoveBlurByScreenLayer(ScreenLayer screenLayer, DisplayLayerType layerType)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x22 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B3;
        if (x21 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        ScreenManager.RemoveBlurTarget(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void RemoveBlurTarget(ScreenManager.BlurLayerTarget target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B13;

    B12:
        ScreenManager.ShowCommonBgParticle(/* … */);

    B13:
        if (x8 == 0) goto B19;
        ScreenManager.RemoveTarget(/* … */);
        // cmp w21, #1
        if (ArmCondition.GT) goto B16;
        TailCall(Sekai.ScreenManager.DisableBlur);

    B16:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ScreenManager.EnqueueBlur(/* … */);
        return;

    B29:
        CallIndirect(x8);
        if (w0 != 0) goto B12;
        goto B13;

    B19:
        UnresolvedCall();
    }

    public void RemoveEffectOverlayLayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        ScreenManager.GetUICamera(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x19 == 0) goto B6;

    B3:
        _ = UnityEngine.Camera.cullingMask;
        TailCall(UnityEngine.Camera.set_cullingMask);

    B9:
        UnresolvedCall();
        ScreenManager.GetUICamera(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void RemoveSceneBackKeyHandler(SceneManager.Scene scene)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void RemoveScreen(MenuScreenType screenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenManager.<RemoveScreenCore>d__144>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    public UniTask RemoveScreenAsync(MenuScreenType screenType, CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 58 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Sekai.ScreenManager.RemoveScreenCoroutine x1
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator RemoveScreenCore(MenuScreenType screenType, bool isForward = true, bool isClearBootDataOnExitCancel = false)
    {
        // Generated implementations: 6, 764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScreenManager.<RemoveScreenCore>d__144>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public IEnumerator RemoveScreenCoroutine(MenuScreenType screenType)
    {
        // Generated implementations: 6, 280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenManager.<RemoveScreenCoroutine>d__115>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void RemoveTarget(ScreenManager.BlurLayerTarget target)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (x22 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Sekai.ScreenManager.SetLayer);

    B10:
        UnresolvedCall();
    }

    private void SetAllLayerCanvasGroup(bool interactable, bool blockRaycasts = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        if (w8 == 0) goto B57;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B58;

    B54:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B59;

    B7:
        System.Array.GetEnumerator(/* … */);

    B8:
        if (x22 == 0) goto B36;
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
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x22 == 0) goto B37;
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
        if (x0 == 0) goto B38;
        // cmp x8, x9
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        ScreenManager.SetLayerCanvasGroup(/* … */);
        goto B8;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B55:
        if (x9 == 0) goto B56;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B54;

    B58:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;

    B59:
        UnresolvedCall();

    B32:

    B60:
        CallIndirect(x9);

    B34:
        if (x19 != 0) goto B42;
        return;

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B42:
        UnresolvedCall();
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B55;
        goto B34;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetBaseCamera(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenManager.GetUICamera(/* … */);
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B5:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x0 == 0) goto B15;
        ScreenCameraStack.SetBaseCamera(/* … */);
        if (w22 == 0) goto B12;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenCameraStack.AddToStack);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B17:
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenCameraStack.SetBaseCamera);

    B12:
        return;

    B15:
        UnresolvedCall();
    }

    private UniTask SetBlur(ScreenManager.BlurLayerTarget target, CancellationTokenSource cts, ScreenManager.BlurStackDirection dir = (ScreenManager.BlurStackDirection)0)
    {
        // Async MoveNext: 2864 bytes, 206 blocks, 81 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AreaController.get_IsRenderArea x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x2
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.SetBlurCore x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x4
        // Async call: UnityEngine.Behaviour.get_enabled x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 2912 bytes total.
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

    private void SetBlurCore(ScreenManager.BlurLayerTarget target, ScreenManager.BlurStackDirection dir = (ScreenManager.BlurStackDirection)0)
    {
        // Generated implementations: 3, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B210;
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

    B210:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B273;
        if ((w8 & (1UL << 0)) != 0) goto B213;
        UnresolvedCall();

    B213:
        if (x8 == 0) goto B271;
        if (w8 == 0) goto B215;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B216;
        goto B271;

    B215:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B271;

    B216:
        if ((w8 & (1UL << 0)) != 0) goto B218;
        UnresolvedCall();

    B218:
        if (x23 == 0) goto B273;
        if (x9 == 0) goto B223;

    B221:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B227;
        if (ArmCondition.NE) goto B221;

    B223:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B228;

    B224:
        if (x23 == 0) goto B232;

    B19:
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B273;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B273;
        UIBlurLayerManager.SetCanvas(/* … */);
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        ScreenManager.SetLayer(/* … */);
        ScreenManager.EnableBlur(/* … */);
        // cmp w21, #1
        if (ArmCondition.NE) goto B52;
        if (x20 != 0) goto B153;
        goto B273;

    B227:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B224;

    B228:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x24 != 0) goto B231;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B231:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 != 0) goto B19;

    B232:
        if (x0 == 0) goto B273;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B152;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B235;
        goto B236;

    B152:
        if ((w9 & (1UL << 0)) != 0) goto B236;

    B235:
        UnresolvedCall();

    B236:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B272;
        if ((w8 & (1UL << 0)) != 0) goto B239;
        UnresolvedCall();
        UnresolvedCall();

    B239:
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        goto B38;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        ScreenManager.SetLayer(/* … */);
        ScreenManager.DisableBlur(/* … */);
        goto B271;

    B52:
        if (x20 == 0) goto B273;

    B153:
        UnresolvedCall();
        if (x8 == 0) goto B273;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B273;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B273;
        if ((w8 & (1UL << 0)) != 0) goto B244;
        UnresolvedCall();

    B244:
        if (x23 == 0) goto B273;
        if (x9 == 0) goto B249;

    B247:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B251;
        if (ArmCondition.NE) goto B247;

    B249:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B252;
        goto B264;

    B251:
        CallIndirect(x8);
        if (w0 == 0) goto B264;

    B252:
        if (x24 != 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B69:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B273;
        if (x9 == 0) goto B159;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B159:
        UnresolvedCall();
        goto B253;

    B75:

    B253:
        CallIndirect(x9);

    B254:
        if (x25 == 0) goto B201;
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
        if ((w0 & (1UL << 0)) == 0) goto B260;
        if (x25 == 0) goto B202;
        if (x9 == 0) goto B90;

    B88:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B88;

    B90:
        UnresolvedCall();
        goto B256;

    B91:

    B256:
        CallIndirect(x8);
        if (x0 == 0) goto B126;
        if ((w8 & (1UL << 0)) != 0) goto B259;
        UnresolvedCall();
        UnresolvedCall();

    B259:
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        goto B254;

    B260:

    B261:
        if (x24 == 0) goto B165;
        if (x9 == 0) goto B101;

    B99:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B99;

    B101:
        UnresolvedCall();
        goto B103;

    B102:

    B103:
        CallIndirect(x8);

    B165:
        if (x23 != 0) goto B128;
        // cmp w22, #0x11
        if (ArmCondition.EQ) goto B269;
        if (w22 != 0) goto B271;

    B264:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B269;
        if ((w8 & (1UL << 0)) != 0) goto B267;
        UnresolvedCall();

    B267:
        if (x0 == 0) goto B273;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B269:
        if (w8 == 0) goto B115;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B116;
        goto B271;

    B115:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B271;

    B116:
        if (x0 == 0) goto B273;
        ScreenManager.BlurLayerTarget.AddCanvasCopyFrom(/* … */);
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        if (x8 == 0) goto B273;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        Extensions.GameObjectExtensions.SetLayer(/* … */);

    B271:
        return;

    B272:
        UnresolvedCall();
        goto B127;

    B273:
        UnresolvedCall();

    B201:
        UnresolvedCall();
        goto B127;

    B202:
        UnresolvedCall();
        goto B127;

    B126:
        UnresolvedCall();

    B127:

    B128:
        UnresolvedCall();
        goto B275;
        goto B275;
        goto B275;
        goto B139;
        goto B139;
        goto B275;

    B275:
        // cmp w1, #1
        if (ArmCondition.NE) goto B278;
        UnresolvedCall();
        UnresolvedCall();
        goto B261;

    B278:
        UnresolvedCall();
        goto B143;

    B139:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B49;
        UnresolvedCall();

    B142:
        UnresolvedCall();

    B143:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetLayer(string layerName, GameObject target)
    {
        UnityEngine.LayerMask.NameToLayer(/* … */);
        TailCall(Sekai.Extensions.GameObjectExtensions.SetLayer);
    }

    private void SetLayer(string layerName, ScreenManager.BlurLayerTarget target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        if ((w8 & (1UL << 31)) != 0) goto B18;
        goto B6;

    B5:
        // cmp w22, w8
        if (ArmCondition.GT) goto B18;

    B6:
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x23 == 0) goto B19;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        goto B15;

    B14:
        // cmp w27, w8
        if (ArmCondition.GE) goto B5;

    B15:
        if (x24 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        // cmp x0, x8
        if (ArmCondition.EQ) goto B14;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        Extensions.GameObjectExtensions.SetLayer(/* … */);
        goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void SetLayerCanvasGroup(DisplayLayerType layer, bool interactable, bool blockRaycasts = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x21 == 0) goto B13;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B11:
        if (x21 == 0) goto B13;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void SetSceneEnableBackKeyProcess(SceneManager.Scene scene, bool enable)
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void SetSceneExecuteBackKeyProcess(SceneManager.Scene scene, Action action)
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void SetScreenCoverDirect(Color color)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ColorFader.Set);

    B5:
        UnresolvedCall();
    }

    public UniTask SetUIBlurCaptureMode(UIBlurLayerManager.Mode mode)
    {
        // Async MoveNext: 1040 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.ScreenManager.SetUIBlurCaptureModeCore x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetUIBlurCaptureModeCore(UIBlurLayerManager.Mode mode)
    {
        // Async MoveNext: 1760 bytes, 118 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x2
        // Async call: Sekai.ScreenManager.SetUIBlurLayerManager x1
        // Async call: Sekai.UIBlurLayerManager.Enable x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.get_enabled x2
        // Generated implementations: 3, 1812 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetUIBlurLayerManager()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Resources.Load(/* … */);
        if (x0 != 0) goto B10;
        goto B11;

    B9:
        UnresolvedCall();
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B11;

    B10:
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B13:
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B17:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private void SetUICameraCullingMask(bool addBlur)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (w21 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.LayerMask.NameToLayer(/* … */);

    B8:
        ScreenManager.GetUICamera(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Camera.set_cullingMask);

    B10:
        UnresolvedCall();
    }

    private void SetUpScreenResolution()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Device.Screen.height;
        _ = UnityEngine.Device.Screen.width;
        // fcmp s0, s8
        if (ArmCondition.PL) goto B7;
        if (x0 != 0) goto B8;
        goto B10;

    B7:
        if (x0 == 0) goto B10;

    B8:
        ScreenCanvasScaler.ForceUpdate(/* … */);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.RectTransform.ForceUpdateRectTransforms);

    B10:
        UnresolvedCall();
    }

    public void SetupBgmPlayer(IBgmPlayer layerBgmPlayer)
    {
        TailCall(Unresolved);
    }

    public static void SetupInstance(ScreenManager target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public void SetupLayerBackgroundChanger(IBackgroundChanger layerBgChanger)
    {
        TailCall(Unresolved);
    }

    Il2CppObject* Sekai_ScreenManager__Show1ButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_Action_o* onClickOK, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F8ADC* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x22 == 0) goto B9;
        Common1ButtonDialog.Initialize(/* … */);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__Show1ButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_String_o* messageBodyKey, System_String_o* okButtonLabelKey, System_Action_o* onClickOK, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F8C00* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x24 == 0) goto B9;
        Common1ButtonDialog.Initialize(/* … */);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__Show1ButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_String_o* titleKey, System_String_o* messageBodyKey, System_String_o* okButtonLabelKey, System_Action_o* onClickOK, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F8D18* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x24 == 0) goto B9;
        Common1ButtonDialog.Initialize(/* … */);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__Show2ButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_Action_o* onClickOK, System_Action_o* onClickCancel, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F8F54* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x23 == 0) goto B9;
        CallIndirect(x9);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__Show2ButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_String_o* messageBodyKey, System_String_o* okButtonLabelKey, System_String_o* cancelButtonLabelKey, System_Action_o* onClickOK, System_Action_o* onClickCancel, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F9098* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x24 == 0) goto B9;
        CallIndirect(x9);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__Show2ButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_String_o* titleKey, System_String_o* messageBodyKey, System_String_o* okButtonLabelKey, System_String_o* cancelButtonLabelKey, System_Action_o* onClickOK, System_Action_o* onClickCancel, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F91CC* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x25 == 0) goto B9;
        CallIndirect(x10);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__Show2ButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, const MethodInfo_47F8E34* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        CallIndirect(x9);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public ScreenLayerAssetRemoving ShowAssetRemovingScreen(Object holdObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B9:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerAssetRemoving.Hold(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public void ShowBackground(Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B21:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        ScreenManager.EnableBlur(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerBackground.ShowBackground);

    B11:
        UnresolvedCall();
    }

    public void ShowBackground(ScreenLayerBackground.BackgroundType type, Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B23:
        ScreenManager.GetLayerComponent<object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B9:
        if (x21 == 0) goto B13;

    B24:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        ScreenManager.EnableBlur(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerBackground.ShowBackground);

    B11:
        ScreenManager.PauseArea(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B13:
        UnresolvedCall();
    }

    public void ShowBackground(string bundleName, string fileName, Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B21:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x23 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        ScreenManager.EnableBlur(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerBackground.ShowBackground);

    B11:
        UnresolvedCall();
    }

    private void ShowBackgroundEnableBlur(ScreenLayerBackground bg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        TailCall(Sekai.ScreenManager.EnableBlur);

    B4:
        UnresolvedCall();
    }

    public void ShowBackgroundSync(string bundleName, string fileName, Action<CrossFader.FinishedStatus> onFinished, ScreenLayerBackground.BackgroundType backgroundType = (ScreenLayerBackground.BackgroundType)0)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B21:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x24 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<ScreenManager.BlurLayerTarget>(/* … */);
        ScreenManager.EnableBlur(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerBackground.ShowBackgroundSync);

    B11:
        UnresolvedCall();
    }

    private void ShowCommonBgParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenLayerBackground.ShowCommonParticle);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ShowConfirmPlayLoginStoryDialog(MasterSpecialStoryEpisode masterSpecialStoryEpisode, int lastOpenedSpecialStoryCellViewDataId, Action<MasterSpecialStoryEpisode> setMasterSpecialStoryEpisodeCallback, Action<int> showNewsDialogCallback)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public T ShowDialog<T>(DialogType dialogType, DisplayLayerType layerType = (DisplayLayerType)4, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        if (x8 != 0) goto B13;
        UnresolvedCall();
        if (x8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x21 == 0) goto B9;
        DialogBase.Initialize(/* … */);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public ScreenLayerLoading ShowLoadingScreen(Object holdObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B9:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerLoading.Hold(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public void ShowModuleMaintenanceDialog()
    {
        // Generated implementations: 1, 192 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B10;
        if (x24 == 0) goto B11;

    B8:
        if (x20 != 0) goto B14;
        goto B16;

    B10:
        UnresolvedCall();
        if (x24 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B14:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.Common1ButtonDialog.SetMessageBodyText);

    B16:
        UnresolvedCall();
    }

    public void ShowModuleMaintenanceSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__ShowMultiButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_Collections_Generic_Dictionary_string__Action__o* actionDic, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F9400* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x22 == 0) goto B9;
        CallIndirect(x9);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ScreenManager__ShowMultiButtonDialog_object_ (Sekai_ScreenManager_o* __this, int32_t dialogType, System_String_o* messageBodyKey, System_Collections_Generic_Dictionary_string__string__o* labelKeyDic, System_Collections_Generic_Dictionary_string__Action__o* actionDic, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_47F9508* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x24 == 0) goto B9;
        CommonMultiButtonDialog.Initialize(/* … */);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public ScreenLayerNetworkIndicator ShowNetworkIndicatorScreen(Object holdObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B9:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerNetworkIndicator.Hold(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public void ShowOutOfPeriodPlayLoginStoryDialog(Action onClickOKCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;
    }

    public T ShowSubWindowDialog<T>(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)244, DisplayLayerType layerType = (DisplayLayerType)4)
    {
        if (x8 != 0) goto B13;
        UnresolvedCall();
        if (x8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x22 == 0) goto B9;
        CallIndirect(x9);
        CallIndirect(x9);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.ScreenManager.CalcContentsSize);
    }

    public void StartCoroutineInExternal(IEnumerator coroutine)
    {
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void SwitchNetworkIndicatorDisplayType(ScreenLayerNetworkIndicator.DisplayType displayType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B7;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerNetworkIndicator.UpdateDisplayType);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    bool Sekai_ScreenManager__TryGetActiveDialog_object_ (Sekai_ScreenManager_o* __this, Il2CppObject** dialog, const MethodInfo_47F9724* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.GetActiveDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    bool Sekai_ScreenManager__TryGetActiveDialog_object_ (Sekai_ScreenManager_o* __this, int32_t layerType, Il2CppObject** dialog, const MethodInfo_47F97C8* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        ScreenManager.GetActiveDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    private static bool TryGetEnterPreparer(ScreenLayerState next, out IScreenPrepareBeforeEnter preparer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x8, #0
        return Result();
    }

    public bool TryGetScreenLayerData(MenuScreenType screenType, out ScreenLayerData screenLayerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Inequality(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void Update()
    {
        _ = UnityEngine.Device.Screen.width;
        // cmp w0, w8
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Device.Screen.height;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B4;

    B2:
        _ = UnityEngine.Device.Screen.width;
        _ = UnityEngine.Device.Screen.height;
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    public void WhiteIn(float delay, float duration, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B7;
        _ = ColorFader.CurrentColor;
        ColorFader.Set(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B7;
        TailCall(Sekai.ColorFader.Play);

    B7:
        UnresolvedCall();
    }

    public void WhiteOut(float delay, float duration, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B7;
        _ = ColorFader.CurrentColor;
        ColorFader.Set(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B7;
        TailCall(Sekai.ColorFader.Play);

    B7:
        UnresolvedCall();
    }

    public Vector2 WorldToScreenPoint(Vector3 position, Nullable<Vector2> referencePoint)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        ScreenManager.GetUICamera(/* … */);
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenManager.GetUICamera(/* … */);
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.NullReferenceException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B21:
        _ = UnityEngine.Device.Screen.width;
        _ = UnityEngine.Device.Screen.height;
        goto B16;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B19;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Canvas.scaleFactor;
        return Result();

    B19:
        UnresolvedCall();
    }

    public Vector2 get_BaseScreenToUIRatio()
    {
        return Result();
    }

    public object get_BootArgObject()
    {
        return Result();
    }

    public ScreenCameraStack get_CameraStack()
    {
        return Result();
    }

    public Vector2 get_ContentSize()
    {
        return Result();
    }

    public bool get_EnableMysekaiBackKeyProcess()
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public static bool get_ExistsInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Object.op_Inequality);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static ScreenManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B13;

    B5:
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
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        UnityEngine.GameObject.Find(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x19 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public float get_InverseRootScale()
    {
        return Result();
    }

    public bool get_IsActiveDialogQueue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsContentSizeFixed()
    {
        // fcmp s0, #0.0
        return Result();
    }

    public bool get_IsPlayFading()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if (x0 == 0) goto B13;
        TailCall(Sekai.ColorFader.get_IsPlayFading);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public bool get_IsPopUIScreen()
    {
        return Result();
    }

    public bool get_IsUILayerWorking()
    {
        // cmp x8, #0
        return Result();
    }

    public Action get_OnExecuteMysekaiBackKeyProcess()
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Camera get_RenderCamera()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Canvas.get_worldCamera);

    B5:
        UnresolvedCall();
    }

    public Canvas get_RootCanvas()
    {
        return Result();
    }

    public float get_RootScale()
    {
        return Result();
    }

    public Vector2 get_ScreenToUIRatio()
    {
        return Result();
    }

    public LimitedStack<Tuple<ScreenLayerState, object, ScreenLayer.BootArgBase>> get_UiScreenStack()
    {
        return Result();
    }

    public void set_BootArgObject(object value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableMysekaiBackKeyProcess(bool value)
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void set_IsPopUIScreen(bool value)
    {
        return;
    }

    public void set_OnExecuteMysekaiBackKeyProcess(Action value)
    {
        ScreenManager.GetSceneBackKeyHandler(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 49.
}
