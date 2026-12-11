// Sekai.RecollectionGachaSelectCellThumbnail
namespace Sekai;

class RecollectionGachaSelectCellThumbnail
{
    public RecollectionGachaSelectCellThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActiveObtainedLabel(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetActiveSelectedLabel(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetActiveThumbnailCover(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetCardTypeSymbol(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCardSupply(/* … */);
        if (w9 == 0) goto B19;
        CardUtility.GetOrDefaultCardSupplyLabelResource(/* … */);
        if (w8 == 0) goto B11;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return;

    B19:
        UnresolvedCall();
        CardUtility.GetOrDefaultCardSupplyLabelResource(/* … */);
        if (w8 != 0) goto B9;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        if (x0 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    public void SetSelecting(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x0 == 0) goto B12;
        UIPartsCardThumbnail.set_Interactable(/* … */);
        RecollectionGachaSelectCellThumbnail.SetCardTypeSymbol(/* … */);
        if (x0 == 0) goto B12;
        UIPartsCardThumbnail.set_IsCheck(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    public void Setup(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterCard(/* … */);
        TailCall(Sekai.RecollectionGachaSelectCellThumbnail.Setup);

    B5:
        UnresolvedCall();
    }

}
