// Sekai.PublishFilterContent
namespace Sekai;

class PublishFilterContent
{
    public PublishFilterContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetFilter(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(PublishedFilteredData filteredData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<PublishedFilteredData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        PublishedFilteredData.SetData(/* … */);
        if (x0 == 0) goto B9;
        PublishedFilteredData.SetPublishedAd(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B9;
        TailCall(Sekai.PublishFilterContent.SetupAdDropdown);

    B9:
        UnresolvedCall();
    }

    private void SetupAdDropdown()
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (x0 == 0) goto B18;
        _ = PublishedFilteredData.PublishedAdStringList;
        if (x20 == 0) goto B18;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x0 == 0) goto B18;
        PublishedFilteredData.GetPublishedAdIndex(/* … */);
        if (x20 == 0) goto B18;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B14;
        if (x20 == 0) goto B15;

    B12:
        if (x19 == 0) goto B18;

    B13:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B13;

    B18:
        UnresolvedCall();
    }

    public PublishedFilteredData get_FilteredData()
    {
        if (x0 == 0) goto B8;
        _ = PublishedFilteredData.IsAD;
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B8;

    B12:
        if (x0 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w8, w10
        if (ArmCondition.HS) goto B9;
        PublishedFilteredData.SetPublishedAd(/* … */);
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

}
