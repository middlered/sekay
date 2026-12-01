// Sekai.AddMusicScoreEventDataDialog
namespace Sekai;

class AddMusicScoreEventDataDialog
{
    public AddMusicScoreEventDataDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private string BuildValidatedBpmValue(string value, AddMusicScoreEventDataDialog.BpmValueParseResult parseResult, bool use999, bool truncateDecimal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w23 == 0) goto B4;
        goto B11;

    B4:
        // cmp w22, #4
        if (ArmCondition.GE) goto B8;
        if ((x19 & (1UL << 32)) == 0) goto B11;
        if (x20 == 0) goto B16;
        goto B10;

    B8:
        if (x20 == 0) goto B16;

    B10:
        System.String.Substring(/* … */);

    B11:
        if ((x19 & (1UL << 32)) == 0) goto B15;
        // cmp w23, #1
        if (ArmCondition.LT) goto B15;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B16;
        // cmp w21, #0
        System.String.Substring(/* … */);
        TailCall(System.String.Concat);

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private static string FormatBpmForInput(decimal bpm)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        System.Decimal.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B6;
        goto B32;

    B6:
        CallConstructor<System.Decimal>(/* … */);
        if (w8 == 0) goto B9;
        System.Decimal.op_GreaterThanOrEqual(/* … */);
        if (w0 == 0) goto B10;

    B8:
        goto B32;

    B9:
        UnresolvedCall();
        System.Decimal.op_GreaterThanOrEqual(/* … */);
        if (w0 != 0) goto B8;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Decimal.Round(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Decimal.ToString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B18;

    B16:
        if (x0 == 0) goto B35;
        _ = System.String.Chars;

    B18:
        if (x19 == 0) goto B35;
        System.String.IndexOf(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B28;
        System.String.Substring(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #4
        if (ArmCondition.LT) goto B23;
        System.String.Substring(/* … */);

    B23:
        System.String.Substring(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #4
        if (ArmCondition.LT) goto B26;
        System.String.Substring(/* … */);
        if (x0 == 0) goto B35;

    B26:
        System.String.TrimEnd(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B32;

    B28:
        // cmp w8, #4
        if (ArmCondition.LT) goto B32;
        System.String.Substring(/* … */);
        goto B31;

    B30:
        System.String.Concat(/* … */);

    B31:

    B32:
        // cmp x9, x8
        if (ArmCondition.NE) goto B34;
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private static string FormatHighSpeedForInput(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Single.ToString(/* … */);
        return Result();
    }

    public void HideDeleteButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void OnBpmInputEndEdit(string value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B2:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        if (w8 == 0) goto B21;

    B3:
        System.Decimal.TryParse(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Decimal>(/* … */);
        if (w8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B11:
        if (w8 == 0) goto B24;

    B12:
        System.Decimal.Min(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        System.Decimal.Max(/* … */);
        AddMusicScoreEventDataDialog.FormatBpmForInput(/* … */);
        if (x19 == 0) goto B25;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;
        return;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B20:
        UnresolvedCall();
        _ = System.Globalization.CultureInfo.InvariantCulture;
        if (w8 != 0) goto B3;

    B21:
        UnresolvedCall();
        goto B3;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B24:
        UnresolvedCall();
        goto B12;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void OnClickDelete()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    private void OnTimeSignatureNumeratorInputEndEdit(string value)
    {
        System.Int32.TryParse(/* … */);
        // cmp w8, #0x63
        // cmp w8, #1
        // cmp w0, #0
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private AddMusicScoreEventDataDialog.BpmValueParseResult ParseBpmValue(string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = System.String.Chars;
        if (x19 == 0) goto B5;
        System.String.IndexOf(/* … */);
        // cmp w0, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    private int ParseIntegerValue(string value, int length)
    {
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        if (x1 == 0) goto B7;

    B3:
        // cmp w22, w8
        if (ArmCondition.GE) goto B5;
        _ = System.String.Chars;
        // cmn w8, #0xa
        // cmp w19, w22
        if (ArmCondition.NE) goto B3;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void Setup(MusicScoreEventType musicScoreEventType, Nullable<decimal> initialBpm, Nullable<float> initialHighSpeed, Nullable<ValueTuple<int, int>> initialTimeSignature)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        // cmp w23, #3
        if (ArmCondition.EQ) goto B25;
        // cmp w23, #1
        if (ArmCondition.EQ) goto B16;
        if (w23 != 0) goto B92;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B90;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        AddMusicScoreEventDataDialog.FormatBpmForInput(/* … */);
        goto B40;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B90;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        System.Single.ToString(/* … */);
        goto B35;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B90;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B56;
        goto B57;

    B34:

    B35:
        if (x20 == 0) goto B90;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_contentType(/* … */);
        goto B48;

    B38:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B58;

    B39:

    B40:
        if (x21 == 0) goto B90;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x8 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);

    B48:
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B90;
        goto B88;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B57;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();

    B58:
        // cmp w8, #0x63
        // cmp w8, #1
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B90;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_lineType(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_inputType(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_keyboardType(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_characterValidation(/* … */);
        if (x0 == 0) goto B90;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x8 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, #8
        if (ArmCondition.LE) goto B79;
        // cmp w22, #0x10
        if (ArmCondition.EQ) goto B83;
        // cmp w22, #0x20
        if (ArmCondition.EQ) goto B82;
        // cmp w22, #0x40
        if (ArmCondition.NE) goto B81;
        goto B84;

    B79:
        // cmp w8, #7
        if (ArmCondition.HS) goto B81;
        goto B84;

    B81:
        goto B84;

    B82:
        goto B84;

    B83:

    B84:
        if (x0 == 0) goto B90;
        UI.CustomDropdown.Setup(/* … */);
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B90;

    B88:
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B91;
        return;

    B90:
        UnresolvedCall();

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool ShouldTruncateDecimalPart(int decimalLength)
    {
        // cmp w1, #3
        return Result();
    }

    public void ShowDeleteButton(Action onClickDelete)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private static int TimeSignatureDenominatorToDropdownIndex(int denominator)
    {
        // cmp w0, #8
        if (ArmCondition.LE) goto B5;
        // cmp w0, #0x10
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #0x20
        if (ArmCondition.EQ) goto B8;
        // cmp w0, #0x40
        if (ArmCondition.NE) goto B7;
        return Result();

    B5:
        // cmp w8, #7
        if (ArmCondition.HS) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        return Result();

    B9:
        return Result();
    }

    private void ValidateBpmInput(string value)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;

    B1:
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B10;
        _ = System.String.Chars;
        if (x20 == 0) goto B10;
        System.String.IndexOf(/* … */);
        // cmp w0, #0
        AddMusicScoreEventDataDialog.ValidateBpmIntegerPart(/* … */);
        // cmp w25, #3
        if (ArmCondition.GT) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B1;

    B8:
        // cmp w25, #3
        AddMusicScoreEventDataDialog.BuildValidatedBpmValue(/* … */);
        if (x0 == 0) goto B10;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B10:
        UnresolvedCall();
    }

    private void ValidateBpmIntegerPart(string value, int integerLength, out bool needsUpdate, out bool use999)
    {
        // cmp w2, #4
        if (ArmCondition.GE) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        if (x20 == 0) goto B22;
        // cmp w8, #0
        if (ArmCondition.LE) goto B13;
        _ = System.String.Chars;
        // cmn w9, #0xa
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B5:
        goto B18;

    B6:
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        _ = System.String.Chars;
        // cmn w8, #0xa
        // cmp w8, #2
        if (ArmCondition.LT) goto B12;
        _ = System.String.Chars;
        // cmn w8, #0xa
        // cmp w8, #3
        if (ArmCondition.LT) goto B12;
        _ = System.String.Chars;
        // cmn w8, #0xa
        goto B12;

    B11:

    B12:
        // cmp w21, #0x3e7
        goto B20;

    B13:
        goto B18;

    B14:
        // cmp w9, #2
        if (ArmCondition.LT) goto B18;
        _ = System.String.Chars;
        // cmn w8, #0xa
        // cmp w23, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #3
        if (ArmCondition.LT) goto B18;
        _ = System.String.Chars;
        // cmn w8, #0xa

    B18:
        // cmp w21, #0x3e8
        if (ArmCondition.LT) goto B21;

    B20:

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void ValidateTimeSignatureNumeratorInput(string value)
    {
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B7;
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;
        // cmp w8, #0x64
        if (ArmCondition.LO) goto B7;
        goto B5;

    B4:

    B5:
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B8;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public string get_DropdownText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public string get_InputFieldText()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
