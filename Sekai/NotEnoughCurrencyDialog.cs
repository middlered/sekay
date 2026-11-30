// Sekai.NotEnoughCurrencyDialog
namespace Sekai;

class NotEnoughCurrencyDialog
{
    public NotEnoughCurrencyDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        if (w8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetUp(int useCurrency, int nowCurrency, MenuScreenType type, ResourceType costResourceType, int costResourceId, string resourceName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        GachaUtility.GetResourceIconName(/* … */);
        if (x25 == 0) goto B26;
        AtlasImage.set_SpriteName(/* … */);
        if (x25 == 0) goto B26;
        GachaUtility.GetCostResourceTypeName(/* … */);
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x25 == 0) goto B26;
        UIPartsUseResourceAmount.Setup(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B12:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (x21 == 0) goto B26;
        UI.CustomText.SetWordingText(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B26;
        CallIndirect(x9);
        if (w8 != 0) goto B25;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

}
