// Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCell
namespace Sekai.CharacterArchive.Mysekai;

class FixtureTalkCategoryMysekaiPageCell
{
    public FixtureTalkCategoryMysekaiPageCell()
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

    private void OnFinishLoadFixtureThumbnail(AssetManager.BundleElement element)
    {
        if (x8 == 0) goto B6;
        if (x1 == 0) goto B7;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B7;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void RegisterCallbackFixtureListButton(Action onClick)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void RegisterCallbackFixtureThumbnailButton(Action onClick)
    {
        if (x0 == 0) goto B3;
        UIPartsItemThumbnail.RegisterCallbackOnClickThumbnail(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.UIPartsFixtureThumbnail.RegisterOnLongPress);

    B3:
        UnresolvedCall();
    }

    private void SetActiveLockCover(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetEnableFixtureListButtonTap(FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        if (x1 == 0) goto B10;
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (x0 != 0) goto B5;
        goto B10;

    B4:
        if (x0 == 0) goto B10;

    B5:
        UI.CustomButton.SetActive(/* … */);
        if (w21 == 0) goto B7;
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        goto B8;

    B7:

    B8:
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B10:
        UnresolvedCall();
    }

    private void SetEnableFixtureThumbnailTap(FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        if (x1 == 0) goto B8;
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LE) goto B6;

    B4:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsItemThumbnail.DisableTap);

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsItemThumbnail.EnableTap);

    B8:
        UnresolvedCall();
    }

    public void SetViewData(FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        UnresolvedCall();
        TailCall(Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCell.SetupView);
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;
        // tst x9, #0x7fffffff
        if (ArmCondition.EQ) goto B40;
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B39;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        if (x0 == 0) goto B39;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B39;
        UIPartsThumbnail.Show(/* … */);
        goto B13;

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UIPartsThumbnail.Hide(/* … */);

    B13:
        if (x21 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B18;

    B18:
        if (x20 == 0) goto B39;
        // cmp x8, #0
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCellCharacterIconView.Setup(/* … */);
        if (x20 == 0) goto B39;
        if (x8 == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B44;

    B25:

    B44:
        if (x0 == 0) goto B39;
        // cmp x8, #0
        CharacterArchive.CharacterArchivePageCellTag.SetTag(/* … */);
        if (x0 == 0) goto B39;
        CharacterArchive.CharacterArchivePageCellTag.Show(/* … */);
        if (x0 != 0) goto B32;
        goto B39;

    B46:
        if (x0 == 0) goto B39;
        CharacterArchive.CharacterArchivePageCellTag.Hide(/* … */);
        if (x0 == 0) goto B39;

    B32:
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B38;
        // cmp w8, #1
        if (x0 == 0) goto B39;

    B37:
        TailCall(Sekai.UI.CustomButton.SetActive);

    B38:
        if (x0 != 0) goto B37;

    B39:
        UnresolvedCall();

    B40:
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

    public void UpdateEnableContents(FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        if (x1 == 0) goto B8;
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LE) goto B14;

    B4:
        if (x0 == 0) goto B24;
        UIPartsItemThumbnail.DisableTap(/* … */);
        if (x8 == 0) goto B16;

    B6:
        // cmp w8, #1
        if (x0 != 0) goto B17;
        goto B24;

    B8:
        if (x0 == 0) goto B24;
        UIPartsItemThumbnail.DisableTap(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        if (x0 == 0) goto B24;
        UIPartsItemThumbnail.EnableTap(/* … */);
        if (x8 != 0) goto B6;

    B16:
        if (x0 == 0) goto B24;

    B17:
        UI.CustomButton.SetActive(/* … */);
        if (w22 == 0) goto B19;
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        goto B20;

    B19:

    B20:
        if (x21 == 0) goto B24;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.IsAlreadyRead;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public bool get_IsFinishedLoad()
    {
        return Result();
    }

    private void set_IsFinishedLoad(bool value)
    {
        return;
    }

}
