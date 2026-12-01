// Sekai.Live2D.Live2DModelView<object>
namespace Sekai.Live2D;

class Live2DModelView<object>
{
    public Live2DModelView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void BindModel(T model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        Live2D.Live2DModel.add_OnChangeRenderActive(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void ChangeRenderOrientation(RenderOrientation orientation)
    {
        if (x0 == 0) goto B2;
        Live2D.Live2DModel.set_RenderOrientation(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public virtual void Destroy(bool isUnloadAB, bool immediate = false, bool isDestroyGameObject = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w20 == 0) goto B12;

    B14:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B13;
        Live2D.Live2DModel.remove_OnChangeRenderActive(/* … */);
        if (x0 == 0) goto B13;
        Live2D.Live2DModel.Destroy(/* … */);
        UnresolvedCall();
        if (w20 != 0) goto B14;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void FadeColor(float r, float g, float b, float duration, Action callback)
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        Live2D.Live2DModelView<object>.FadeColorCoroutine(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B2:
        UnresolvedCall();
    }

    private IEnumerator FadeColorCoroutine(float targetR, float targetG, float targetB, float duration, Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Live2D.Live2DModelView.<FadeColorCoroutine>d__25<object>>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    void Sekai_Live2D_Live2DModelView_object___FadeOpacity (Sekai_Live2D_Live2DModelView_T__o* __this, float target, float duration, System_Action_o* callback, const MethodInfo_493ED20* method) // Native signature
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        CP.SystemUtility.StopCoroutine(/* … */);
        Live2D.Live2DModelView<object>.FadeOpacityCoroutine(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    void Sekai_Live2D_Live2DModelView_object___FadeOpacity (Sekai_Live2D_Live2DModelView_T__o* __this, float target, float duration, float delay, System_Action_o* callback, const MethodInfo_493EE04* method) // Native signature
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        CP.SystemUtility.StopCoroutine(/* … */);
        Live2D.Live2DModelView<object>.FadeOpacityCoroutine(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator FadeOpacityCoroutine(float target, float duration, float delay, Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Live2D.Live2DModelView.<FadeOpacityCoroutine>d__29<object>>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    protected void OnChangeRenderActive(Live2DModel model)
    {
        if (x1 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Live2D.Live2DModel.UpdateRenderOrientation);

    B12:
        if (x0 == 0) goto B15;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
    }

    public void SetColor(float r, float g, float b)
    {
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void SetOpacity(float opacity)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    protected virtual void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B9:
        if (w8 == 0) goto B13;

    B5:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        goto B5;
    }

    protected virtual void UpdateRenderOrientation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B6:
        if (x8 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B22;
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B35;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B35;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        goto B34;

    B22:
        return;

    B23:
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x20 == 0) goto B35;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;

    B34:
        TailCall(UnityEngine.Transform.set_localScale);

    B35:
        UnresolvedCall();
    }

    protected void UpdateScaleWithScreenSize(float targetScaleX, float targetScaleY)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localScale);

    B5:
        UnresolvedCall();
    }

    public T get_Model()
    {
        return Result();
    }

    public Color get_ModelColor()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public RenderOrientation get_RenderOrientation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public void set_Model(T value)
    {
        TailCall(Unresolved);
    }

}
