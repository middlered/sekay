// Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageCell
namespace Sekai.CharacterArchive.Mysekai;

class GeneralTalkCategoryMysekaiPageCell
{
    public GeneralTalkCategoryMysekaiPageCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearViewData()
    {
        TailCall(Unresolved);
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public void SetViewData(GeneralTalkCategoryMysekaiPageCellData cellData)
    {
        UnresolvedCall();
        TailCall(Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageCell.SetupView);
    }

    private void SetupView()
    {
        if (x21 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B5;

    B5:
        if (x20 == 0) goto B22;
        // cmp x8, #0
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCellCharacterIconView.Setup(/* … */);
        if (x22 == 0) goto B22;
        if (x8 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B12:

    B13:
        if (x20 == 0) goto B22;
        // cmp x8, #0
        CharacterArchive.CharacterArchivePageCellTag.SetTag(/* … */);
        if (x0 == 0) goto B22;
        CharacterArchive.CharacterArchivePageCellTag.Show(/* … */);
        if (x0 != 0) goto B19;
        goto B22;

    B17:
        if (x20 == 0) goto B22;
        CharacterArchive.CharacterArchivePageCellTag.Hide(/* … */);
        if (x0 == 0) goto B22;

    B19:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        if (x20 == 0) goto B22;
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

}
