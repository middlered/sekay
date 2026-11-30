// Sekai.Scripts.Gacha.GachaFixedBonusRarityRate
namespace Sekai.Scripts.Gacha;

class GachaFixedBonusRarityRate
{
    public GachaFixedBonusRarityRate()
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
        if (x0 == 0) goto B15;
        goto B13;

    B4:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        GachaRarityRateUnit.SetActive(/* … */);
        if (x0 != 0) goto B13;
        goto B15;

    B7:
        // cmp w21, #2
        if (ArmCondition.NE) goto B4;
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B15;
        GachaRarityRateUnit.set_Text(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        // fcmp s9, #0.0
        GachaRarityRateUnit.SetActive(/* … */);
        if (x0 == 0) goto B15;

    B13:
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;
        return;

    B15:
        UnresolvedCall();
    }

}
