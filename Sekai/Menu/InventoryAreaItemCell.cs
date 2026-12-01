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
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void Setup(InventoryAreaItemCell.ViewData viewData, Action<int> onClickAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B55;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B55:
        if (x21 == 0) goto B78;
        if (x20 == 0) goto B78;
        UnresolvedCall();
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
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x23 == 0) goto B48;
        UIPartsIcon.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B48;
        if (x0 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B62:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x22 == 0) goto B48;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B89;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        UI.AreaItemEffectSwitchGroup.SetActive(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        CardUtility.GetAreaItemRate(/* … */);
        CardUtility.GetAreaItemRate(/* … */);
        if (x19 == 0) goto B48;
        UI.AreaItemEffectSwitchGroup.Setup(/* … */);
        goto B101;

    B78:
        if (x8 == 0) goto B86;
        if ((w8 & (1UL << 0)) == 0) goto B87;

    B80:
        if (w8 == 0) goto B88;

    B81:
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        TailCall(CP.LogUtility.LogError);

    B86:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B80;

    B87:
        UnresolvedCall();
        if (w8 != 0) goto B81;

    B88:
        UnresolvedCall();
        goto B81;

    B89:
        if (x0 == 0) goto B48;
        UI.AreaItemEffectSwitchGroup.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        CardUtility.GetAreaItemRate(/* … */);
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
        System.String.op_Inequality(/* … */);
        if (w23 != 0) goto B19;
        if ((w21 & (1UL << 0)) != 0) goto B19;
        System.String.op_Equality(/* … */);
        System.String.op_Equality(/* … */);

    B19:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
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
        if (w21 == 0) goto B99;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        goto B44;

    B99:
        if ((w22 & (1UL << 0)) == 0) goto B46;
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

    B101:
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
