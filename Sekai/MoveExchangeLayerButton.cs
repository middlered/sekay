// Sekai.MoveExchangeLayerButton
namespace Sekai;

class MoveExchangeLayerButton
{
    public MoveExchangeLayerButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(Action onClick)
    {
        // Generated implementations: 1, 52 bytes total.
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
        ExchangeShopUtility.ExistHomeExchangeButtonsInSession(/* … */);
        _ = UnityEngine.Component.gameObject;
        if ((w21 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        ExchangeShopUtility.GetHomeExchangeButtonsInSession(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetExchangeHomeButtonIconBundleName(/* … */);
        if (x25 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B23;
        _ = UI.UITextureLoader.RawImage;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B11:
        if (x8 != 0) goto B19;
        goto B23;

    B13:
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B16:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.LogError(/* … */);
        if (x8 == 0) goto B23;

    B19:
        if (x0 == 0) goto B23;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

}
