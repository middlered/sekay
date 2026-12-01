// Sekai.UIPartsNumberChanger
namespace Sekai;

class UIPartsNumberChanger
{
    public UIPartsNumberChanger()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void HideAfterDisplay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B20;
        if (x0 != 0) goto B18;
        goto B25;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B20;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B14:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B25;

    B18:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B24;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void SetText(int numBefore, int numAfter, string formatBefore, string formatAfter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        System.Int32.ToString(/* … */);
        if ((w23 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B29;
        UI.CustomTextMesh.SetText(/* … */);
        goto B15;

    B7:
        System.String.Format(/* … */);
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B15;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B13:
        if (x0 == 0) goto B29;
        CallIndirect(x9);

    B15:
        System.String.IsNullOrEmpty(/* … */);
        System.Int32.ToString(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B18:
        if (x0 == 0) goto B29;
        UI.CustomTextMesh.SetText(/* … */);

    B20:
        return;

    B21:
        System.String.Format(/* … */);
        if (w8 != 0) goto B17;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B23:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;
        goto B27;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B27:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        return;

    B29:
        UnresolvedCall();
    }

    public void SetText(string before, string after)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B11;
        goto B17;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B10:
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B12:
        if (x0 == 0) goto B24;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B15:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B18:
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B20:
        if (x0 == 0) goto B24;
        TailJumpIndirect(x3);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void SetUp(int numBefore, int numAfter)
    {
        UIPartsNumberChanger.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w20, w19
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.UIPartsNumberChanger.HideAfterDisplay);

    B3:
        return;

    B4:
        TailCall(Sekai.UIPartsNumberChanger.ShowAfterDisplay);
    }

    public void SetUp(string formatBefore, string formatAfter, int numBefore, int numAfter)
    {
        UIPartsNumberChanger.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w20, w19
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.UIPartsNumberChanger.HideAfterDisplay);

    B3:
        return;

    B4:
        TailCall(Sekai.UIPartsNumberChanger.ShowAfterDisplay);
    }

    public void SetUpChangeAfterColorFormat(int numBefore, int numAfter, bool activeEmptyFormat = false, bool isEmptyBefore = false, bool isEmptyAfter = false, bool addPlusMark = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (w25 == 0) goto B10;
        if (w26 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();

    B33:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        goto B9;

    B8:
        PaletteUtility.GetColorCode(/* … */);

    B9:
        System.String.Concat(/* … */);

    B10:
        if (w25 == 0) goto B36;
        if (w24 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        goto B25;

    B36:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        // cmp w21, w20
        if (ArmCondition.LT) goto B21;

    B20:
        if (ArmCondition.LE) goto B23;
        goto B22;

    B38:
        PaletteUtility.GetColorCode(/* … */);
        // cmp w21, w20
        if (ArmCondition.GE) goto B20;

    B21:

    B22:
        PaletteUtility.GetColorCode(/* … */);

    B23:
        // cmp w22, #0
        goto B39;

    B24:
        PaletteUtility.GetColorCode(/* … */);

    B25:

    B39:
        System.String.Concat(/* … */);
        UIPartsNumberChanger.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        // cmp w21, w20
        if (ArmCondition.NE) goto B30;
        TailCall(Sekai.UIPartsNumberChanger.HideAfterDisplay);

    B29:
        return;

    B30:
        TailCall(Sekai.UIPartsNumberChanger.ShowAfterDisplay);
    }

    private void ShowAfterDisplay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 != 0) goto B18;
        goto B25;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B20;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B14:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B25;

    B18:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B23;
        return;

    B23:
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    private string get_FormatEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        goto B5;

    B4:
        PaletteUtility.GetColorCode(/* … */);

    B5:
        TailCall(System.String.Concat);
    }

    private string get_NumberAfterColorCode()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        TailCall(Sekai.PaletteUtility.GetColorCode);
    }

    public void set_ItemName(string value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B13;
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
