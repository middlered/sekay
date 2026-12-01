// Sekai.MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog
namespace Sekai.MusicScoreMaker.Ingame;

class MusicScoreMakerCustomQuantizeDialog
{
    static MusicScoreMakerCustomQuantizeDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public MusicScoreMakerCustomQuantizeDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void CalculateBaseNoteAndSplit(int division)
    {
        // cmp w1, #3
        return;
    }

    public int GetInputDivision()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B17;
        _ = UIPartsNumericSelector.Value;
        // fcmp s0, s1
        goto B16;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x8 == 0) goto B17;
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B14;
        goto B15;

    B14:

    B15:

    B16:
        // cmp w8, w9
        return Result();

    B17:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);

    B11:
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x20 == 0) goto B32;
        if (x0 == 0) goto B33;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        goto B13;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x19 == 0) goto B35;
        UnresolvedCall();
        if (w0 == 0) goto B30;
        // cmp w2, #1
        if (ArmCondition.LT) goto B31;
        System.Array.Clear(/* … */);
        goto B31;

    B30:

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnInputValueChanged(string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B6;
        // cmp w10, #0
        if (ArmCondition.LE) goto B7;
        // cmp w10, w1
        if (ArmCondition.LE) goto B8;
        // cmp w1, #1
        if (ArmCondition.GE) goto B20;

    B6:
        return;

    B7:
        // cmp w9, w8
        goto B20;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B16;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (x0 == 0) goto B22;
        _ = UIPartsNumericSelector.Value;
        // fcmp s0, s1
        // cmp w8, w1
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B22;
        UIPartsNumericSelector.UpdateValue(/* … */);

    B16:

    B17:
        // cmp w1, #1
        if (ArmCondition.LT) goto B6;
        // cmp w10, w9
        if (ArmCondition.LE) goto B21;

    B20:

    B21:
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.SyncInputFields(/* … */);
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.UpdateResultText(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    private void OnQuantizeDivisionInputEndEdit(string value)
    {
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        // cmp w8, w20
        // cmp w8, #0
        if (ArmCondition.GT) goto B4;
        goto B5;

    B3:
        // cmp w20, #1

    B4:
        // cmp w1, #1
        if (ArmCondition.LT) goto B8;

    B5:
        // cmp w10, w9
        if (ArmCondition.LE) goto B7;

    B7:
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.SyncInputFields(/* … */);
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.UpdateResultText(/* … */);

    B8:
        return;
    }

    private void OnSelectorValueChanged()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        _ = UIPartsNumericSelector.Value;
        // fcmp s0, s1
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        // cmp w8, w10
        if (ArmCondition.LE) goto B10;

    B10:
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.SyncInputFields(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.UpdateResultText);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(int currentDivision)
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

    B2:
        // cmp w21, #0x781
        if (ArmCondition.GE) goto B6;
        // cmp w21, #4
        if (ArmCondition.LT) goto B11;
        if (w8 != 0) goto B7;
        goto B12;

    B6:
        if (w8 == 0) goto B12;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B8:
        if (w9 == 0) goto B21;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B26;

    B11:
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B13:
        if (x0 == 0) goto B27;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B27;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B27;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w9 != 0) goto B9;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B27;
        UIPartsNumericSelector.Setup(/* … */);

    B26:
        TailCall(Sekai.MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.UpdateResultText);

    B27:
        UnresolvedCall();
    }

    private void SyncInputFields(int splitCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B15;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x0 == 0) goto B15;
        _ = UIPartsNumericSelector.Value;
        // fcmp s0, s1
        // cmp w9, w8
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B15;
        UIPartsNumericSelector.UpdateValue(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void UpdateResultText()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B12;
        // cmp w9, w8
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B10:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateSplitCount(int splitCount)
    {
        // cmp w1, #1
        if (ArmCondition.LT) goto B4;
        // cmp w10, w9
        if (ArmCondition.LE) goto B3;

    B3:
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.SyncInputFields(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.UpdateResultText);

    B4:
        return;
    }

}
