// Sekai.AreaShopDetailDialog
namespace Sekai;

class AreaShopDetailDialog
{
    public AreaShopDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ClearItems()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadItems()
    {
        if ((w8 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B68;
        if (x22 == 0) goto B69;
        // cmp w8, #1
        if (x20 == 0) goto B14;
        if (ArmCondition.LT) goto B44;
        goto B125;

    B8:

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B129;

    B125:
        if (x26 == 0) goto B59;
        if (x0 == 0) goto B60;
        _ = UserResource.ResourceType;
        if (w0 == 0) goto B8;
        UnresolvedCall();
        goto B9;

    B14:
        if (ArmCondition.LT) goto B66;

    B127:
        if (x24 == 0) goto B59;
        if (x0 == 0) goto B60;
        _ = UserResource.ResourceType;
        if (w0 != 0) goto B65;
        // cmp w21, w8
        if (ArmCondition.LT) goto B127;

    B129:
        if (x20 == 0) goto B66;
        if (x0 == 0) goto B45;

    B130:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B70;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        // cmp w24, #1
        if (ArmCondition.LT) goto B33;

    B26:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B64;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B61;
        UserResourcePriceCell.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B31:
        if (x0 == 0) goto B62;
        UnresolvedCall();
        // cmp w24, w22
        if (ArmCondition.NE) goto B26;

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B73;
        PaletteUtility.GetColorCode(/* … */);
        if (x21 == 0) goto B41;
        // cmp w23, w8
        if (ArmCondition.GE) goto B136;
        PaletteUtility.GetColorCode(/* … */);

    B136:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B75;
        CallIndirect(x9);
        goto B56;

    B41:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B44:
        if (x0 != 0) goto B130;

    B45:
        UnresolvedCall();
        goto B140;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B76;
        CallIndirect(x9);

    B56:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B74;
        CallIndirect(x9);

    B58:
        return;

    B59:
        UnresolvedCall();
        goto B140;

    B60:
        UnresolvedCall();
        goto B140;

    B61:
        UnresolvedCall();
        goto B140;

    B62:
        UnresolvedCall();
        goto B140;

    B63:
        UnresolvedCall();
        goto B140;

    B64:
        UnresolvedCall();
        goto B140;

    B65:
        UnresolvedCall();
        goto B140;

    B66:
        UnresolvedCall();
        goto B140;

    B67:
        UnresolvedCall();
        goto B140;

    B68:
        UnresolvedCall();
        goto B140;

    B69:
        UnresolvedCall();
        goto B140;

    B70:
        UnresolvedCall();
        goto B140;

    B71:
        UnresolvedCall();
        goto B140;

    B72:
        UnresolvedCall();
        goto B140;

    B73:
        UnresolvedCall();
        goto B140;

    B74:
        UnresolvedCall();
        goto B140;

    B75:
        UnresolvedCall();
        goto B140;

    B76:
        UnresolvedCall();
        goto B140;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;

    B137:
        // cmp w1, #1
        if (ArmCondition.NE) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B118;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        CP.LogUtility.LogException(/* … */);
        goto B58;

    B139:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        UnresolvedCall();

    B140:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
        _ = AreaShopCell.ViewData.IsUnlockableAreaItem;
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        // cmp w19, #0
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UserShopRequest>(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<PostUserShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        goto B12;

    B7:
        UnresolvedCall();
        CallConstructor<PutUserShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();

    B12:
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishedPostUserShopAPI(APICore<UserShopRequest, UserShopResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B9:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B12:
        if (x20 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x20 == 0) goto B16;
        AreaController.CreateAreaResponseData(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B16:
        UnresolvedCall();
    }

    private void OnFinishedPutUserShopAPI(APICore<UserShopRequest, UserShopResponse> apiCore)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(AreaShopCell.SaleType saleType, AreaShopCell.ViewData viewData, Texture texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        if (w20 != 0) goto B12;
        if (x0 == 0) goto B15;
        _ = AreaShopCell.ViewData.IsUnlockableAreaItem;
        if (x20 == 0) goto B15;
        // cmp w0, #0
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B15;
        goto B11;

    B8:
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B15;

    B11:
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        AreaShopDetailDialog.UpdateItemInfo(/* … */);
        AreaShopDetailDialog.LoadItems(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
    }

    private void UpdateItemInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        UITextUtility.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B38;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterAreaItemLevels(/* … */);
        AreaItemUtility.CombineAreaItemSentence(/* … */);
        UITextUtility.ChangeNonBreakingSpace(/* … */);
        if (x0 == 0) goto B38;
        System.String.Replace(/* … */);
        if (x20 == 0) goto B38;
        CallIndirect(x9);
        if (x0 == 0) goto B38;
        _ = AreaShopCell.ViewData.IsUnlockableAreaItem;
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B18;
        if (x0 == 0) goto B38;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B38;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B38;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B49:
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B25;
        goto B38;

    B18:
        if (x0 == 0) goto B38;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B38;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B38;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B38;

    B25:
        if (x8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B32;
        if (w8 != 0) goto B55;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x19 != 0) goto B36;
        goto B38;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B38;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B38;

    B36:
        CallIndirect(x9);

    B55:
        return;

    B38:
        UnresolvedCall();
    }

    public AreaShopCell.SaleType get_SaleType()
    {
        return Result();
    }

}
