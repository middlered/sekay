// Sekai.Mysekai.Inventory.RecycleView
namespace Sekai.Mysekai.Inventory;

class RecycleView
{
    public RecycleView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual int OnGetItemSelectNumMax(UIPartsSelectNumberItemCell.ViewData data)
    {
        if (x1 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Setup(object data, Action<int> onChangeSliderValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B8;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B18;

    B7:
        return;

    B8:
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        if (x22 == 0) goto B41;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B41;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterFixture(/* … */);
        Mysekai.Inventory.RecycleView.SetupSelectedItemNum(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UIPartsSelectNumberItemCell.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 != 0) goto B37;
        goto B41;

    B18:
        _ = UserResource.ResourceType;
        // cmp w0, #0x29
        if (ArmCondition.NE) goto B28;
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        if (x22 == 0) goto B41;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B41;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        Mysekai.Inventory.RecycleView.SetupSelectedItemNum(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UIPartsSelectNumberItemCell.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 != 0) goto B37;
        goto B41;

    B28:
        _ = UserResource.ResourceType;
        // cmp w0, #0x2b
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        if (x22 == 0) goto B41;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B41;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMysekaiTool(/* … */);
        Mysekai.Inventory.RecycleView.SetupSelectedItemNum(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UIPartsSelectNumberItemCell.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B41;

    B37:
        UnresolvedCall();
        if (x0 == 0) goto B41;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B41;
        UIPartsItemThumbnail.ShowInnerText(/* … */);
        if (x0 == 0) goto B41;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B41:
        UnresolvedCall();
    }

    private void SetupSelectedItemNum(int max, Action<int> onChangeSliderValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (x21 == 0) goto B8;
        UIPartsNumericInputSelector.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

}
