// Sekai.Mysekai.MysekaiRefreshBirthdayPlantSubWindowDialog
namespace Sekai.Mysekai;

class MysekaiRefreshBirthdayPlantSubWindowDialog
{
    public MysekaiRefreshBirthdayPlantSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        SubWindowDialog.CloseProcess(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterBirthdayParty birthdayParty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B7:
        UnresolvedCall();
    }

}
