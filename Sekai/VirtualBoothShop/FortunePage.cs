// Sekai.VirtualBoothShop.FortunePage
namespace Sekai.VirtualBoothShop;

class FortunePage
{
    public FortunePage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterOmikujiGroup group, List<MasterOmikujiCost> costs, string timeLimit)
    {
        // Generated implementations: 1, 116 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B49;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B49;
        if (x28 == 0) goto B49;
        // cmp w23, w8
        if (ArmCondition.GE) goto B15;

    B9:
        if (x22 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B49;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B9;

    B15:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B53;
        // cmp x9, x8
        if (x8 == 0) goto B49;
        if (x19 == 0) goto B49;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x22 == 0) goto B49;
        // cmp x9, x8
        if (ArmCondition.NE) goto B49;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        // cmp w23, #1
        if (ArmCondition.LT) goto B43;

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        WordingManager.Get(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B49;
        _ = LotteryGame.MasterOmikujiCost.ResourceType;
        if (x0 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B49;
        _ = LotteryGame.MasterOmikujiCost.ResourceType;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B49;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x26 == 0) goto B49;
        // cmp w25, #1
        UI.UIPartsUseResourceCostButton.Refresh(/* … */);
        if (x0 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B49;
        _ = UI.UIPartsUseResourceCostButton.OnClick;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B49;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        // cmp w22, w23
        if (ArmCondition.LT) goto B27;

    B43:
        if (x0 == 0) goto B49;

    B45:
        // cmp w23, w8
        if (ArmCondition.GE) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B45;

    B49:
        UnresolvedCall();

    B50:
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UI.UITextureLoader.Load(/* … */);
        return;

    B53:
        UnresolvedCall();
    }

    public void Teardown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B9;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        _ = UI.UIPartsUseResourceCostButton.OnClick;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;
    }

    public Button.ButtonClickedEvent get_OnClickDetail()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public FortunePage.SpinButtonClick get_OnClickSpin()
    {
        return Result();
    }

    private void set_OnClickSpin(FortunePage.SpinButtonClick value)
    {
        TailCall(Unresolved);
    }

}
