// Sekai.GachaRarityRate
namespace Sekai;

class GachaRarityRate
{
    public GachaRarityRate()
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
        if (x8 == 0) goto B18;
        goto B5;

    B4:
        if (x8 == 0) goto B18;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        GachaUtility.TryGetRarityRateOf(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);

    B11:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

}
