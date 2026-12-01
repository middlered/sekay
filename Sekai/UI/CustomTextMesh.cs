// Sekai.UI.CustomTextMesh
namespace Sekai.UI;

class CustomTextMesh
{
    public CustomTextMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 == 0) goto B4;
        TailCall(TMPro.TextMeshProUGUI..ctor);

    B4:
        UnresolvedCall();
        TailCall(TMPro.TextMeshProUGUI..ctor);
    }

    private void ApplyAssetBundleFontSettings()
    {
        UI.CustomTextMesh.ApplyFontAsset(/* … */);
        TailCall(Sekai.UI.CustomTextMesh.ApplyMaterialPreset);
    }

    private void ApplyFontAsset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B9:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        _ = TMPro.TMP_Text.transform;
        CP.GameObjectUtility.GetHierarchyPath(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B17:
        TailCall(TMPro.TMP_Text.set_font);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void ApplyMaterialPreset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B9:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        _ = TMPro.TMP_Text.transform;
        CP.GameObjectUtility.GetHierarchyPath(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B17:
        TailJumpIndirect(x3);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private float CalculateScaleX(float textWidth, float rectWidth)
    {
        // fcmp s2, s1
        if (ArmCondition.LE) goto B2;

    B2:
        return Result();
    }

    private void EnableParentContentSizeFitter(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x20 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void ForceRebuildLayout()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallIndirect(x9);
        _ = TMPro.TMP_Text.rectTransform;
        if (w9 == 0) goto B7;
        TailCall(UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate);

    B7:
        UnresolvedCall();
        TailCall(UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate);
    }

    private float GetTextWidth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localScale;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.set_localScale(/* … */);
        CallIndirect(x9);
        _ = TMPro.TMP_Text.rectTransform;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        CallIndirect(x9);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B12;
        _ = TMPro.TMP_Text.textBounds;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B10;
        _ = TMPro.TMP_Text.textBounds;
        goto B12;

    B10:
        CallIndirect(x9);
        TMPro.TMP_Text.GetPreferredValues(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B12;

    B12:
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.set_localScale(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void InitializeOriginalScaleX()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.localScale;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private bool IsRectSizeChanged(float currentRectWidth)
    {
        // fcmp s0, s1
        return Result();
    }

    private bool IsTextChanged()
    {
        CallIndirect(x9);
        TailCall(System.String.op_Inequality);
    }

    private bool IsValidRectWidth(float rectWidth)
    {
        // fcmp s0, #0.0
        return Result();
    }

    private bool IsWidthScaleFitEnabled()
    {
        return Result();
    }

    private void LateUpdate()
    {
        CallIndirect(x9);
        System.String.op_Inequality(/* … */);
        // cmp w0, #0
        // ccmp w8, #0, #4, ne
        if (ArmCondition.EQ) goto B7;
        UI.CustomTextMesh.UpdateMaxValueUpToAutoSize(/* … */);

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s9, s0
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        UI.CustomTextMesh.UpdateWidthScaleFit(/* … */);

    B12:
        // fcmp s9, s0
        if (ArmCondition.LE) goto B14;

    B14:
        if (w20 != 0) goto B18;
        goto B19;

    B16:
        if (w20 == 0) goto B19;
        UI.CustomTextMesh.UpdateWidthScaleFit(/* … */);

    B18:
        CallIndirect(x9);
        TailCall(Unresolved);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void ResetScaleX(Vector3 currentScale)
    {
        // fcmp s0, s8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_localScale);

    B4:
        UnresolvedCall();
    }

    public void SetActive(bool value)
    {
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    public void SetDefaultFontDB()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(TMPro.TMP_Text.set_font);
    }

    public void SetDefaultFontEB()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(TMPro.TMP_Text.set_font);
    }

    public void SetMaterialOutlineColor(Color newColor)
    {
        UnresolvedCall();
        TailCall(TMPro.TMP_Text.set_outlineColor);
    }

    public void SetNumericReplaceIfExceedsThreshold(int value, int threshold, string replacement, bool breakSpace = false)
    {
        // cmp w1, w2
        if (ArmCondition.LE) goto B4;
        if ((w20 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        CallIndirect(x9);
        return;

    B4:
        System.Int32.ToString(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B2;

    B5:
        UITextUtility.ChangeNonBreakingSpace(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetText(string value, bool breakSpace = false)
    {
        if ((w2 & (1UL << 0)) != 0) goto B7;
        UITextUtility.ChangeNonBreakingSpace(/* … */);

    B7:
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void SetWordingKey(string key)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetWordingKey(string key, object[] args)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetWordingText(string key)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UI.CustomTextMesh.UpdateWordingText);
    }

    public void SetWordingText(string key, object[] args)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UI.CustomTextMesh.UpdateWordingText);
    }

    private bool ShouldUpdateAutoSize(bool textChanged)
    {
        // cmp w8, #0
        return Result();
    }

    private bool ShouldUpdateWidthScaleFit(bool textChanged, bool rectSizeChanged)
    {
        return Result();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected override void Start()
    {
        UnityEngine.EventSystems.UIBehaviour.Start(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.localScale;

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.rect;

    B9:
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        UI.CustomTextMesh.ApplyFontAsset(/* … */);
        TailCall(Sekai.UI.CustomTextMesh.ApplyMaterialPreset);

    B8:
        UnresolvedCall();
    }

    private void UpdateLastRectWidth(float currentRectWidth)
    {
        return;
    }

    private void UpdateLastText()
    {
        CallIndirect(x9);
        TailCall(Unresolved);
    }

    public void UpdateMaxValueUpToAutoSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        // cmp x22, x23
        if (ArmCondition.GT) goto B11;
        if (w8 == 0) goto B9;
        TMPro.TMP_Text.set_fontSize(/* … */);
        goto B9;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        TMPro.TMP_Text.set_fontSizeMax(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        System.String.Substring(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        System.String.Substring(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        _ = TMPro.TMP_Text.rectTransform;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B9:
        // cmp x22, x23
        UI.CustomTextMesh.EnableParentContentSizeFitter(/* … */);
        TailCall(TMPro.TMP_Text.set_enableAutoSizing);

    B10:
        UnresolvedCall();
    }

    private void UpdateWidthScaleFit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localScale;

    B3:
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localScale;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B12;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UI.CustomTextMesh.GetTextWidth(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B12;
        // fcmp s0, s11
        if (ArmCondition.LE) goto B13;
        goto B13;

    B11:
        // fcmp s0, s10
        if (ArmCondition.NE) goto B13;

    B12:
        return;

    B13:
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Transform.set_localScale);

    B15:
        UnresolvedCall();
    }

    public void UpdateWordingText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x9 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        goto B12;

    B8:
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);

    B12:
        TailJumpIndirect(x3);
    }

    public float get_FontSize()
    {
        return Result();
    }

    public float get_PreferredHeight()
    {
        TailJumpIndirect(x2);
    }

    public RectTransform get_RectTransform()
    {
        TailCall(TMPro.TMP_Text.get_rectTransform);
    }

    public string get_Text()
    {
        TailJumpIndirect(x2);
    }

    public bool get_UseWordingKey()
    {
        return Result();
    }

    public string get_WordingKey()
    {
        return Result();
    }

    public void set_FontSize(float value)
    {
        TailCall(TMPro.TMP_Text.set_fontSize);
    }

    public void set_UseWordingKey(bool value)
    {
        return;
    }

    public void set_WordingKey(string value)
    {
        TailCall(Unresolved);
    }

}
