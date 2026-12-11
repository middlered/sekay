// Sekai.CharacterArchiveCardMemorialCategoryReleaseConditionDialog
namespace Sekai;

class CharacterArchiveCardMemorialCategoryReleaseConditionDialog
{
    public CharacterArchiveCardMemorialCategoryReleaseConditionDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Initialize(CardMemorialVoicePageCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B19;
        CharacterArchiveCardMemorialCategoryReleaseConditionDialog.InitializeCardThumbnail(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private void InitializeCardThumbnail(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.CreateCardThumbnailUserResource(/* … */);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x20 == 0) goto B8;
        _ = CardViewDataBase.IsOnlyAfterTraining;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsCardThumbnail.SetMemorialEffect);

    B8:
        UnresolvedCall();
    }

}
