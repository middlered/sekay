// Sekai.CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog
namespace Sekai;

class CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog
{
    public CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog.ViewData viewData)
    {
        UnresolvedCall();
        TailCall(Sekai.CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog.SetupView);
    }

    private void SetupFixtureThumbnail()
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.UIPartsFixtureThumbnail.RegisterOnLongPress(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsItemThumbnail.ShowInnerText);

    B8:
        UnresolvedCall();
    }

    private void SetupShowsFixtureListButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B15;
        UIPartsItemThumbnail.DisableTap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
        if (x8 == 0) goto B15;
        // cmp w8, #5
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B15;
        UIPartsItemThumbnail.DisableTap(/* … */);
        goto B13;

    B11:
        if (x0 == 0) goto B15;
        UIPartsItemThumbnail.EnableTap(/* … */);

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B15:
        UnresolvedCall();
    }

    private void SetupView()
    {
        CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog.SetupFixtureThumbnail(/* … */);
        CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog.SetupShowsFixtureListButton(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    private void ShowsFixtureList()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.FixtureListDialog.ShowFixtureListDialog);

    B5:
        UnresolvedCall();
    }

}
