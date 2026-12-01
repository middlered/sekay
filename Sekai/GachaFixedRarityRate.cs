// Sekai.GachaFixedRarityRate
namespace Sekai;

class GachaFixedRarityRate
{
    public GachaFixedRarityRate()
    {
        TailCall(Sekai.GachaRarityRateBase..ctor);
    }

    public override void Setup(MasterGacha master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        GachaUtility.HasRarity4Behaviour(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B35;
        goto B6;

    B67:
        // fcmp s9, #0.0
        GachaRarityRateUnit.SetActive(/* … */);
        if (x0 == 0) goto B35;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B36;
        // cmp w21, #2
        if (ArmCondition.NE) goto B70;
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B35;
        GachaRarityRateUnit.set_Text(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B67;
        goto B35;

    B70:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        GachaRarityRateUnit.SetActive(/* … */);
        if (x0 != 0) goto B6;
        goto B35;

    B15:
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B35;
        GachaRarityRateUnit.set_Text(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        // fcmp s0, #0.0
        GachaRarityRateUnit.SetActive(/* … */);
        if (x8 == 0) goto B35;
        // cmp w8, #2
        if (ArmCondition.LT) goto B36;
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B35;
        GachaRarityRateUnit.set_Text(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        // fcmp s0, #0.0
        GachaRarityRateUnit.SetActive(/* … */);
        if (x0 == 0) goto B35;

    B28:
        // cmp w21, w8
        if (ArmCondition.GE) goto B36;
        // cmp w8, #2
        if (ArmCondition.NE) goto B31;
        GachaUtility.TryGetRarityRateOf(/* … */);
        if (x0 == 0) goto B35;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B35;
        GachaRarityRateUnit.set_Text(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        // fcmp s0, #0.0
        GachaRarityRateUnit.SetActive(/* … */);
        if (x0 != 0) goto B28;

    B35:
        UnresolvedCall();

    B36:
        return;
    }

}
