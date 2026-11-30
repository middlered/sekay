// Sekai.GachaCeilTicketExchangeConfirmDialog
namespace Sekai;

class GachaCeilTicketExchangeConfirmDialog
{
    public GachaCeilTicketExchangeConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void OnSliderValueChange()
    {
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // fcmp s0, s1
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B7;

    B5:
        goto B8;

    B6:
        if (x8 != 0) goto B5;

    B7:

    B8:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        // cmp w21, w8
        // ccmp w22, #0, #4, ge
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(MasterGachaCeilExchange master)
    {
        // Generated implementations: 1, 40 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B73;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B72;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        MasterMaterialModel.GetGachaCeilTicketMaterialIconSpriteName(/* … */);
        if (x22 == 0) goto B73;
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        MasterMaterialModel.GetGachaCeilTicketMaterialIconSpriteName(/* … */);
        if (x22 == 0) goto B73;
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x23 == 0) goto B73;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterMaterial(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x9 == 0) goto B21;
        goto B22;

    B21:

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x23 == 0) goto B73;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B73;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B73;
        if (w9 == 0) goto B74;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B73;
        if (x0 == 0) goto B73;
        UserDataManager.GetGachaCeilItem(/* … */);
        if (x0 == 0) goto B35;
        if (x8 != 0) goto B36;
        goto B73;

    B35:
        if (x8 == 0) goto B73;

    B36:
        if (w9 == 0) goto B74;
        if (x8 == 0) goto B73;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B73;
        CallIndirect(x9);
        if (x0 == 0) goto B73;
        DialogHeader.set_TitleKey(/* … */);
        if (x0 == 0) goto B73;
        UI.CustomText.SetWordingText(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B73;
        if (x0 == 0) goto B73;
        if (x22 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B45:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        if (x22 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B48:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B74;
        UnresolvedCall();
        if (x21 == 0) goto B73;
        UI.CustomText.SetWordingText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        UserDataManager.GetGachaCeilExchange(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B54;
        goto B55;

    B54:

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B73;
        if (x0 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B58:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        if (x22 == 0) goto B73;
        UI.CustomText.SetWordingText(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B73;
        CallIndirect(x9);
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        System.Math.Max(/* … */);
        if (x8 == 0) goto B73;
        if (w8 == 0) goto B69;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        System.Math.Min(/* … */);

    B69:
        if (x0 == 0) goto B73;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B73;
        CallIndirect(x9);

    B72:
        return;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();

    B75:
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
