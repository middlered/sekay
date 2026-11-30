// Sekai.CustomProfile.ScreenLayerCustomProfileViewer
namespace Sekai.CustomProfile;

class ScreenLayerCustomProfileViewer
{
    public ScreenLayerCustomProfileViewer()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void DestroyAllPageInfoAsync(int waitFramePerDestroyCount)
    {
        // Async MoveNext: 1640 bytes, 131 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x5
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void DetachChildrenOf(ref ProfileCardView view)
    {
        if (x0 == 0) goto B3;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.DetachChildren);

    B3:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B70;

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
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B70;

    B6:
        if (x20 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B30;

    B9:
        if (x8 == 0) goto B20;

    B10:
        if (x8 == 0) goto B107;
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        // cmp x21, x8
        if (ArmCondition.NE) goto B34;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        goto B33;

    B20:
        if (x8 == 0) goto B116;
        if ((w8 & (1UL << 0)) == 0) goto B117;

    B22:
        if (w8 == 0) goto B118;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardGroup>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileViewer.BootArgs>(/* … */);
        if (x20 == 0) goto B10;

    B30:
        if (w8 != 0) goto B32;

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x20 == 0) goto B70;
        DynamicAtlasStudio.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B70;

    B59:
        if (x8 == 0) goto B70;
        // cmp x28, x8
        if (ArmCondition.GE) goto B71;
        if (x20 == 0) goto B70;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x25 == 0) goto B70;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B121;

    B68:
        // cmp x28, x8
        if (ArmCondition.HS) goto B120;
        UnresolvedCall();
        if (x8 != 0) goto B59;

    B70:
        UnresolvedCall();

    B71:
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        _ = UnityEngine.Screen.width;
        if (x0 == 0) goto B70;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B70;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s2, s0
        if (ArmCondition.PL) goto B83;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        _ = UnityEngine.Screen.width;
        if (x0 == 0) goto B70;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B70;
        _ = UnityEngine.RectTransform.rect;
        goto B88;

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        if (x0 == 0) goto B70;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B70;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.Screen.width;

    B88:
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        UI.SnapScroll.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B70;
        CustomProfile.ScreenLayerCustomProfileViewer.SafeGetCachedComponentProfileCardView(/* … */);
        if (x0 == 0) goto B70;
        if (x8 == 0) goto B70;
        CustomProfile.ScreenLayerCustomProfileViewer.SafeGetCachedComponentProfileCardView(/* … */);
        if (x0 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B70;
        CustomProfile.ScreenLayerCustomProfileViewer.SafeGetCachedLoadingCircle(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        _ = CustomProfile.ProfileCardData.ContentCount;
        if (x8 == 0) goto B70;
        CustomProfile.ScreenLayerCustomProfileViewer.SafeGetCachedLoadingCircle(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B107:
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B70;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        // cmp x22, x8
        if (ArmCondition.NE) goto B34;
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        UnresolvedCall();
        goto B33;

    B116:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B117:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B118:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B120:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator OnBuildCoroutine(ProfileCardGroup source)
    {
        // Generated implementations: 6, 1492 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileViewer.<OnBuildCoroutine>d__40>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator OnBuiltCardUnitCoroutine(int index, ProfileCardData profileCard)
    {
        // Generated implementations: 8, 2500 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileViewer.<OnBuiltCardUnitCoroutine>d__41>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B2;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B4:
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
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

    B2:
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        if (x20 == 0) goto B48;
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);
        if (x20 == 0) goto B48;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B9:
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B12:

    B13:
        if (x0 == 0) goto B48;
        DynamicAtlasStudio.Release(/* … */);
        if (x8 == 0) goto B48;
        goto B17;

    B16:
        UnityEngine.Object.Destroy(/* … */);
        if (x8 == 0) goto B48;

    B17:
        // cmp w21, w9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B16;
        UnresolvedCall();
        goto B16;

    B21:
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B24;

    B23:
        UnityEngine.Object.Destroy(/* … */);

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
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
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B23;
        UnresolvedCall();
        goto B23;

    B38:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 != 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B46:
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileViewer.<OnBuildCoroutine>d__40>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 8, 1144 bytes total.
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

    B2:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;

    B20:
        // cmp x20, x9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B23;
        // cmp x21, x20
        CustomProfile.ViewerPageDot.set_Active(/* … */);
        if (x8 != 0) goto B20;

    B23:
        UnresolvedCall();

    B24:
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B18:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B19:
        UnresolvedCall();
    }

    private ProfileCardView SafeGetCachedComponentProfileCardView(RectTransform obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x21 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x20 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private UIPartsLoadingCircle SafeGetCachedLoadingCircle(RectTransform obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x20 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B9:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        goto B18;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B15:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);

    B18:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x19 == 0) goto B23;
        UnityEngine.Transform.set_localScale(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    private void SetEnableLongPressProcess(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;
        goto B6;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B14;

    B6:
        if (x9 == 0) goto B5;

    B8:
        // cmp x22, x9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B13;
        // cmp w21, w9
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x8 != 0) goto B8;

    B13:
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetVisibilityCardContentOf(int index, bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        // cmp w9, w20
        if (ArmCondition.LS) goto B22;
        if (x9 == 0) goto B20;
        goto B7;

    B6:
        if (x8 == 0) goto B21;

    B7:
        // cmp w9, w20
        if (ArmCondition.LS) goto B22;
        if (x0 == 0) goto B21;
        // cmp w22, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B14;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B14:
        if (x8 == 0) goto B21;
        // cmp w9, w20
        if (ArmCondition.LS) goto B22;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void UpdateComment(string value)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B7;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;
        UnresolvedCall();

    B6:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileViewer.UpdateGeneralContentStringValue);

    B7:
        UnresolvedCall();
    }

    private void UpdateCurrentPageView(int targetPageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B7;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, w20
        if (x0 != 0) goto B10;
        goto B15;

    B7:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;

    B10:
        UI.SnapScroll.SetPage(/* … */);
        if (x8 == 0) goto B15;

    B12:
        // cmp x21, x9
        if (ArmCondition.GE) goto B16;
        if (x0 == 0) goto B15;
        // cmp x20, x21
        CustomProfile.ViewerPageDot.set_Active(/* … */);
        if (x8 != 0) goto B12;

    B15:
        UnresolvedCall();

    B16:
        return;
    }

    private void UpdateGeneralContentStringValue(int type, string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.LT) goto B30;
        goto B6;

    B5:
        // cmp x24, x9
        if (ArmCondition.GE) goto B30;

    B6:
        if (x9 == 0) goto B5;
        goto B11;

    B8:
        UnresolvedCall();

    B9:
        CallIndirect(x8);

    B10:
        if (x8 == 0) goto B31;

    B11:
        // cmp x24, x9
        if (ArmCondition.HS) goto B32;
        if (x0 == 0) goto B31;
        // cmp w22, w9
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B31;
        // cmp x24, x9
        if (ArmCondition.HS) goto B32;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        // cmp w11, w10
        if (ArmCondition.LO) goto B31;
        // cmp x9, x8
        if (ArmCondition.NE) goto B31;
        // cmp w8, w20
        if (ArmCondition.NE) goto B10;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B31;
        if (x9 == 0) goto B8;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;
        goto B8;

    B29:
        goto B9;

    B30:
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    private void UpdatePageDots(int currentPageIndex)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        // cmp w21, w20
        CustomProfile.ViewerPageDot.set_Active(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    private void UpdateTwitterId(string value)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B7;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;
        UnresolvedCall();

    B6:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileViewer.UpdateGeneralContentStringValue);

    B7:
        UnresolvedCall();
    }

    private void UpdateUserName(string value)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B7:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileViewer.UpdateGeneralContentStringValue);

    B8:
        UnresolvedCall();
    }

    public bool get_IsBuilding()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsDestroying()
    {
        // cmp x8, #0
        return Result();
    }

    public List<ValueTuple<ProfileContentViewBase, ObjectData>>[] get_PageInfo()
    {
        return Result();
    }

}
