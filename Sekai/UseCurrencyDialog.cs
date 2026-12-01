// Sekai.UseCurrencyDialog
namespace Sekai;

class UseCurrencyDialog
{
    public UseCurrencyDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected MasterGachaBehavior GetExecuteGachaBehavior(bool usePaidJewel)
    {
        if (w1 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        return Result();
    }

    public virtual void OnClickCheckBox(bool useJewel)
    {
        if (w1 == 0) goto B2;
        if (x1 != 0) goto B3;

    B2:

    B3:
        UseCurrencyDialog.SetupText(/* … */);
        return;
    }

    protected override void OnClickOK()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B13;
        // cmp w10, w9
        if (ArmCondition.EQ) goto B19;
        if (x19 != 0) goto B6;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (x9 == 0) goto B13;
        if (x19 == 0) goto B13;
        ApplicationLocalSettings.SetPriorityPaidJewelGacha(/* … */);
        if (x0 != 0) goto B10;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();

    B10:
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B19:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B20:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B13:
        UnresolvedCall();
    }

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    protected virtual void OnSetup(MasterGacha masterGacha, MasterGachaBehavior masterBehavior)
    {
        return;
    }

    protected virtual void SetBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B18;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;
        GachaUtility.GetBeginnerGachaEndTime(/* … */);

    B6:
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B18;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B18;
        UIPartsBalloon.set_MessageText(/* … */);

    B24:
        return;

    B18:
        UnresolvedCall();
    }

    public void Setup(MasterGacha masterGacha, MasterGachaBehavior masterBehavior)
    {
        // Generated implementations: 3, 116 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B91;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        if (x1 != 0) goto B94;
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B94:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        _ = ChargedCurrency.Total;
        UnresolvedCall();
        if (w8 == 0) goto B97;
        if (x24 != 0) goto B100;
        goto B98;

    B97:
        UnresolvedCall();
        if (x24 != 0) goto B100;

    B98:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B100:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B91;
        MasterGachaBehavior.IsExecutable(/* … */);
        if (w0 == 0) goto B33;
        _ = MasterGacha.ExistAnyGachaBonus;
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B104;
        if ((w8 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B62;
        if ((w9 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();
        goto B108;

    B33:

    B104:
        UseCurrencyDialog.SetupPaidOption(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x8 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x1 != 0) goto B39;

    B38:

    B39:
        UseCurrencyDialog.SetupText(/* … */);
        GachaUtility.ShouldShowRemainSpinCountView(/* … */);
        if (w0 == 0) goto B48;
        GachaUtility.ExistExecuteLimit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B48;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 == 0) goto B91;

    B44:
        if (x22 == 0) goto B91;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B52;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 != 0) goto B44;
        goto B91;

    B48:
        if (x0 == 0) goto B91;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B91;

    B50:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B91;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B52:
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B57;
        if (x0 == 0) goto B91;
        CallIndirect(x9);
        if (x0 == 0) goto B91;
        // cmp w9, w8
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B50;
        goto B91;

    B62:
        goto B66;

    B57:
        if (x8 == 0) goto B84;
        if ((w8 & (1UL << 0)) != 0) goto B85;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B86;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B87;
        goto B88;

    B107:

    B108:
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B70;
        goto B71;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B71;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        // cmp w26, w22
        if (ArmCondition.LT) goto B104;
        if ((w9 & (1UL << 0)) == 0) goto B104;
        if (x8 == 0) goto B91;
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        goto B79;

    B78:

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        // cmp w28, w22
        goto B104;

    B84:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B85:
        if (w8 == 0) goto B60;

    B86:
        if ((w8 & (1UL << 0)) != 0) goto B88;

    B87:
        UnresolvedCall();

    B88:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B50;

    B91:
        UnresolvedCall();
    }

    private void SetupExecutable(int cost, int current, string resourceName, ResourceType resourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, w23
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        // cmp w20, #0xf
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B23;
        TailCall(UnityEngine.Transform.set_localPosition);

    B16:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        UI.UIPartsCommonButton.SetImage(/* … */);
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.SetWordingKey(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private void SetupPaidOption(int masterGachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 != 0) goto B20;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B15;

    B20:
        ApplicationLocalSettings.IsPriorityPaidJewelGacha(/* … */);
        if (x21 == 0) goto B15;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.RectOffset.set_top);

    B12:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.RectOffset.set_top);

    B15:
        UnresolvedCall();
    }

    protected void SetupText(MasterGachaBehavior masterBehavor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        GachaUtility.ExistSpinLimit(/* … */);
        if (w0 == 0) goto B31;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B31;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 == 0) goto B16;

    B12:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B17;
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.GE) goto B17;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 != 0) goto B12;

    B16:
        UnresolvedCall();

    B17:
        // cmp w8, w9
        if (ArmCondition.NE) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        goto B30;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:

    B31:
        _ = MasterGachaBehavior.CostResourceType;
        GachaUtility.GetHaveGachaResourceQuantity(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        GachaUtility.GetResourceIconName(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #6
        if (ArmCondition.EQ) goto B46;
        // cmp w0, #0xf
        if (ArmCondition.EQ) goto B45;
        // cmp w0, #7
        if (ArmCondition.NE) goto B44;
        UseCurrencyDialog.SetupTextCasePaidJewel(/* … */);

    B44:
        return;

    B45:
        UseCurrencyDialog.SetupTextCaseTicket(/* … */);
        return;

    B46:
        UseCurrencyDialog.SetupTextCaseJewel(/* … */);
        return;
    }

    private void SetupTextCaseJewel(MasterGachaBehavior masterBehavor, string iconSpriteName, int currentCurrency, int useCurrency, Nullable<int> remainSpinCount)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x22 == 0) goto B33;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        System.Math.Min(/* … */);
        goto B39;

    B12:
        if (x22 == 0) goto B33;

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B19:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B22:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B25:
        // cmp w8, #2
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B30:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        Common2ButtonDialog.SetWordingText(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x24 == 0) goto B33;
        UIPartsUseResourceAmount.Setup(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        UseCurrencyDialog.SetupExecutable(/* … */);
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupTextCasePaidJewel(MasterGachaBehavior masterBehavor, string iconSpriteName, int currentCurrency, int useCurrency, Nullable<int> remainSpinCount)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x22 == 0) goto B33;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        System.Math.Min(/* … */);
        goto B39;

    B12:
        if (x22 == 0) goto B33;

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B19:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B22:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B25:
        // cmp w8, #2
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B30:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        Common2ButtonDialog.SetWordingText(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x24 == 0) goto B33;
        UIPartsUseResourceAmount.Setup(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        UseCurrencyDialog.SetupExecutable(/* … */);
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupTextCaseTicket(MasterGachaBehavior masterBehavor, int currentCurrency, int useCurrency)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetGachaTicket(/* … */);
        if (x0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x23 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B11:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B17:
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B22:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        Common2ButtonDialog.SetWordingText(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x24 == 0) goto B25;
        UIPartsUseResourceAmount.Setup(/* … */);
        _ = MasterGachaBehavior.CostResourceType;
        UseCurrencyDialog.SetupExecutable(/* … */);
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MasterGachaBehavior get_CurrentGachaBehavor()
    {
        if (x0 == 0) goto B8;
        if (x9 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool get_IsEnoughCost()
    {
        return Result();
    }

    public bool get_IsExecutable()
    {
        return Result();
    }

    public bool get_IsPriorityPaidJewelGacha()
    {
        return Result();
    }

    protected ApplicationLocalSettings get_LocalSettings()
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void set_IsEnoughCost(bool value)
    {
        return;
    }

    protected void set_IsExecutable(bool value)
    {
        return;
    }

    private void set_IsPriorityPaidJewelGacha(bool value)
    {
        return;
    }

}
