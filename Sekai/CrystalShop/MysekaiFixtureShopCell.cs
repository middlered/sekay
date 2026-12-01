// Sekai.CrystalShop.MysekaiFixtureShopCell
namespace Sekai.CrystalShop;

class MysekaiFixtureShopCell
{
    public MysekaiFixtureShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(ShopBaseItemData.Setting data, Action<ShopBaseItemData.Setting> onClickAction)
    {
        // Async MoveNext: 3264 bytes, 255 blocks, 102 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CrystalShop.ShopBaseCell.LoadAsset x1
        // Async call: Sekai.MasterBillingShopItemGroup.get_GetMasterBillingShopItems x1
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItem x1
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItemGroup x1
        // Async call: Sekai.UI.CustomButton.HideCover x1
        // Async call: Sekai.UI.CustomButton.ShowCover x1
        // Async call: Sekai.UI.CustomTextMesh.SetActive x5
        // Async call: Sekai.UI.CustomTextMesh.SetText x9
        // Async call: Sekai.WordingManager.Get x7
        // Async call: System.DateTime.ToString x1
        // Async call: System.Int32.ToString x3
        // Async call: System.String.Format x5
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.SetActive x7
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 2, 3276 bytes total.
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
