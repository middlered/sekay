// Sekai.GachaItemExchangeCell
namespace Sekai;

class GachaItemExchangeCell
{
    public GachaItemExchangeCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(GachaItemExchangeCell.ViewData data)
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

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B43;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B43;
        if (x8 == 0) goto B93;
        if (w9 == 0) goto B103;
        if (w9 == 0) goto B136;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B17;

    B136:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (x0 == 0) goto B93;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B139;
        UnresolvedCall();

    B139:
        UnityEngine.Object.Destroy(/* … */);

    B17:
        if (x27 == 0) goto B93;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B140;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B92;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        if (x8 != 0) goto B28;
        goto B93;

    B140:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B143;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x8 != 0) goto B28;
        goto B93;

    B143:

    B27:
        if (x8 == 0) goto B93;

    B28:
        if (w8 == 0) goto B31;
        // cmp w8, #0
        if (x0 != 0) goto B32;
        goto B93;

    B31:
        if (x0 == 0) goto B93;

    B32:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B93;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B39;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B93;
        CallIndirect(x9);

    B39:
        if (x0 == 0) goto B93;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B93;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B93;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B43;
        // cmp w11, w10
        if (ArmCondition.LO) goto B43;
        // cmp x9, x8
        if (ArmCondition.NE) goto B43;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);

    B43:
        if (x8 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B95;
        MasterDataManager.GetMasterGachaCeilExchangeSummary(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B96;
        if (x0 == 0) goto B97;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x21 == 0) goto B98;
        if (x22 == 0) goto B99;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B100;
        if (x8 == 0) goto B101;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B102;
        CallIndirect(x9);
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x8 == 0) goto B104;
        if (x0 == 0) goto B105;
        // cmp w8, #2
        // cmp w8, #1
        UIPartsThumbnail.SetLabelType(/* … */);

    B61:
        if (x22 == 0) goto B93;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B144;
        UnresolvedCall();

    B144:
        // cmp w8, #1
        if (ArmCondition.NE) goto B66;
        _ = GachaItemExchangeCell.ViewData.Costume3DList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;

    B66:
        if (x21 != 0) goto B69;
        goto B93;

    B68:
        _ = GachaItemExchangeCell.ViewData.HasCostume;
        if (x21 == 0) goto B93;

    B69:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B82;
        if (x0 != 0) goto B84;
        goto B93;

    B82:
        if (x8 == 0) goto B93;
        // cmp w8, #0
        if (x0 == 0) goto B93;

    B84:
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B87;

    B85:
        if (x0 == 0) goto B93;
        UI.UIPartsIconInfoView.Hide(/* … */);
        goto B91;

    B87:
        if (x8 == 0) goto B93;
        if (w8 == 0) goto B85;
        if (x0 == 0) goto B93;
        UI.UIPartsIconInfoView.Show(/* … */);

    B91:
        return;

    B92:
        if (x8 != 0) goto B28;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        goto B132;

    B95:
        UnresolvedCall();
        goto B132;

    B96:
        UnresolvedCall();
        goto B132;

    B97:
        UnresolvedCall();
        goto B132;

    B98:
        UnresolvedCall();
        goto B132;

    B99:
        UnresolvedCall();
        goto B132;

    B100:
        UnresolvedCall();
        goto B132;

    B101:
        UnresolvedCall();
        goto B132;

    B102:
        UnresolvedCall();
        goto B132;

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        goto B132;

    B105:
        UnresolvedCall();
        goto B132;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B133;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B131;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B93;
        CallIndirect(x9);
        if (x22 != 0) goto B62;
        goto B93;

    B131:
        UnresolvedCall();
        UnresolvedCall();

    B132:
        UnresolvedCall();

    B133:
        UnresolvedCall();
        UnresolvedCall();
    }

    public GachaItemExchangeCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<GachaItemExchangeCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<GachaItemExchangeCell> value)
    {
        TailCall(Unresolved);
    }

}
