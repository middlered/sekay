// Sekai.VirtualShop.VirtualShopItemCell
namespace Sekai.VirtualShop;

class VirtualShopItemCell
{
    public VirtualShopItemCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeThumbnail(string assetBundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B4:
        UnresolvedCall();
        if (x0 != 0) goto B7;
        goto B18;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (w8 == 0) goto B16;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B10:
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B18;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B15:
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(VirtualShopItemCell.ViewData data, bool showsName = true)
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
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B133;
        if (x8 == 0) goto B133;
        if (x0 == 0) goto B133;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B133;
        if (w8 != 0) goto B136;
        UnresolvedCall();

    B136:
        AssetBundleNames.GetVirtualLiveBoothShopThumbnailName(/* … */);
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B133;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B133;
        UnresolvedCall();
        System.String.Format(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 != 0) goto B16;
        goto B17;

    B13:
        if (x0 == 0) goto B133;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B133;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B17;

    B16:
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;

    B17:
        UnresolvedCall();
        if (x0 != 0) goto B20;
        goto B133;

    B19:
        // cmp x9, x8
        UnresolvedCall();
        if (x0 == 0) goto B133;

    B20:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        // cmp x9, x8
        if (w8 == 0) goto B25;

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B140;

    B24:
        if (w8 != 0) goto B22;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B140;

    B26:
        if (x0 == 0) goto B133;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x23 == 0) goto B133;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B139;
        UnresolvedCall();

    B139:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B140:
        if (x23 == 0) goto B133;
        if ((w8 & (1UL << 0)) != 0) goto B142;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B149;
        if (x8 == 0) goto B133;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w9 != 0) goto B145;
        UnresolvedCall();

    B145:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B146;
        UnresolvedCall();

    B146:
        _ = System.DateTime.Month;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B133;
        if (w8 == 0) goto B134;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B134;
        UnresolvedCall();
        _ = System.DateTime.Day;
        System.Int32.ToString(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B134;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B134;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        System.Int32.ToString(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B134;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B134;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        System.Int32.ToString(/* … */);
        // cmp w8, #6
        if (ArmCondition.LS) goto B134;
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B133;
        if (x25 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B135;

    B51:
        if (w8 == 0) goto B134;
        UnresolvedCall();
        if (x23 == 0) goto B133;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B133;
        UI.CustomTextMesh.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B186;
        goto B187;

    B149:
        if (x0 == 0) goto B133;
        UI.CustomTextMesh.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B187;

    B186:
        UnresolvedCall();

    B187:
        if (x23 == 0) goto B133;
        if ((w8 & (1UL << 0)) != 0) goto B190;
        UnresolvedCall();

    B190:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B156;
        if (x0 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 == 0) goto B133;
        if ((w8 & (1UL << 0)) != 0) goto B154;
        UnresolvedCall();

    B154:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B170;
        if (x8 == 0) goto B133;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B168;

    B156:
        if (x0 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x25 == 0) goto B133;
        if ((w8 & (1UL << 0)) != 0) goto B161;
        UnresolvedCall();

    B161:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B164;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B133;
        UI.CustomTextMesh.SetText(/* … */);

    B164:
        if ((w8 & (1UL << 0)) != 0) goto B166;
        UnresolvedCall();

    B166:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B170;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B168:
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B133;
        UI.CustomTextMesh.SetText(/* … */);

    B170:
        if (x23 == 0) goto B133;
        if ((w8 & (1UL << 0)) != 0) goto B173;
        UnresolvedCall();

    B173:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B69;
        if (x8 == 0) goto B133;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x8 == 0) goto B133;
        // cmp w24, #1
        if (ArmCondition.LT) goto B102;
        if (x22 == 0) goto B133;
        if ((w8 & (1UL << 0)) != 0) goto B194;
        UnresolvedCall();

    B194:
        if (x8 == 0) goto B133;
        System.String.op_Equality(/* … */);
        if (x0 != 0) goto B103;
        goto B133;

    B69:
        if (x0 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B133;
        goto B113;

    B102:
        if (x0 == 0) goto B133;

    B103:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B133;
        _ = UnityEngine.GameObject.activeSelf;
        if (x22 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B133;
        if (x0 == 0) goto B108;
        UnresolvedCall();
        if (x0 == 0) goto B135;

    B108:
        if (w8 == 0) goto B134;
        UnresolvedCall();
        if (x22 == 0) goto B133;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B133;
        _ = UnityEngine.GameObject.activeSelf;
        if (x22 == 0) goto B133;

    B113:
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B133;
        if (w20 == 0) goto B120;
        if (x8 == 0) goto B133;
        VirtualShopUtility.GetItemName(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B133;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B133;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B133;
        goto B132;

    B120:
        if (x0 == 0) goto B133;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B125;
        // cmp x9, x8
        if (w8 == 0) goto B126;

    B123:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B127;
        goto B129;

    B125:
        if (w8 != 0) goto B123;

    B126:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B129;

    B127:
        if (x20 == 0) goto B133;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B129:
        if (x0 == 0) goto B133;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B133;

    B132:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();

    B135:
        UnresolvedCall();
        UnresolvedCall();
    }

    public VirtualShopItemCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsSoldOut()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public UIPartsItemThumbnail get_ItemThumbnail()
    {
        return Result();
    }

    public Action<VirtualShopItemCell> get_OnClick()
    {
        return Result();
    }

    public void set_IsSoldOut(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void set_ItemThumbnail(UIPartsItemThumbnail value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action<VirtualShopItemCell> value)
    {
        TailCall(Unresolved);
    }

}
