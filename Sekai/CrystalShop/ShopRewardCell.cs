// Sekai.CrystalShop.ShopRewardCell
namespace Sekai.CrystalShop;

class ShopRewardCell
{
    public ShopRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    public void Setup(ShopBaseItemData.Setting.PackDetailSetting data)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        UIPartsIcon.Setup(/* … */);
        if (x8 == 0) goto B26;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (x8 == 0) goto B26;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (x8 == 0) goto B26;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B35;

    B33:
        if (x0 == 0) goto B26;
        // cmp x9, #0
        CallIndirect(x9);
        if (x8 == 0) goto B26;

    B38:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetGachaTicket(/* … */);
        if (x0 == 0) goto B40;
        _ = MasterGachaTicket.IsAllowedConsumedInsteadOfFreeCrystal;
        if (w0 == 0) goto B40;
        if (x21 == 0) goto B26;
        CallIndirect(x9);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B40:
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B26;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B42:
        return;

    B35:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B26;
        CallIndirect(x9);
        if (x8 != 0) goto B38;

    B26:
        UnresolvedCall();
    }

}
