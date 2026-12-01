// Sekai.VirtualBoothShop.CollectionGachaSpinAnimationView
namespace Sekai.VirtualBoothShop;

class CollectionGachaSpinAnimationView
{
    public CollectionGachaSpinAnimationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void RegisterViewHandler(CollectionGachaSpinAnimationView.IViewHandler viewHandler)
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x24 == 0) goto B33;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 != 0) goto B12;
        goto B33;

    B11:
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B33;

    B12:
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x24 == 0) goto B33;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 != 0) goto B21;
        goto B33;

    B20:
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B33;

    B21:
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x23 == 0) goto B33;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 != 0) goto B30;
        goto B33;

    B29:
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B33;

    B30:
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B33;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B33:
        UnresolvedCall();
    }

    private void RemoveAllViewListeners()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B9:
        UnresolvedCall();
    }

    public void SetActive(bool interactable)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void Setup(CollectionGachaSpinAnimationView.IViewHandler viewHandler, int behaviourId, ResourceType costResourceType, int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        VirtualBoothShop.CollectionGachaSpinAnimationView.RemoveAllViewListeners(/* … */);
        VirtualBoothShop.CollectionGachaSpinAnimationView.RegisterViewHandler(/* … */);
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaBehaviourById(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x24 == 0) goto B11;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (x23 == 0) goto B11;
        UI.CustomTextMesh.SetWordingText(/* … */);
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B11;
        UI.ResourceIconLoader.Load(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TearDown()
    {
        TailCall(Sekai.VirtualBoothShop.CollectionGachaSpinAnimationView.RemoveAllViewListeners);
    }

    public Transform get_BoxAnimationRoot()
    {
        return Result();
    }

    public IReadOnlyList<Transform> get_ItemShowRoots()
    {
        return Result();
    }

}
