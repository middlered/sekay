// Sekai.CharacterArchiveGachaCategoryReleaseConditionDialog
namespace Sekai;

class CharacterArchiveGachaCategoryReleaseConditionDialog
{
    public CharacterArchiveGachaCategoryReleaseConditionDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        TailJumpIndirect(x2);
    }

    public void Initialize(int cardId, string cardNamePrefix, string characterName, string releaseCondition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CharacterArchiveGachaCategoryReleaseConditionDialog.InitializeCardThumbnail(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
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
        if (x0 == 0) goto B6;
        TailJumpIndirect(x9);

    B6:
        UnresolvedCall();
    }

}
