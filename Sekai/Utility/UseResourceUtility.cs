// Sekai.Utility.UseResourceUtility
namespace Sekai.Utility;

class UseResourceUtility
{
    public static string GetCostResourceName(ResourceType costResourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w19, #1
        TailCall(Sekai.WordingManager.Get);
    }

    public static UseCurrencyDialog ShowDialog(MasterGacha master, MasterGachaBehavior behavior, Action<bool, bool, MasterGachaBehavior> onClickOk)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.Object.set_name(/* … */);
        UseCurrencyDialog.Setup(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void ShowDialog(MasterCustomProfileCollectionGacha master, MasterCustomProfileCollectionGachaBehavior behavior, Action onClickOk)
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B73;
        UnresolvedCall();
        if (x0 == 0) goto B73;
        _ = CustomProfile.MasterCustomProfileCollectionGachaBehavior.CostResourceType;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w19, #1
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B73;
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B79;

    B13:
        if (w8 == 0) goto B78;
        UnresolvedCall();
        if (x8 == 0) goto B73;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B79;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B78;
        UnresolvedCall();
        if (x8 == 0) goto B73;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B79;

    B21:
        // cmp w8, #2
        if (ArmCondition.LS) goto B78;
        UnresolvedCall();
        if (x27 == 0) goto B73;
        UITextUtility.ChangeNonBreakingSpace(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B79;

    B25:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B78;
        UnresolvedCall();
        System.String.Format(/* … */);
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x0 == 0) goto B73;
        _ = CustomProfile.MasterCustomProfileCollectionGachaBehavior.CostResourceType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        // cmp w27, w19
        if (ArmCondition.LE) goto B47;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        if (x8 != 0) goto B48;
        goto B73;

    B36:
        if (x8 == 0) goto B73;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        if (x8 == 0) goto B73;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B64;

    B40:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        _ = ChargedCurrency.Total;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B47:
        if (x8 == 0) goto B73;

    B48:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (x8 == 0) goto B73;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B53;

    B51:
        if (w8 == 0) goto B55;
        if (x23 == 0) goto B56;

    B53:
        if (x0 != 0) goto B59;
        goto B73;

    B55:
        UnresolvedCall();
        if (x23 != 0) goto B53;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B59:
        _ = CustomProfile.MasterCustomProfileCollectionGachaBehavior.CostResourceType;
        UnresolvedCall();
        CallConstructor<UI.Dialog.CollectionUseResourceConfirmDialog.ViewData>(/* … */);
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B73;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B73;
        UI.Dialog.CollectionUseResourceConfirmDialog.Setup(/* … */);
        return;

    B64:
        if (x8 == 0) goto B73;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B75;

    B67:
        if (w8 == 0) goto B76;

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B69:
        UnresolvedCall();

    B70:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B48;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B67;

    B75:
        UnresolvedCall();
        if (w8 != 0) goto B68;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B69;
        goto B70;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ShowDialog(string message, string positiveButtonText, int costResourceQuantity, ResourceType costResourceType, int costResourceId, long endAt, Action onClickOk)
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

    B2:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        WordingManager.Get(/* … */);
        // cmp w8, #2
        if (ArmCondition.HS) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        _ = ChargedCurrency.Total;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (x8 == 0) goto B58;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 == 0) goto B49;
        if (x28 == 0) goto B50;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w20, #1
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.Dialog.CollectionUseResourceConfirmDialog.ViewData>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B58;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B58;
        UI.Dialog.CollectionUseResourceConfirmDialog.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (x8 == 0) goto B58;
        // cmp w20, #1
        if (ArmCondition.NE) goto B29;
        // cmp w8, w19
        if (ArmCondition.GE) goto B29;
        UI.Dialog.CollectionUseResourceConfirmDialog.DisablePositiveButton(/* … */);

    B29:
        return;

    B30:
        // cmp w20, #1
        if (ArmCondition.NE) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (x8 == 0) goto B58;
        // cmp w26, w22
        if (ArmCondition.GE) goto B38;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        WordingManager.Get(/* … */);

    B38:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B40:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B42:
        if (w8 == 0) goto B56;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B49:
        UnresolvedCall();
        if (x28 != 0) goto B13;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B58:
        UnresolvedCall();
    }

    public static void ShowFreeGachaConfirmDialog(MasterGacha master, MasterGachaBehavior behavior, Action<bool, MasterGachaBehavior> onClickOk)
    {
        // Generated implementations: 1, 60 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.FreeGachaConfirmDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public static SelectedCardUseResourceConfirmDialog ShowSelectedCardUseResourceConfirmDialog(MasterGacha master, MasterGachaBehavior behavior, Action<bool, bool, MasterGachaBehavior> onClickOk)
    {
        // Generated implementations: 1, 456 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UseCurrencyDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static SelectedItemUseResourceConfirmDialog ShowSelectedItemUseResourceConfirmDialog(MasterGacha master, MasterGachaBehavior behavior, Action<bool, bool, MasterGachaBehavior> onClickOk)
    {
        // Generated implementations: 1, 456 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UseCurrencyDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
