// Sekai.StampShopDetailDialog
namespace Sekai;

class StampShopDetailDialog
{
    public StampShopDetailDialog()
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
        if ((w8 & (1UL << 0)) != 0) goto B68;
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

    B68:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B27;
        if (x21 == 0) goto B28;
        // cmp w8, #1
        if (x20 == 0) goto B29;
        if (ArmCondition.LT) goto B10;

    B8:
        if (x8 == 0) goto B31;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B8;

    B10:
        if (x0 == 0) goto B32;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B33;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        // cmp w23, #1
        if (ArmCondition.LT) goto B77;

    B14:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B24;
        UserResourcePriceCell.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B19:
        if (x0 == 0) goto B25;
        UnresolvedCall();
        // cmp w23, w21
        if (ArmCondition.NE) goto B14;

    B77:
        return;

    B22:
        UnresolvedCall();
        goto B81;

    B23:
        UnresolvedCall();
        goto B81;

    B24:
        UnresolvedCall();
        goto B81;

    B25:
        UnresolvedCall();
        goto B81;

    B26:
        UnresolvedCall();
        goto B81;

    B27:
        UnresolvedCall();
        goto B81;

    B28:
        UnresolvedCall();
        goto B81;

    B29:
        if (ArmCondition.LT) goto B34;
        if (x8 != 0) goto B35;

    B31:
        UnresolvedCall();
        goto B81;

    B32:
        UnresolvedCall();
        goto B81;

    B33:
        UnresolvedCall();
        goto B81;

    B34:
        UnresolvedCall();
        goto B81;

    B35:
        UnresolvedCall();
        goto B81;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        CP.LogUtility.LogException(/* … */);
        goto B77;

    B80:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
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

    B2:
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UserShopRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<PostUserShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishedPostUserShopAPI(APICore<UserShopRequest, UserShopResponse> apiCore)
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

    public void Setup(StampShopCellViewData viewData, Texture texture)
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        StampShopDetailDialog.LoadItems(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

}
