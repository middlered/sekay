// Sekai.Mysekai.Inventory.DescriptionView
namespace Sekai.Mysekai.Inventory;

class DescriptionView
{
    public DescriptionView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Init()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.PageChanger.Setup(/* … */);
        if (x0 == 0) goto B14;
        UI.PageChanger.SetPage(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    private void OnCreateCell(PageChangerCell pageChangerCell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        Mysekai.Inventory.DescriptionCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Refresh(UIPartsHashTagViewModel[] hashTagViewModels)
    {
        Mysekai.Inventory.DescriptionView.SetSlideData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.PageChanger.Refresh);

    B2:
        UnresolvedCall();
    }

    public void Refresh(string flavorText, UIPartsHashTagViewModel[] hashTagViewModels)
    {
        Mysekai.Inventory.DescriptionView.SetSlideData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.PageChanger.Refresh);

    B2:
        UnresolvedCall();
    }

    private void SetSlideData(UIPartsHashTagViewModel[] hashTagViewModels)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void SetSlideData(string flavorText, UIPartsHashTagViewModel[] hashTagViewModels)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B12;
        UnresolvedCall();
        if (x22 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x20 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void Setup(UIPartsHashTagViewModel[] hashTagViewModels)
    {
        Mysekai.Inventory.DescriptionView.SetSlideData(/* … */);
        TailCall(Sekai.Mysekai.Inventory.DescriptionView.Init);
    }

    public void Setup(int resourceId, string resourceType, string flavorText, List<int> siteIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B12;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B12;
        UnresolvedCall();
        if (x24 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B12;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.Inventory.DescriptionView.Init);

    B12:
        UnresolvedCall();
    }

    public void Setup(string flavorText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (x21 == 0) goto B10;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.Inventory.DescriptionView.Init);

    B10:
        UnresolvedCall();
    }

    public void Setup(string flavorText, UIPartsHashTagViewModel[] hashTagViewModels)
    {
        Mysekai.Inventory.DescriptionView.SetSlideData(/* … */);
        TailCall(Sekai.Mysekai.Inventory.DescriptionView.Init);
    }

}
