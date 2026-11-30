// Sekai.CustomProfile.TextData
namespace Sekai.CustomProfile;

class TextData
{
    public TextData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public TextData(TextContentView content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B10;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnresolvedCall();
        _ = CustomProfile.TextContentView.FontId;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B10;
        _ = TMPro.TMP_Text.alignment;
        if (x8 == 0) goto B9;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B10;

    B7:
        if (x8 == 0) goto B11;
        _ = CustomProfile.TextContentView.LineSpacing;
        return Result();

    B9:
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public TextAlignmentOptions get_AligmentType()
    {
        return Result();
    }

}
