// Sekai.UIPartsMusicDifficultyPlayLevel
namespace Sekai;

class UIPartsMusicDifficultyPlayLevel
{
    public UIPartsMusicDifficultyPlayLevel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyAppendNoPlusOffset(bool isPlus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w20 & (1UL << 0)) == 0) goto B14;

    B11:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B15;

    B12:
        CallIndirect(x9);
        return;

    B13:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B11;

    B14:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 != 0) goto B12;

    B15:
        UnresolvedCall();
    }

    private static string BuildPlayLevelText(CustomTextMesh levelText, float plusFontSize, int playLevel, bool isPlus, Nullable<float> plusSizeRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B16;

    B8:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B13;
        if (x21 == 0) goto B18;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicUtility.FormatPlayLevelWithPlusFontSize(/* … */);
        goto B17;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        MusicUtility.FormatPlayLevel(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private static float GetFirstDigitTop(CustomTextMesh levelText)
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (w9 == 0) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public override void Hide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.Hide);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private static void KeepDigitHeight(CustomTextMesh levelText, ref Nullable<float> baseMarginBottom, float plusFontSize, int playLevel, bool isPlus, Nullable<float> plusSizeRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        if (x19 == 0) goto B25;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B24;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B24;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B17:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B26;
        System.Int32.ToString(/* … */);
        UI.CustomTextMesh.SetText(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallIndirect(x9);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public void KeepDigitHeight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        TailCall(Sekai.UIPartsMusicDifficultyPlayLevel.KeepDigitHeight);

    B2:
        TailCall(Sekai.UIPartsMusicDifficultyPlayLevel.KeepDigitHeight);
    }

    public void Setup(MasterMusicDifficultyModel musicDifficultyModel)
    {
        if (x1 == 0) goto B2;
        _ = MasterMusicDifficultyModel.PlayLevel;
        TailCall(Sekai.UIPartsMusicDifficultyPlayLevel.Setup);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicDifficulty musicDifficulty, int playLevel, bool isPlus = false, Nullable<float> plusSizeRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UIPartsMusicDifficulty.Setup(/* … */);
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B9;
        TMPro.TMP_Text.set_enableWordWrapping(/* … */);
        if (x0 == 0) goto B9;
        TMPro.TMP_Text.set_enableWordWrapping(/* … */);
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (w0 == 0) goto B29;
        UIPartsMusicDifficultyPlayLevel.BuildPlayLevelText(/* … */);
        if (x24 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        UIPartsMusicDifficultyPlayLevel.ApplyAppendNoPlusOffset(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 != 0) goto B15;
        goto B9;

    B29:
        UIPartsMusicDifficultyPlayLevel.BuildPlayLevelText(/* … */);
        if (x24 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B9;

    B15:
        UI.CustomTextMesh.SetActive(/* … */);
        if (w9 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B32;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B19:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B9;
        System.String.ToUpper(/* … */);
        if (x20 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);

    B32:
        return;

    B9:
        UnresolvedCall();
    }

    public override void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.Show);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
