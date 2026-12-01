// Sekai.ExchangeTabPageBase
namespace Sekai;

class ExchangeTabPageBase
{
    public ExchangeTabPageBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void CreateItemList()
    {
        return;
    }

    protected string GetDisplayName(ResourceBoxDetail resourceBoxDetail)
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
        if (x19 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B25;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        TailCall(Sekai.Utility.ResourceBoxUtility.GetResourceName);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B12;
        _ = MasterGameCharacter.FullName;
        TailCall(System.String.Concat);

    B11:
        UnresolvedCall();
        goto B13;

    B12:
        UnresolvedCall();

    B13:
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.MaterialExchangeDataService>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    protected bool IsCurrentExchangeSummaryMaterial(MasterMaterialExchange masterMaterialExchange)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w9, w8
        return Result();

    B3:
        return Result();
    }

    public virtual void OnInitialized()
    {
        return;
    }

    protected virtual void OnSetupListViewCell(ListViewItem item, int index)
    {
        return;
    }

    public virtual void OnWillExit()
    {
        return;
    }

    protected virtual void SetDataToListView()
    {
        return;
    }

    protected virtual void SetupFilteringSettings()
    {
        return;
    }

    public static void ShowErrorDialog()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    protected virtual bool UpdateEndAtInfo()
    {
        return Result();
    }

    protected void UpdateListView()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B2;
        ExchangeTabPageBase.ShowErrorDialog(/* … */);

    B2:
        TailCall(CP.SystemUtility.SafeCallback);
    }

    public void UpdateSelectTabCellData(TicketExchangeShopTabCellData selectTabCellData, MasterMaterialExchangeSummary currentMasterMaterialExchangeSummary)
    {
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B2;
        ExchangeTabPageBase.ShowErrorDialog(/* … */);

    B2:
        TailCall(CP.SystemUtility.SafeCallback);
    }

}
