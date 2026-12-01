// Sekai.CustomProfile.GenerateTextData
namespace Sekai.CustomProfile;

class GenerateTextData
{
    public GenerateTextData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public GenerateTextData(TextContentView textContent)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        UnresolvedCall();
        _ = CustomProfile.TextContentView.FontId;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B6;
        _ = TMPro.TMP_Text.alignment;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        _ = CustomProfile.TextContentView.LineSpacing;
        return Result();

    B6:
        UnresolvedCall();
    }

    public GenerateTextData(TextData data)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public GenerateTextData(string text, int fontId, int align, float fontSize, float outlineSize, int fontColorId, int outlineColorId, float lineSpacing)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool Equals(GenerateTextData other)
    {
        if (x1 == 0) goto B12;
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B11;
        // fcmp s3, s4
        // fcmp s3, s0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B11;
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;
        TailCall(System.String.op_Equality);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public TextAlignmentOptions get_Align()
    {
        return Result();
    }

}
