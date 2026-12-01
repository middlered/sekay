// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartDialog
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerPreviewStartDialog
{
    public MusicScoreMakerPreviewStartDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private int CalculateMaxBar(MusicScoreMakerData musicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x0 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        // fcmp s0, #0.0
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);
        goto B41;

    B9:
        // cmp x20, #0
        if (ArmCondition.LE) goto B43;
        if (w8 == 0) goto B44;

    B11:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B13;

    B13:
        if (x0 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B45;
        // cmp w9, #3
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x21 == 0) goto B46;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        System.String.Split(/* … */);
        if (x0 == 0) goto B47;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        System.Single.TryParse(/* … */);
        // fcmp s0, #0.0
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B16;

    B34:
        System.Single.TryParse(/* … */);
        // cmp w0, #0
        goto B16;

    B35:
        goto B42;

    B36:
        goto B42;

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        // fcmp s0, s1
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);

    B41:
        // fcmp s0, #0.0

    B42:
        return Result();

    B43:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetMaxTicks(/* … */);
        if (w8 != 0) goto B11;

    B44:
        UnresolvedCall();
        goto B11;

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private MusicScorePreviewPlayData CreatePreviewPlayData()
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

    B2:
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(/* … */);
        if (x0 == 0) goto B91;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetTimeFromTicks(/* … */);
        if (x8 == 0) goto B91;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(/* … */);
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x24 == 0) goto B22;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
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
        if (x2 == 0) goto B104;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B13;

    B21:
        goto B87;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B96;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B90;
        // cmn w8, #1
        if (ArmCondition.NE) goto B27;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B48;
        if (x24 == 0) goto B93;

    B37:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x25 != 0) goto B37;
        goto B88;

    B41:
        // cmp x9, x10
        // ccmp x8, x23, #8, lt
        if (ArmCondition.LT) goto B27;
        if (x22 == 0) goto B94;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B44:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x21 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B44;

    B48:
        // cmp x8, x23
        if (ArmCondition.LT) goto B27;
        // cmp x8, x9
        if (ArmCondition.GE) goto B27;
        if (x22 == 0) goto B95;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B27;

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B53:
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B75;
        if (x20 == 0) goto B73;

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B76;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B109;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddNote(/* … */);
        goto B57;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B70;
        goto B71;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B71;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B109;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B92;

    B73:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B66;
        goto B76;

    B75:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B98;

    B76:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B77:
        if (x8 == 0) goto B91;
        if (x1 == 0) goto B81;
        if (x20 == 0) goto B91;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEventRange(/* … */);
        if (x8 == 0) goto B91;

    B81:
        if (x1 == 0) goto B85;
        if (x8 == 0) goto B85;
        if (x20 == 0) goto B91;
        UnresolvedCall();
        goto B86;

    B85:
        if (x20 == 0) goto B91;

    B86:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScorePreviewPlayData>(/* … */);

    B87:
        return Result();

    B88:
        UnresolvedCall();
        goto B112;

    B89:
        UnresolvedCall();
        goto B112;

    B90:
        UnresolvedCall();
        goto B112;

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();
        goto B112;

    B93:
        UnresolvedCall();
        goto B112;

    B94:
        UnresolvedCall();
        goto B112;

    B95:
        UnresolvedCall();
        goto B112;

    B96:
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        goto B101;

    B98:
        if ((w9 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();
        goto B106;

    B100:

    B101:
        if ((w9 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B110;

    B104:
        UnresolvedCall();
        goto B112;

    B105:

    B106:
        if ((w9 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B111;

    B109:
        UnresolvedCall();
        goto B112;

    B110:
        UnresolvedCall();
        goto B112;

    B111:
        UnresolvedCall();

    B112:
        goto B134;
        goto B145;
        goto B134;
        goto B145;
        goto B134;
        goto B144;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B134;
        goto B151;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B144;
        goto B134;
        goto B145;
        goto B144;

    B134:
        // cmp w1, #1
        if (ArmCondition.NE) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B77;
        goto B147;

    B138:
        UnresolvedCall();
        goto B155;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;

    B144:

    B145:
        // cmp w1, #1
        if (ArmCondition.NE) goto B148;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B24;

    B147:
        UnresolvedCall();

    B148:
        UnresolvedCall();
        goto B155;
        goto B151;
        goto B151;

    B151:
        // cmp w1, #1
        if (ArmCondition.NE) goto B154;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B53;
        UnresolvedCall();

    B154:
        UnresolvedCall();

    B155:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static float FindFeverStartTimeSec(EventBase[] eventArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.LT) goto B16;
        goto B6;

    B5:
        if (ArmCondition.EQ) goto B10;

    B6:
        if (x10 == 0) goto B5;
        // cmp w16, w15
        if (ArmCondition.LO) goto B5;
        // cmp x14, x11
        if (ArmCondition.NE) goto B5;
        goto B15;

    B10:
        goto B12;

    B11:
        if (ArmCondition.EQ) goto B16;

    B12:
        if (x10 == 0) goto B11;
        // cmp w14, w13
        if (ArmCondition.LO) goto B11;
        // cmp x12, x11
        if (ArmCondition.NE) goto B11;

    B15:

    B16:
        return Result();
    }

    private int GetFeverStartBar(EventBase[] eventArray, MusicScoreMakerData musicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartDialog.FindFeverStartTimeSec(/* … */);
        if (x19 == 0) goto B9;
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B9;
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);

    B9:
        return Result();
    }

    private void OnAutoModeToggleChanged(bool isOn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 == 0) goto B18;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B6:
        if (w8 == 0) goto B21;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B8:
        if (w8 == 0) goto B24;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B11:
        if (w8 == 0) goto B28;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B40;

    B14:
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;
        goto B40;

    B17:
        // cmp w8, #1
        if (w8 != 0) goto B5;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B19:
        if (x0 == 0) goto B41;
        UnityEngine.UI.Toggle.SetIsOnWithoutNotify(/* … */);
        if (w8 != 0) goto B7;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B22:
        if (x0 == 0) goto B41;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w8 != 0) goto B9;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B25:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;

    B29:
        if (x1 == 0) goto B40;
        if (x0 == 0) goto B41;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromBar);

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B33:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        if (w8 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B37:
        if (x0 == 0) goto B41;
        TailCall(UnityEngine.UI.Toggle.SetIsOnWithoutNotify);

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B40:
        return;

    B41:
        UnresolvedCall();
    }

    private void OnBarInputChanged(string value)
    {
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B4;
        // cmp w8, w9
        // cmp w8, #1
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromBar(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnBarInputEndEdit(string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        // cmp w8, w9
        // cmp w8, #1
        if (w8 != 0) goto B6;
        goto B11;

    B5:
        // cmp w8, #1
        if (w8 == 0) goto B11;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B8:
        if (w8 == 0) goto B15;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B19;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B16:
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B19;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromBar(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void OnBarModeToggleChanged(bool isOn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B6:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B41;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x0 == 0) goto B42;
        UnityEngine.UI.Toggle.SetIsOnWithoutNotify(/* … */);

    B12:
        // cmp w8, w9
        // cmp w8, #1
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B14:
        if (w8 == 0) goto B30;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B17:
        if (w9 == 0) goto B34;

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        goto B41;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B21:
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        if (w8 == 0) goto B38;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;
        goto B41;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B27:
        if (x0 == 0) goto B42;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B42;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (w8 != 0) goto B15;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B31:
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B33:
        UnresolvedCall();
        if (w9 != 0) goto B18;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;

    B35:
        if (x1 == 0) goto B41;
        if (x0 == 0) goto B42;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromBar);

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B39:
        if (x0 == 0) goto B42;
        TailCall(UnityEngine.UI.Toggle.SetIsOnWithoutNotify);

    B41:
        return;

    B42:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartDialog.CreatePreviewPlayData(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B3:
        if (w8 == 0) goto B16;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B5:
        if (w9 == 0) goto B20;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B7:
        if (w9 == 0) goto B26;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B9:
        if (x0 == 0) goto B28;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.ClearPreview);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B13:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B4;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B17:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (w9 != 0) goto B6;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B21:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (w9 != 0) goto B8;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private void OnPreviewBarChanged(int newBar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp w20, w9
        // cmp w20, #1
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(MusicScoreMakerData musicScoreMakerData, EventBase[] eventArray, Action<MusicScorePreviewPlayData> onDecideCallback, int masterMusicSec = 0, float fillerSec = 0)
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartDialog.GetFeverStartBar(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B4:
        if (w9 == 0) goto B36;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B6:
        if (w9 == 0) goto B48;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B49;

    B8:
        if (w8 == 0) goto B56;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartDialog.CalculateMaxBar(/* … */);
        if (w22 == 0) goto B14;
        if (x0 == 0) goto B57;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.SetMaxBar(/* … */);
        if (x0 == 0) goto B57;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.SetFeverStartBar(/* … */);
        if (x21 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w9 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B23;

    B18:
        UnresolvedCall();
        if (w9 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B20:
        if (x1 == 0) goto B23;
        if (x0 == 0) goto B57;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromBar);

    B23:
        return;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B25:
        if (x0 == 0) goto B57;
        UnityEngine.UI.Toggle.SetIsOnWithoutNotify(/* … */);
        if (x8 == 0) goto B57;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B29:
        if (x8 == 0) goto B57;
        if (x9 == 0) goto B57;
        goto B34;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B33:
        if (x8 == 0) goto B57;

    B34:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w9 != 0) goto B5;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B37:
        if (x0 == 0) goto B57;
        UnityEngine.UI.Toggle.SetIsOnWithoutNotify(/* … */);
        if (x8 == 0) goto B57;
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B41:
        if (x8 == 0) goto B57;
        if (x9 == 0) goto B57;
        goto B46;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;

    B45:
        if (x8 == 0) goto B57;

    B46:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w9 != 0) goto B7;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B49:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B57;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B57;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (w8 != 0) goto B9;

    B56:
        UnresolvedCall();
        goto B9;

    B57:
        UnresolvedCall();
    }

    private void UpdatePreview()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x1 == 0) goto B9;
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromBar);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
