// Sekai.CrystalShop.ValueShopCell
namespace Sekai.CrystalShop;

class ValueShopCell
{
    public ValueShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(ShopBaseItemData.Setting data, Action<ShopBaseItemData.Setting> onClickAction)
    {
        // Async MoveNext: 3396 bytes, 248 blocks, 96 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CrystalShop.ShopBaseCell.LoadAsset x1
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItem x1
        // Async call: Sekai.UI.CustomTextMesh.SetActive x4
        // Async call: Sekai.UI.CustomTextMesh.SetText x8
        // Async call: Sekai.WordingManager.Get x9
        // Async call: System.DateTime.ToString x1
        // Async call: System.Int32.ToString x7
        // Async call: System.String.Format x8
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.SetActive x8
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 2, 3408 bytes total.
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
