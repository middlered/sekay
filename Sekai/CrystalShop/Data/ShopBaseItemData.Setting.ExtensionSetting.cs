// Sekai.CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting
namespace Sekai.CrystalShop.Data;

class ShopBaseItemData.Setting.ExtensionSetting
{
    public ExtensionSetting(BillingProductStatusEnum productStatus, int buyCount, int buyTotalCount, UserColorfulPass colorfulPass, UserMysekaiColorfulPass mysekaiColorfulPass, MasterLiveMissionPath liveMissionPath, IReadOnlyList<UserOfflineEvent> userOfflineEvents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UserDataManager.GetLiveMission(/* … */);
        UnresolvedCall();
        CallConstructor<UserLiveMissionModel>(/* … */);
        if (x21 == 0) goto B8;

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void UpdateUserColorfulPass(UserColorfulPass colorfulPass)
    {
        TailCall(Unresolved);
    }

    public void UpdateUserMysekaiColorfulPass(UserMysekaiColorfulPass mysekaiColorfulPass)
    {
        TailCall(Unresolved);
    }

    public void UpdateUserOfflineEvents(IReadOnlyList<UserOfflineEvent> userOfflineEvents)
    {
        TailCall(Unresolved);
    }

    public int get_BuyCount()
    {
        return Result();
    }

    public int get_BuyTotalCount()
    {
        return Result();
    }

    public UserColorfulPass get_ColorfulPass()
    {
        return Result();
    }

    public UserLiveMissionModel.LiveMissionPurchaseStatusDefine get_LiveMissionPassPurchaseStatus()
    {
        return Result();
    }

    public MasterLiveMissionPath get_LiveMissionPath()
    {
        return Result();
    }

    public UserMysekaiColorfulPass get_MysekaiColorfulPass()
    {
        return Result();
    }

    public BillingProductStatusEnum get_ProductStatus()
    {
        return Result();
    }

    public IReadOnlyList<UserOfflineEvent> get_UserOfflineEvents()
    {
        return Result();
    }

    private void set_ColorfulPass(UserColorfulPass value)
    {
        TailCall(Unresolved);
    }

    private void set_MysekaiColorfulPass(UserMysekaiColorfulPass value)
    {
        TailCall(Unresolved);
    }

    private void set_UserOfflineEvents(IReadOnlyList<UserOfflineEvent> value)
    {
        TailCall(Unresolved);
    }

}
