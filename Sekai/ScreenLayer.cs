// Sekai.ScreenLayer
namespace Sekai;

class ScreenLayer
{
    public ScreenLayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void ChangeExitAnimationType(ScreenOutAnimType animType)
    {
        return;
    }

    public void ChangeStartAnimationType(ScreenInAnimType animType)
    {
        return;
    }

    private IScreenInOutAnim CreateAlphaAnimation(float start, float target, bool includeChild)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B9:
        CallIndirect(x9);
        return Result();

    B10:
        UnresolvedCall();
    }

    private IScreenInOutAnim CreateMaskAnimation(float start, float target, Texture2D maskTexture, Rect uv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B5;
        ScreenMaskInOut.Setup(/* … */);
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

    private IScreenInOutAnim CreateScaleAnimation(Vector3 start, Vector3 target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

    private IScreenInOutAnim CreateSlideAnimation(Vector3 start, Vector3 target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

    protected IScreenInOutAnim CreateSlideAnimation(GameObject targetObject, Vector3 start, Vector3 target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B5:
        if (x20 == 0) goto B9;

    B6:
        CallIndirect(x9);
        CallIndirect(x9);
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B8:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();
    }

    private void DestroyScreenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B10;

    B8:
        return;

    B9:

    B10:
        CallIndirect(x8);
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B14:
        // cmp w10, w9
        if (ArmCondition.LO) goto B17;
        // cmp x8, x1
        if (ArmCondition.NE) goto B17;

    B16:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    protected void ExitAnimationDone()
    {
        TailCall(Sekai.ScreenLayer.OnFinishExitAnim);
    }

    protected void ExitModeAuto()
    {
        return;
    }

    protected void ExitModeManual()
    {
        return;
    }

    public virtual object GetStackObject()
    {
        return Result();
    }

    protected void HideComponentRoot()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;

    B2:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    protected virtual void OnBoot(ScreenLayer.BootArgBase bootData)
    {
        return;
    }

    protected virtual void OnExitScene()
    {
        return;
    }

    protected virtual void OnExitStart()
    {
        return;
    }

    protected virtual void OnExited()
    {
        return;
    }

    private void OnFinishExitAnim()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B6;
        ScreenLayer.DestroyScreenAnimation(/* … */);
        if (w8 == 0) goto B10;

    B5:
        return;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.EnableTapScreen(/* … */);
        ScreenLayer.DestroyScreenAnimation(/* … */);
        if (w8 != 0) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishStartAnim()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayer.DestroyScreenAnimation(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B5;
        return;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B9:
        UnresolvedCall();
    }

    protected virtual void OnFinishStartAnimation()
    {
        return;
    }

    protected virtual void OnInitComponent()
    {
        return;
    }

    public IEnumerator OnScreenLayerBoot(ScreenLayerData screenData, ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 6, 536 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayer.<OnScreenLayerBoot>d__46>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void OnScreenLayerExitScene()
    {
        TailJumpIndirect(x2);
    }

    public IEnumerator OnScreenLayerExitStart()
    {
        // Generated implementations: 6, 412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayer.<OnScreenLayerExitStart>d__62>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void OnScreenLayerExited()
    {
        TailJumpIndirect(x2);
    }

    public void OnScreenLayerInitComponent()
    {
        ScreenLayer.ShowComponentRoot(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

    public void OnScreenLayerStart()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void OnScreenStart()
    {
        return;
    }

    public virtual void OnWillExit()
    {
        return;
    }

    protected virtual void PlayExitAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.DestroyScreenAnimation(/* … */);
        // cmp w8, #8
        if (ArmCondition.HI) goto B62;
        TailJumpIndirect(x10);
        UnresolvedCall();
        if (w8 != 0) goto B62;
        if (x20 != 0) goto B63;
        goto B75;
        if (x0 == 0) goto B83;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B83;
        goto B27;
        if (x0 == 0) goto B83;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B83;

    B27:
        CallIndirect(x9);
        goto B60;
        if (x0 == 0) goto B83;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B83;
        goto B48;
        if (x0 == 0) goto B83;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B83;

    B48:
        CallIndirect(x9);
        goto B60;
        if (x8 == 0) goto B83;
        ScreenLayer.CreateAlphaAnimation(/* … */);
        goto B61;
        if (x0 == 0) goto B83;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.localScale;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B83;
        CallIndirect(x9);

    B60:
        CallIndirect(x9);

    B61:
        UnresolvedCall();

    B62:
        if (x20 == 0) goto B75;

    B63:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        TailJumpIndirect(x3);
        if (w9 == 0) goto B76;
        if (x8 == 0) goto B83;
        if (w9 == 0) goto B77;
        goto B78;
        UnresolvedCall();
        if (x20 != 0) goto B63;

    B75:
        TailCall(Sekai.ScreenLayer.OnFinishExitAnim);

    B76:
        if (x8 == 0) goto B83;

    B77:

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B83;
        ScreenMaskInOut.Setup(/* … */);
        CallIndirect(x9);
        goto B61;

    B83:
        UnresolvedCall();
    }

    protected virtual void PlayStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.DestroyScreenAnimation(/* … */);
        // cmp w8, #8
        if (ArmCondition.HI) goto B66;
        TailJumpIndirect(x10);
        goto B65;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B82;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B82;
        goto B25;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B82;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B82;

    B25:
        CallIndirect(x9);
        goto B47;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B82;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B82;
        goto B46;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B82;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B82;

    B46:
        CallIndirect(x9);

    B47:
        goto B64;
        if (x8 == 0) goto B82;
        ScreenLayer.CreateAlphaAnimation(/* … */);
        goto B65;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (w9 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B54:
        if (x0 != 0) goto B62;
        goto B82;
        if (w9 == 0) goto B75;
        if (x8 == 0) goto B82;
        if (w9 == 0) goto B76;
        goto B77;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B61:
        UnresolvedCall();
        if (x0 == 0) goto B82;

    B62:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B82;
        CallIndirect(x9);

    B64:
        CallIndirect(x9);

    B65:
        UnresolvedCall();

    B66:
        if (x20 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        goto B74;

    B72:
        TailCall(Sekai.ScreenLayer.OnFinishStartAnim);

    B73:

    B74:
        TailJumpIndirect(x3);

    B75:
        if (x8 == 0) goto B82;

    B76:

    B77:
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B82;
        ScreenMaskInOut.Setup(/* … */);
        CallIndirect(x9);
        goto B65;

    B82:
        UnresolvedCall();
    }

    protected virtual void ReceiveBootData<T>(T bootData)
    {
        return;
    }

    public void ReverseExitAnimationType()
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return;
    }

    public void ReverseStartAnimationType()
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return;
    }

    protected void ScreenBootDone()
    {
        return;
    }

    protected void ScreenExitDone()
    {
        return;
    }

    protected void ScreenWillExitDone(ScreenLayer.WillExitBehaviourStatus status = (ScreenLayer.WillExitBehaviourStatus)1)
    {
        return;
    }

    protected void ShowComponentRoot()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;

    B2:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    protected void StartAnimationDone()
    {
        TailCall(Sekai.ScreenLayer.OnFinishStartAnim);
    }

    public virtual bool get_EnableBlur()
    {
        return Result();
    }

    public Camera get_LayerCamera()
    {
        return Result();
    }

    public object get_LayerStackObject()
    {
        return Result();
    }

    public ScreenLayer.InsertDirection get_ScreenInsertDirection()
    {
        return Result();
    }

    public ScreenLayer.State get_ScreenLayerState()
    {
        return Result();
    }

    public ScreenLayer.WillExitBehaviourStatus get_WillExitBehaviour()
    {
        return Result();
    }

    public void set_LayerStackObject(object value)
    {
        TailCall(Unresolved);
    }

    public void set_ScreenInsertDirection(ScreenLayer.InsertDirection value)
    {
        return;
    }

    protected void set_WillExitBehaviour(ScreenLayer.WillExitBehaviourStatus value)
    {
        return;
    }

}
