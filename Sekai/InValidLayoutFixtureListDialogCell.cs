// Sekai.InValidLayoutFixtureListDialogCell
namespace Sekai;

class InValidLayoutFixtureListDialogCell
{
    public InValidLayoutFixtureListDialogCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        if (x0 == 0) goto B12;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x8 == 0) goto B9;
        if (x0 != 0) goto B10;
        goto B12;

    B9:
        if (x0 == 0) goto B12;

    B10:
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B12:
        UnresolvedCall();
    }

}
