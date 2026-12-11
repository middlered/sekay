// Sekai.Mysekai.MysekaiCanvasFixtureEditModeDialog
namespace Sekai.Mysekai;

class MysekaiCanvasFixtureEditModeDialog
{
    public MysekaiCanvasFixtureEditModeDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(CardThumbnailViewDataBase memberCard, int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B25;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B9:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        if (x24 == 0) goto B25;
        CallIndirect(x9);
        if (x23 == 0) goto B25;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveAttribute(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

}
