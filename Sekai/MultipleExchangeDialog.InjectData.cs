// Sekai.MultipleExchangeDialog.InjectData
namespace Sekai;

class MultipleExchangeDialog.InjectData
{
    public InjectData(MasterResourceBox resourcebox, int hasExchangeItemCount, int unitCost, bool enableExchangeLimit, int remainingExchangeCount, string costIconAssetBundleName, string costIconFileName, string messageWordKey, string itemName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_CanExchange()
    {
        // cmp w8, w9
        return Result();
    }

    public string get_CostIconAssetBundleName()
    {
        return Result();
    }

    public string get_CostIconFileName()
    {
        return Result();
    }

    public bool get_EnableExchangeLimit()
    {
        return Result();
    }

    public int get_EnableMaxExchangeCount()
    {
        if ((w9 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B5;
        // cmp w8, #1
        // cmp w8, w9
        return Result();

    B3:
        if (w8 == 0) goto B6;
        // cmp w8, #1
        return Result();

    B5:
        // cmp w8, w9
        return Result();

    B6:
        return Result();
    }

    public string get_ExchangeItemName()
    {
        return Result();
    }

    public int get_HasExchangeItemCount()
    {
        return Result();
    }

    public int get_MaxExchangeCount()
    {
        if (w8 == 0) goto B2;
        // cmp w8, #1
        return Result();

    B2:
        return Result();
    }

    public string get_MessageWordKey()
    {
        return Result();
    }

    public int get_RemainingExchangeCount()
    {
        return Result();
    }

    public MasterResourceBox get_ResourceBox()
    {
        return Result();
    }

    public int get_UnitCost()
    {
        return Result();
    }

}
