// Sekai.AreaShopCell
namespace Sekai;

class AreaShopCell
{
    public AreaShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B9:
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (x10 == 0) goto B26;
        if (x20 == 0) goto B26;
        TailCall(Sekai.AreaShopLockDialog.Setup);

    B14:
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        // cmp w9, #2
        if (ArmCondition.LT) goto B30;

    B30:
        // cmp x8, #0
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B26;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        TailCall(Sekai.AreaShopDetailDialog.Setup);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void OnClickDetailOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        goto B6;

    B5:

    B6:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B7:
        return;
    }

    public void Setup(AreaShopCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B132;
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

    B132:
        UnresolvedCall();
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B129;
        CallIndirect(x9);
        if (x8 == 0) goto B129;
        if (w9 != 0) goto B135;
        UnresolvedCall();

    B135:
        CardUtility.GetAreaItemRate(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B129;
        CallIndirect(x9);
        if (x0 == 0) goto B129;
        CallIndirect(x9);
        if (x21 == 0) goto B129;
        CallIndirect(x9);
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UI.AreaItemEffectSwitchGroup.SetActive(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        // cmp w21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B30;
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B129;
        UIPartsCharacterSmallIcon.set_CharacterId(/* … */);
        goto B83;

    B30:
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B42;
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x0 == 0) goto B129;
        goto B75;

    B42:
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B142;
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if (x0 == 0) goto B129;
        goto B82;

    B142:
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B151;
        if (x0 == 0) goto B129;
        UI.AreaItemEffectSwitchGroup.SetActive(/* … */);
        if (x8 == 0) goto B129;
        if (w9 != 0) goto B148;
        UnresolvedCall();

    B148:
        CardUtility.GetAreaItemRate(/* … */);
        if (x8 == 0) goto B129;
        CardUtility.GetAreaItemRate(/* … */);
        if (x21 == 0) goto B129;
        UI.AreaItemEffectSwitchGroup.Setup(/* … */);
        goto B83;

    B54:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x0 == 0) goto B129;
        goto B75;

    B57:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if (x0 == 0) goto B129;
        goto B75;

    B63:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if (x0 == 0) goto B129;
        goto B82;

    B151:
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B83;

    B66:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if (x0 == 0) goto B129;
        goto B75;

    B69:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B136;
        if (x0 == 0) goto B129;
        goto B82;

    B72:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if (x0 == 0) goto B129;

    B75:
        AtlasImage.set_SpriteName(/* … */);
        goto B83;

    B136:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B76;
        if (x0 == 0) goto B129;
        goto B82;

    B76:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if (x0 == 0) goto B129;
        goto B82;

    B79:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if (x0 == 0) goto B129;

    B82:
        UnitLogoLoader.Load(/* … */);

    B83:
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B104;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B129;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #2
        if (ArmCondition.LT) goto B123;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B129;
        CallIndirect(x9);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        System.Int32.ToString(/* … */);
        if (x21 != 0) goto B122;
        goto B129;

    B104:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B110;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B123;

    B110:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B123;
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B129;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B129;

    B122:
        CallIndirect(x9);

    B123:
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        AssetBundleNames.GetAreaitemThumbnailName(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        if (x19 == 0) goto B129;
        UI.UITextureLoader.Load(/* … */);
        return;

    B129:
        UnresolvedCall();
    }

    public AreaShopCell.ViewData get_Data()
    {
        return Result();
    }

    public Texture get_ImageTexture()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSoldOut()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public AreaShopCell.SaleType get_ItemSaleType()
    {
        return Result();
    }

    public MasterAreaItem get_Master()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action<AreaShopCell> get_OnPurchase()
    {
        return Result();
    }

    public Action<AreaShopCell> get_OnUpgrade()
    {
        return Result();
    }

    private void set_ItemSaleType(AreaShopCell.SaleType value)
    {
        return;
    }

    public void set_OnPurchase(Action<AreaShopCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpgrade(Action<AreaShopCell> value)
    {
        TailCall(Unresolved);
    }

}
