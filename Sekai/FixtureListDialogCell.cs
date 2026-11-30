// Sekai.FixtureListDialogCell
namespace Sekai;

class FixtureListDialogCell
{
    public FixtureListDialogCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(MasterMysekaiFixture masterMysekaiFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        if (x0 == 0) goto B12;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B12;
        UIPartsItemThumbnail.SetButtonSE(/* … */);
        if (x0 == 0) goto B12;
        UIPartsItemThumbnail.SetHashTagSE(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #5
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsItemThumbnail.DisableTap);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public Action<ChangeLiveCostumeColorCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<ChangeLiveCostumeColorCell> value)
    {
        TailCall(Unresolved);
    }

}
