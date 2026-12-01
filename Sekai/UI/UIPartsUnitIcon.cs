// Sekai.UI.UIPartsUnitIcon
namespace Sekai.UI;

class UIPartsUnitIcon
{
    public UIPartsUnitIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UnitType type)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomImage.SetActive(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnitUtility.GetUnitColor(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UI.CustomImage.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B21;
        _ = MasterGameCharacterUnit.Color;
        goto B19;

    B15:
        if (x0 == 0) goto B21;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomImage.SetActive(/* … */);
        return;

    B18:

    B19:
        if (x19 == 0) goto B21;
        CallIndirect(x9);
        return;

    B21:
        UnresolvedCall();
    }

}
