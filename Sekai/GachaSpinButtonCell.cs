// Sekai.GachaSpinButtonCell
namespace Sekai;

class GachaSpinButtonCell
{
    public GachaSpinButtonCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UIPartsCommonButton.DisplayTypeEnum GetButtonDisplayType()
    {
        if (x0 == 0) goto B5;
        if (w8 != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #7
        return Result();

    B5:
        UnresolvedCall();
    }

    private CustomTextMesh GetCostPaidText(bool isCostPaid)
    {
        // cmp w1, #0
        return Result();
    }

    private string GetCostValueText(MasterGachaBehavior masterGachaBehavior)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.WordingManager.Get);

    B10:
        UnresolvedCall();
    }

    private Vector2 GetSpinCountTextPosition(bool isLimitedTextEmpty)
    {
        // cmp w1, #0
        return Result();
    }

    public void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void SetUp(MasterGachaBehavior behavior)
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

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        _ = UserDataManager.UserColorfulPassV2;
        if (x8 == 0) goto B196;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x24 == 0) goto B196;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;
        goto B15;

    B9:
        if (x0 == 0) goto B196;
        _ = MasterGachaBehavior.CostResourceType;
        if (x8 == 0) goto B196;
        if (x24 == 0) goto B196;
        UI.ResourceIconLoader.Load(/* … */);
        if (x0 == 0) goto B196;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;

    B15:
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B196;
        UnresolvedCall();
        if (x25 == 0) goto B196;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B198;

    B19:
        if (w8 == 0) goto B197;
        UnresolvedCall();
        if (x24 == 0) goto B196;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B196;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B33;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B26:
        if (x0 == 0) goto B196;
        if (w8 != 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        goto B31;

    B30:
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #7

    B31:
        if (x24 == 0) goto B196;
        UI.UIPartsCommonButton.SetImage(/* … */);

    B33:
        if (x0 == 0) goto B196;
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #7
        GachaSpinButtonCell.GetCostValueText(/* … */);
        if (x24 == 0) goto B196;
        CallIndirect(x9);
        if (x24 == 0) goto B196;
        if ((w8 & (1UL << 0)) != 0) goto B201;
        UnresolvedCall();

    B201:
        UnresolvedCall();
        if (x0 == 0) goto B196;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;
        _ = MasterGachaBehavior.CostResourceType;
        if (x24 == 0) goto B196;
        // cmp w0, #7
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B196;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B196;
        _ = MasterGachaBehavior.CostResourceType;
        if (x24 == 0) goto B196;
        // cmp w0, #7
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B196;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B196;
        _ = MasterGachaBehavior.CostResourceType;
        if (x24 == 0) goto B196;
        // cmp w0, #7
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B196;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B196;
        if (x0 == 0) goto B196;
        UserDataManager.GetGacha(/* … */);
        if (x0 == 0) goto B196;
        CallIndirect(x9);
        if (x0 == 0) goto B196;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B196;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B196;
        // cmp w8, #2
        if (ArmCondition.GT) goto B210;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B213;
        // cmp w8, #2
        if (ArmCondition.NE) goto B80;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B196;
        if (x0 == 0) goto B196;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B196;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B104;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        goto B119;

    B210:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B82;
        // cmp w8, #3
        if (ArmCondition.NE) goto B80;
        GachaUtility.IsDailyFreeSpinGacha(/* … */);
        if (w0 == 0) goto B96;
        GachaUtility.CanExecuteColorfulPassDailyFreeSpinGacha(/* … */);
        if (w0 == 0) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B196;
        if (x0 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B198;

    B75:
        if (w8 == 0) goto B197;
        UnresolvedCall();
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B196;
        CallIndirect(x9);

    B80:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;
        goto B124;

    B213:
        if (w8 != 0) goto B215;
        UnresolvedCall();

    B215:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B196;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B196;
        UIPartsBalloon.set_Enable(/* … */);
        goto B121;

    B82:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B94;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B94;
        if (x0 == 0) goto B196;
        CallIndirect(x9);
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B196;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B196;
        UIPartsBalloon.set_Enable(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B196;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        GachaUtility.CanExecuteColorfulPassGacha(/* … */);
        goto B122;

    B94:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;
        goto B124;

    B96:
        if (x22 == 0) goto B108;
        _ = UserColorfulPass.HasColorfulPass;
        if (w0 == 0) goto B108;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        MasterDataManager.GetMasterColorfulPass(/* … */);
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B196;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B196;
        CallIndirect(x9);
        GachaUtility.CanExecute(/* … */);
        goto B122;

    B104:
        // cmp w8, #1
        if (ArmCondition.LT) goto B121;
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        goto B119;

    B108:
        if (x23 == 0) goto B116;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B116;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B196;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (w8 != 0) goto B113;
        UnresolvedCall();

    B113:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B196;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B196;
        CallIndirect(x9);
        GachaUtility.CanExecute(/* … */);
        GachaSpinButtonCell.set_Enable(/* … */);
        goto B125;

    B116:
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:

    B119:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B196;
        CallIndirect(x9);

    B121:
        GachaUtility.CanExecute(/* … */);

    B122:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B196;

    B124:
        UnityEngine.GameObject.SetActive(/* … */);

    B125:
        if (x8 == 0) goto B196;
        // cmp w8, #2
        if (ArmCondition.LO) goto B191;
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B153;
        if (x0 == 0) goto B196;
        CallIndirect(x9);
        if (x0 == 0) goto B196;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B196;
        _ = UnityEngine.Behaviour.enabled;
        if ((w0 & (1UL << 0)) != 0) goto B137;
        if (x0 == 0) goto B196;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B135;
        UnresolvedCall();

    B135:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B196;
        UIPartsBalloon.set_MessageText(/* … */);

    B137:
        // cmp w8, #1
        if (x20 == 0) goto B196;
        // cmp w8, w9
        if (ArmCondition.GE) goto B156;
        if (x0 == 0) goto B196;
        UIPartsBalloon.set_Enable(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B196;
        if (x0 == 0) goto B143;
        UnresolvedCall();
        if (x0 == 0) goto B198;

    B143:
        if (w8 == 0) goto B197;
        UnresolvedCall();
        if (x22 == 0) goto B196;
        UI.CustomTextMesh.SetWordingText(/* … */);
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 == 0) goto B196;

    B147:
        if (x8 == 0) goto B196;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B162;
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B162;
        // cmp w8, w9
        if (ArmCondition.GE) goto B162;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 != 0) goto B147;
        goto B196;

    B153:
        GachaUtility.TryGetExecuteLimitText(/* … */);
        if (w0 == 0) goto B180;
        if (x0 == 0) goto B196;
        goto B179;

    B156:
        GachaUtility.ExistExecuteLimit(/* … */);
        if (w0 == 0) goto B161;
        if (w8 != 0) goto B221;
        UnresolvedCall();

    B221:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B196;
        CallIndirect(x9);

    B161:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        goto B181;

    B162:
        if (x0 == 0) goto B196;
        // cmp w8, w9
        if (ArmCondition.NE) goto B166;
        if ((w9 & (1UL << 0)) != 0) goto B170;
        UnresolvedCall();
        goto B171;

    B166:
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #7
        if ((w8 & (1UL << 0)) != 0) goto B223;
        UnresolvedCall();

    B223:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B176;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B177;

    B170:

    B171:
        if ((w9 & (1UL << 0)) != 0) goto B173;
        UnresolvedCall();

    B173:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B196;
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #7
        // cmp w8, #1
        System.Int32.ToString(/* … */);
        if (x21 != 0) goto B178;
        goto B196;

    B176:

    B177:
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        if (x21 == 0) goto B196;

    B178:

    B179:
        CallIndirect(x9);

    B180:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B196;

    B181:
        if (x0 == 0) goto B196;
        MasterDataManager.GetMasterGacha(/* … */);
        GachaUtility.TryGetPriorityPaidJewelGachaBehavior(/* … */);
        if (w0 == 0) goto B191;
        GachaSpinButtonCell.SetupCostIcon(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B196;
        UnresolvedCall();
        if (x21 == 0) goto B196;
        if (x0 == 0) goto B187;
        UnresolvedCall();
        if (x0 == 0) goto B198;

    B187:
        if (w8 == 0) goto B197;
        UnresolvedCall();
        if (x20 == 0) goto B196;
        UI.CustomTextMesh.SetWordingText(/* … */);
        GachaSpinButtonCell.GetCostValueText(/* … */);
        if (x20 == 0) goto B196;
        CallIndirect(x9);

    B191:
        if (x0 == 0) goto B196;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B196;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B196;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B196;
        // cmp w20, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B196:
        UnresolvedCall();

    B197:
        UnresolvedCall();

    B198:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCostIcon(MasterGachaBehavior behavior)
    {
        if (x1 == 0) goto B9;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x21 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        _ = MasterGachaBehavior.CostResourceType;
        if (x21 == 0) goto B9;
        UI.ResourceIconLoader.Load(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private bool get_IsPaidJewel()
    {
        if (x0 == 0) goto B2;
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #7
        return Result();

    B2:
        UnresolvedCall();
    }

    private void set_Enable(bool value)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
