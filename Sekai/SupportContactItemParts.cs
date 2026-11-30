// Sekai.SupportContactItemParts
namespace Sekai;

class SupportContactItemParts
{
    public SupportContactItemParts()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DisableParts()
    {
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    public string GetContents()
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
        // cmp w8, #4
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        if (x0 != 0) goto B22;
        goto B47;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B8:
        if (w8 == 0) goto B32;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();
        if (x0 != 0) goto B17;
        goto B47;
        if (x0 == 0) goto B47;

    B17:
        TailCall(Sekai.ScrollableInputField.GetText);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;

    B22:
        TailJumpIndirect(x2);
        if (x0 == 0) goto B47;
        _ = UIPartsDateTimeDropDown.YearString;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B47;
        _ = UIPartsDateTimeDropDown.MonthString;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B47;
        _ = UIPartsDateTimeDropDown.DayString;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B34;

    B29:
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B34:
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = UIPartsDateTimeDropDown.YearString;
        if (x20 == 0) goto B47;
        if (w8 == 0) goto B48;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = UIPartsDateTimeDropDown.MonthString;
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = UIPartsDateTimeDropDown.DayString;
        // cmp w8, #4
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = UIPartsDateTimeDropDown.DateTime;
        // cmp w8, #6
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        TailCall(System.String.Concat);

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    public void Initialize(string title, SupportContactItemParts.PartsType type, List<string> contents, bool isMust = false, int width = 640)
    {
        // Generated implementations: 1, 92 bytes total.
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
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        SupportContactItemParts.DisableParts(/* … */);
        // cmp w22, #4
        if (ArmCondition.HI) goto B15;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B56;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B56;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B56;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x21 == 0) goto B56;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        goto B23;

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B17:
        if (w8 == 0) goto B54;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);

    B23:
        return;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (x0 != 0) goto B42;
        goto B56;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B56;
        goto B43;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B56;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (x0 == 0) goto B56;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B42:

    B43:
        TailJumpIndirect(x2);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = System.DateTime.Now;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B56;
        UIPartsDateTimeDropDown.Setup(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        TailCall(UnityEngine.RectOffset.set_top);

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B56:
        UnresolvedCall();
    }

    public string get_Title()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        // cmp x0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get__IsMust()
    {
        return Result();
    }

    public SupportContactItemParts.PartsType get__Type()
    {
        return Result();
    }

    private void set__IsMust(bool value)
    {
        return;
    }

    private void set__Type(SupportContactItemParts.PartsType value)
    {
        return;
    }

}
