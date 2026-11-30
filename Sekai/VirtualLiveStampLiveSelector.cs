// Sekai.VirtualLiveStampLiveSelector
namespace Sekai;

class VirtualLiveStampLiveSelector
{
    public VirtualLiveStampLiveSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<StampListDataService>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void ButtonViewUpdate()
    {
        return;
    }

    protected override void CreateCellList()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualLiveStampSelector.CreateCellList(/* … */);
        if (x8 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void OnChangeAppearanceCharacters(int[] characterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);

    B8:
        // cmp w8, #1
        if (ArmCondition.GE) goto B11;
        goto B14;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B11:

    B12:
        if (x0 == 0) goto B19;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B12;

    B14:
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B18;
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        VirtualLiveStampSelector.UpdateEmptyText(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void OnClickFilterToggle()
    {
        if (x8 == 0) goto B3;
        // cmp w8, #2
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        TailCall(Sekai.VirtualLiveStampSelector.UpdateEmptyText);

    B3:
        UnresolvedCall();
    }

    private void OnClickfilterTutorialCloseButton()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnTabSelectIndexChanged(int pageNo)
    {
        // cmp w8, #4
        if (ArmCondition.HS) goto B4;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        goto B7;

    B4:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        // cmp w8, #0

    B7:
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        // cmp w8, #5
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(Sekai.VirtualLiveStampSelector.UpdateEmptyText);

    B8:
        UnresolvedCall();
    }

    protected override void SaveStampViewSetting()
    {
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.StampViewLocalSetting.SaveToStorage);

    B3:
        UnresolvedCall();
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualLiveStampSelector.Setup(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        if (w1 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.HI) goto B13;

    B9:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        goto B16;

    B12:
        // cmp w8, #1
        if (ArmCondition.LS) goto B9;

    B13:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;

    B16:
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        CallIndirect(x9);
        VirtualLiveStampSelector.UpdateEmptyText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B17:
        UnresolvedCall();
    }

    protected override string get_MsgEmptyStampFavorite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
