// Sekai.GachaFixedRarityRate
namespace Sekai;

class GachaFixedRarityRate
{
    public GachaFixedRarityRate()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    B37:
        // fcmp s9, #0.0

    B38:
        UnityEngine.GameObject.SetActive(/* … */);

    B39:
        if (x0 == 0) goto B35;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B36;
        // cmp w21, #2
        if (ArmCondition.NE) goto B47;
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
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        // fcmp s9, #0.0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w26, w0
        if (ArmCondition.EQ) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B37;
        goto B35;

    B47:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        goto B38;

    B15:
        if (x0 == 0) goto B35;
        goto B28;

    B53:
        if (x0 == 0) goto B35;

    B28:
        // cmp w21, w8
        if (ArmCondition.GE) goto B36;
        // cmp w21, #1
        if (ArmCondition.NE) goto B56;
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        GachaUtility.TryGetRarityRateOf(/* … */);
        // cmp w0, #0
        goto B58;

    B56:
        // cmp w8, #2
        if (ArmCondition.NE) goto B58;
        GachaUtility.TryGetRarityRateOf(/* … */);

    B58:
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B35;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        // fcmp s9, #0.0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w26, w0
        if (ArmCondition.EQ) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        // fcmp s9, #0.0
        UnityEngine.GameObject.SetActive(/* … */);
        goto B53;

    B36:
        return;

    B35:
        UnresolvedCall();
    }

}
