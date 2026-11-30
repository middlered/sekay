// Sekai.Mysekai.MysekaiSecretShopHasBlueprintConfirmDialog
namespace Sekai.Mysekai;

class MysekaiSecretShopHasBlueprintConfirmDialog
{
    public MysekaiSecretShopHasBlueprintConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void RefreshView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.UIPartsBlueprintThumbnail.Setup(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMysekaiItem(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsItemThumbnail.Setup);

    B9:
        UnresolvedCall();
    }

    public void Setup(SecretShopHasBlueprintConfirmViewModel viewModel)
    {
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSecretShopHasBlueprintConfirmDialog.RefreshView);
    }

}
