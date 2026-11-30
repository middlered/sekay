// Sekai.ThanksCommunityReportSubWindowDialog
namespace Sekai;

class ThanksCommunityReportSubWindowDialog
{
    public ThanksCommunityReportSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void SetUp()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailCall(Sekai.UI.UITextureLoader.Load);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
