// Sekai.CrystalShop.ShopCell
namespace Sekai.CrystalShop;

class ShopCell
{
    public ShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(ShopBaseItemData.Setting data, Action<ShopBaseItemData.Setting> onClickAction)
    {
        // Async MoveNext: 3736 bytes, 271 blocks, 103 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CrystalShop.ShopBaseCell.LoadAsset x1
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItem x1
        // Async call: Sekai.UI.CustomTextMesh.SetActive x3
        // Async call: Sekai.UI.CustomTextMesh.SetText x8
        // Async call: Sekai.UIPartsBalloon.set_Enable x2
        // Async call: Sekai.UIPartsBalloon.set_MessageText x1
        // Async call: Sekai.WordingManager.Get x10
        // Async call: System.DateTime.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x5
        // Async call: System.String.Format x10
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.SetActive x5
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 3, 3772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SetupAdReward(ShopBaseItemData.Setting data, Action<ShopBaseItemData.Setting> onClickAction, bool isAdRewardDailyLimit, int adRewardDailyCount)
    {
        // Async MoveNext: 1632 bytes, 108 blocks, 45 conditional branches.
        // Async call: Sekai.CrystalShop.ShopBaseCell.LoadAssetSimple x1
        // Async call: Sekai.UI.CustomButton.HideCover x2
        // Async call: Sekai.UI.CustomTextMesh.SetActive x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x3
        // Async call: Sekai.WordingManager.Get x3
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.SetActive x6
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 2, 1644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
