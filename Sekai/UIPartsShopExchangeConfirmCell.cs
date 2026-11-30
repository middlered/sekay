// Sekai.UIPartsShopExchangeConfirmCell
namespace Sekai;

class UIPartsShopExchangeConfirmCell
{
    public UIPartsShopExchangeConfirmCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnLoadFailedCostIcon(string iconName)
    {
        if (x0 == 0) goto B4;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void OnLoadFailedHaveIcon(string iconName)
    {
        if (x0 == 0) goto B4;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public virtual void OnSelectToggle(bool enable)
    {
        return;
    }

    public void SetIconAtlasLoader(string assetBundleName, string assetBundleAtlasName, string iconName)
    {
        // Generated implementations: 4, 288 bytes total.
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
        if (x22 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B18;
        UI.UIAtlasImageLoader.Load(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B18;
        TailCall(Sekai.UI.UIAtlasImageLoader.Load);

    B18:
        UnresolvedCall();
    }

    public void SetIconLoader(string assetName, string assetbundleName)
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B11:
        UnresolvedCall();
    }

    public void SetUp(int costNum, int haveNum, string description)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        UIPartsShopExchangeConfirmCell.UpdateCostText(/* … */);
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected void UpdateCostText(int costNum, int haveNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, w19
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        // cmp w8, #0
        PaletteUtility.GetColorCode(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x19 == 0) goto B12;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    protected int get_CostNum()
    {
        return Result();
    }

    protected int get_HaveNum()
    {
        return Result();
    }

    public bool get_IsEnough()
    {
        return Result();
    }

    private void set_CostNum(int value)
    {
        return;
    }

    private void set_HaveNum(int value)
    {
        return;
    }

    protected void set_IsEnough(bool value)
    {
        return;
    }

}
