// Sekai.Mysekai.MysekaiGateSkinReleaseDialog
namespace Sekai.Mysekai;

class MysekaiGateSkinReleaseDialog
{
    public MysekaiGateSkinReleaseDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        UI.UITextureLoader.Unload(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);

    B2:
        UnresolvedCall();
    }

    public void Setup(MysekaiGateSkinModel gateSkinModel)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiGateLargeThumbnailName(/* … */);
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B10;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        UnresolvedCall();
    }

    private void ShowBalloon(string skinName)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B2:
        UnresolvedCall();
    }

}
