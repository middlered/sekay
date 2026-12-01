// Sekai.CrystalShop.MysekaiColorfulPassCell
namespace Sekai.CrystalShop;

class MysekaiColorfulPassCell
{
    public MysekaiColorfulPassCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(ShopBaseItemData.Setting data, Action<ShopBaseItemData.Setting> onClickBuy, Action onClickDetail)
    {
        // Async MoveNext: 1676 bytes, 104 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.HideCover x1
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.SetActiveBalloon x2
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.SetActivePurchasedLabel x2
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.SetBalloonText x1
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.SetEnableBuyButton x2
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.SetOnClickCallback x1
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.SetPriceText x1
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.ShowCover x1
        // Async call: Sekai.CrystalShop.ShopBaseCell.LoadAsset x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: Sekai.TimeUtility.TimestampToDateTime x1
        // Async call: Sekai.UserDataManager.GetUserMysekaiColorfulPass x1
        // Async call: Sekai.Utility.CrystalShopUtility.GetExpiredAtText x1
        // Async call: System.Action..ctor x1
        // Async call: System.DateTime.op_GreaterThanOrEqual x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 3, 1728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
