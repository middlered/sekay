// Sekai.GachaSelectCellThumbnail
namespace Sekai;

class GachaSelectCellThumbnail
{
    public GachaSelectCellThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B11:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public void DisableThumbnailButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;

    B9:
        return;

    B10:
        TailCall(Sekai.UIPartsCardThumbnail.DisableButton);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetCardTypeSymbol(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCardSupply(/* … */);
        if (x0 == 0) goto B16;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B20;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B20;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B20;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B12;

    B20:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CardUtility.GetOrDefaultCardSupplyLabelResource(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B12:
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B14:
        if (x0 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void SetObtainedSymbol(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetSelectedSymbol(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B13:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void SetThumbnailCover(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetTypeBoard(GachaDetailWishType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        // cmp w19, #4
        if (ArmCondition.NE) goto B12;
        goto B7;

    B12:

    B7:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        if (x0 == 0) goto B11;
        // cmp w19, #4
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public void Setup(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        GachaSelectCellThumbnail.Clear(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        // cmp w11, w10
        if (ArmCondition.LO) goto B14;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B14:
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        TailCall(Sekai.GachaSelectCellThumbnail.SetCardTypeSymbol);

    B15:
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
