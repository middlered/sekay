// Sekai.TicketExchangeHeaderExtension
namespace Sekai;

class TicketExchangeHeaderExtension
{
    public TicketExchangeHeaderExtension()
    {
        TailCall(Sekai.HeaderExtensionBase..ctor);
    }

    public void UpdateView(int numOfExchangeTicket, MasterMaterialExchangeSummary summary, UnityAction onFilterButtonClicked, UnityAction onSortButtonClicked, bool isFiltered, bool isSortOrder)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 != 0) goto B7;
        goto B17;

    B6:
        // cmp x8, #0
        if (x0 == 0) goto B17;

    B7:
        UIPartsHeaderExchangeViewPanel.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w24 & (1UL << 0)) != 0) goto B12;
        _ = TicketExchangeHeaderExtension.headerTitle;
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B17;
        TailCall(Sekai.UIPartsHeaderExchangeViewPanel.UpdateView);

    B12:
        _ = TicketExchangeHeaderExtension.headerTitle;
        if (x8 == 0) goto B17;
        if (x24 == 0) goto B17;
        UIPartsHeaderExchangeViewPanel.UpdateView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B17;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Sekai.UIPartsSortOrder.Setup);

    B17:
        UnresolvedCall();
    }

    public override HeaderCategory get_HeaderCategory()
    {
        return Result();
    }

    private string get_headerTitle()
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

    B2:
        if (x8 == 0) goto B27;
        if (x19 == 0) goto B15;
        if (w8 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B26;
        if (x0 == 0) goto B26;
        return Result();

    B15:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        goto B18;

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private string get_iconName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
