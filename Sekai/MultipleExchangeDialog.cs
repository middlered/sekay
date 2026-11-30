// Sekai.MultipleExchangeDialog
namespace Sekai;

class MultipleExchangeDialog
{
    public MultipleExchangeDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private static MultipleExchangeDialog.InjectData BuildMultiExchangeData(EventExchange exchangeData)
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
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        UserDataManager.GetUserEventExchange(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterEventExchangeSummary(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterEvent(/* … */);
        Utility.EventItemUtility.GetUserEventItemByEventIdAndCharacterId(/* … */);
        if (x0 == 0) goto B9;
        goto B10;

    B9:

    B10:
        EventUtility.GetEventIconAssetPath(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        // cmp w25, #0
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B16:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimationCallback()
    {
        DialogBase.OnFinishOpenAnimationCallback(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsSelectCost.ApplySliderSESetting);

    B2:
        UnresolvedCall();
    }

    private void OnSliderValueChange(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B10:
        if ((w9 & (1UL << 0)) == 0) goto B16;

    B11:
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B16:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B46;
        CallIndirect(x9);
        if (x8 == 0) goto B44;
        if (w8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x20 == 0) goto B46;
        CallIndirect(x9);
        if (x8 == 0) goto B46;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B32;
        if (x8 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B46;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B29:
        if (w8 == 0) goto B47;
        UnresolvedCall();
        if (x20 == 0) goto B46;
        goto B43;

    B32:
        if (x8 == 0) goto B46;
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        if (x19 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B37:
        if (w8 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B40:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B47;
        UnresolvedCall();
        if (x20 == 0) goto B46;

    B43:
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B44:
        if (w8 != 0) goto B22;
        goto B21;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetSelectedNum(int selectedNum)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsSelectCost.UpdateSelectedNum);

    B2:
        UnresolvedCall();
    }

    public void Setup(MultipleExchangeDialog.InjectData data)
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
        if (x28 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B138;
        if (x22 == 0) goto B138;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B134;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        if (x26 == 0) goto B138;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B11;

    B10:
        CallIndirect(x9);
        // cmp w27, w8
        if (ArmCondition.GE) goto B45;

    B11:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B138;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B17;
        // cmp w11, w9
        if (ArmCondition.HS) goto B19;
        // cmp w11, w9
        if (ArmCondition.LO) goto B20;

    B15:
        // cmp x9, x8
        UnresolvedCall();
        if (x24 != 0) goto B21;
        goto B138;

    B17:
        UnresolvedCall();
        if (x24 != 0) goto B21;
        goto B138;

    B19:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B15;

    B20:
        UnresolvedCall();
        if (x24 == 0) goto B138;

    B21:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B138;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B138;
        if (x0 == 0) goto B138;
        goto B10;

    B26:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x24 == 0) goto B138;
        goto B10;

    B28:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B30:
        if (w8 == 0) goto B43;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(CP.LogUtility.LogError);

    B36:
        if (x0 == 0) goto B138;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B47;
        // cmp w11, w10
        if (ArmCondition.HS) goto B48;
        // cmp w12, w10
        if (ArmCondition.LO) goto B49;

    B40:
        // cmp x10, x9
        goto B50;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B45:
        goto B52;

    B46:
        goto B52;

    B47:
        goto B50;

    B48:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B40;

    B49:

    B50:
        UnresolvedCall();
        if (x0 == 0) goto B138;
        CallIndirect(x9);

    B52:
        if (x8 == 0) goto B138;
        // cmp w9, #1
        if (ArmCondition.NE) goto B79;
        if (x8 == 0) goto B138;
        Utility.UserResourceUtility.IsCountNumResource(/* … */);
        if (w0 == 0) goto B70;
        if (x8 == 0) goto B138;
        if (w9 == 0) goto B139;
        if (x8 == 0) goto B138;
        Utility.UserResourceUtility.IsJewel(/* … */);
        if (w8 == 0) goto B72;
        if (x0 == 0) goto B138;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B138;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B138;
        CallIndirect(x9);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B138;
        _ = UserDataManager.CurrentTotalJewel;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B138;
        goto B78;

    B70:
        if (x0 == 0) goto B138;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B79;

    B72:
        if (x0 == 0) goto B138;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B138;
        if (w9 == 0) goto B139;
        if (x8 == 0) goto B138;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B138;

    B78:
        CallIndirect(x9);

    B79:
        if (x0 == 0) goto B138;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 == 0) goto B83;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B84;
        goto B87;

    B83:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B87;

    B84:
        if (x0 == 0) goto B138;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B138;
        UIPartsItemThumbnail.set_Interactable(/* … */);

    B87:
        if (x8 == 0) goto B138;
        UnresolvedCall();
        if (x8 == 0) goto B138;
        if (x0 == 0) goto B138;
        if (x25 == 0) goto B92;
        UnresolvedCall();
        if (x0 == 0) goto B140;

    B92:
        if (w8 == 0) goto B139;
        UnresolvedCall();
        if (x8 == 0) goto B138;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B140;

    B96:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B139;
        UnresolvedCall();
        if (x22 == 0) goto B138;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B101;
        System.Int32.ToString(/* … */);
        if (x22 != 0) goto B102;
        goto B138;

    B101:
        if (x22 == 0) goto B138;

    B102:
        CallIndirect(x9);
        if (x8 == 0) goto B105;
        System.Int32.ToString(/* … */);
        if (x22 != 0) goto B106;
        goto B138;

    B105:
        if (x22 == 0) goto B138;

    B106:
        CallIndirect(x9);
        if (x8 == 0) goto B113;
        if (w8 != 0) goto B109;

    B108:
        UnresolvedCall();

    B109:
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x22 == 0) goto B138;
        CallIndirect(x9);
        if (x8 == 0) goto B115;
        // cmp w9, w8
        if (x0 != 0) goto B116;
        goto B138;

    B113:
        if (w8 != 0) goto B109;
        goto B108;

    B115:
        if (x0 == 0) goto B138;

    B116:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B138;
        if (w10 == 0) goto B120;
        if (w9 == 0) goto B122;
        // cmp w9, #1
        goto B123;

    B120:
        if (w9 == 0) goto B137;
        // cmp w8, #1
        goto B124;

    B122:

    B123:
        // cmp w9, w8

    B124:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B138;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x0 == 0) goto B138;
        UI.UIPartsSelectCost.SetSliderPositionOneValueMax(/* … */);
        if (x0 == 0) goto B138;
        UI.UIPartsSelectCost.DisableSliderSE(/* … */);
        if (w8 == 0) goto B135;
        if (w8 == 0) goto B136;

    B129:
        MultipleExchangeDialog.OnSliderValueChange(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B134;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B134;
        if (x0 == 0) goto B138;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B138;
        UI.UITextureLoader.Load(/* … */);

    B134:
        return;

    B135:
        UnresolvedCall();
        if (w8 != 0) goto B129;

    B136:
        UnresolvedCall();
        goto B129;

    B137:
        goto B124;

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();

    B140:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_ItemCount()
    {
        return Result();
    }

    private void set_ItemCount(int value)
    {
        return;
    }

}
