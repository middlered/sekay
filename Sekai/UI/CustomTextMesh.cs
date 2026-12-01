// Sekai.UI.CustomTextMesh
namespace Sekai.UI;

class CustomTextMesh
{
    public CustomTextMesh()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(TMPro.TextMeshProUGUI..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(TMPro.TextMeshProUGUI..ctor);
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

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if (w8 == 0) goto B3;
        CallIndirect(x9);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        CallIndirect(x9);
        UnresolvedCall();
        TailCall(Sekai.UI.CustomTextMesh.UpdateMaxValueUpToAutoSize);

    B3:
        return;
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
        TailCall(Sekai.UI.CustomTextMesh.UpdateWordingText);
    }

    public void UpdateMaxValueUpToAutoSize()
    {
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
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        CallIndirect(x9);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B9:
        // cmp x22, x23
        UI.CustomTextMesh.EnableParentContentSizeFitter(/* … */);
        TailCall(TMPro.TMP_Text.set_enableAutoSizing);

    B10:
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
