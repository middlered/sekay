// Sekai.ExchangeShopExchangeCostParts
namespace Sekai;

class ExchangeShopExchangeCostParts
{
    public ExchangeShopExchangeCostParts()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetRecoveryIcon(string iconName)
    {
        if (x0 == 0) goto B3;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(ExchangeShopExchangeCostParts.ViewData viewData)
    {
        // Generated implementations: 4, 272 bytes total.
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
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomImage.SetActive(/* … */);
        if (x8 == 0) goto B22;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B22;
        CallIndirect(x9);
        if (x8 == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        if ((w9 & (1UL << 0)) == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B22;
        UI.UIAtlasImageLoader.Load(/* … */);
        goto B12;

    B17:
        if (x0 == 0) goto B22;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomImage.SetActive(/* … */);
        goto B12;

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        UI.UITextureLoader.Load(/* … */);

    B12:
        return;

    B22:
        UnresolvedCall();
    }

}
