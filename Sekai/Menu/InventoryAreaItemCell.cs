// Sekai.Menu.InventoryAreaItemCell
namespace Sekai.Menu;

class InventoryAreaItemCell
{
    public InventoryAreaItemCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Initialize()
    {
        return;
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void Setup(MasterAreaItemLevel data, Action<int> onClickAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterAreaItem(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        // cmp w8, #0x14
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (x0 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x22 == 0) goto B48;
        UIPartsIcon.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B48;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B14:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x21 == 0) goto B48;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CardUtility.GetAreaItemRate(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B48;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B21:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x21 == 0) goto B48;
        UI.CustomTextMesh.SetWordingText(/* … */);
        System.String.op_Inequality(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        // cmp w23, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        // cmp w23, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w23 == 0) goto B32;
        if (x0 == 0) goto B48;
        UIPartsCharacterIcon.set_CharacterId(/* … */);
        goto B46;

    B32:
        if (w21 == 0) goto B35;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        goto B44;

    B35:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x22 == 0) goto B48;
        UnitLogoLoader.Load(/* … */);
        goto B46;

    B37:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        goto B44;

    B39:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        goto B44;

    B41:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B43:
        System.String.op_Equality(/* … */);
        // cmp w0, #0

    B44:
        if (x22 == 0) goto B48;
        AtlasImage.set_SpriteName(/* … */);

    B46:
        if (x19 == 0) goto B48;
        // cmp w23, #0
        // cmp w8, #0
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

}
