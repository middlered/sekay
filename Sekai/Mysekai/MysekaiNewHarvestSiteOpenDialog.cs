// Sekai.Mysekai.MysekaiNewHarvestSiteOpenDialog
namespace Sekai.Mysekai;

class MysekaiNewHarvestSiteOpenDialog
{
    public MysekaiNewHarvestSiteOpenDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.DialogBase.Open);

    B4:
        UnresolvedCall();
    }

    public void Setup(MysekaiNewHarvestSiteOpenDialog.ViewData viewData)
    {
        if (x0 == 0) goto B3;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

}
