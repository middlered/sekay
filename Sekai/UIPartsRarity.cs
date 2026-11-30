// Sekai.UIPartsRarity
namespace Sekai;

class UIPartsRarity
{
    public UIPartsRarity()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(int cardId)
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterCard(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CardUtility.GetActiveRarityIconCount(/* … */);
        if (x0 == 0) goto B22;
        goto B13;

    B11:
        UnityEngine.UI.Image.set_sprite(/* … */);

    B12:
        if (x0 == 0) goto B22;

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        // cmp w22, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B11;

    B22:
        UnresolvedCall();

    B23:
        return;
    }

}
