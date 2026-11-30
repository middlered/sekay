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
        _ = CustomProfile.TextContentView.Value;
        UnresolvedCall();
        _ = CustomProfile.TextContentView.FontId;
        _ = CustomProfile.TextContentView.Align;
        _ = CustomProfile.TextContentView.FontColorId;
        _ = CustomProfile.TextContentView.FontSize;
        _ = CustomProfile.TextContentView.OutlineColorId;
        _ = CustomProfile.TextContentView.OutlineSize;
        _ = CustomProfile.TextContentView.LineSpacing;
        return Result();

    B10:
        UnresolvedCall();
    }

    public TextAlignmentOptions get_AligmentType()
    {
        return Result();
    }

}
