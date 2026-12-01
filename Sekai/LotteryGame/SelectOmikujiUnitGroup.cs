// Sekai.LotteryGame.SelectOmikujiUnitGroup
namespace Sekai.LotteryGame;

class SelectOmikujiUnitGroup
{
    public SelectOmikujiUnitGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(string unitName, List<MasterOmikuji> omikujis)
    {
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

    B2:
        if (x0 == 0) goto B34;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B39:
        if (x0 == 0) goto B34;
        // cmp w8, w21
        if (ArmCondition.GT) goto B42;
        if (x23 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B42:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B34;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B34;
        LotteryGame.SelectOmikujiRarityButton.Refresh(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B39;

    B26:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;

    B30:
        // cmp w20, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B30;

    B34:
        UnresolvedCall();

    B35:
        return;
    }

    public SelectOmikujiRarityButton.ClickEvent get_OnSelected()
    {
        return Result();
    }

    private void set_OnSelected(SelectOmikujiRarityButton.ClickEvent value)
    {
        TailCall(Unresolved);
    }

}
