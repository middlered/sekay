// Sekai.MysekaiInventoryScrapFixtureDialog
namespace Sekai;

class MysekaiInventoryScrapFixtureDialog
{
    public MysekaiInventoryScrapFixtureDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private UniTask SetCellData()
    {
        // Async MoveNext: 1116 bytes, 73 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Mysekai.UIPartsFixtureThumbnail.Setup x1
        // Async call: Sekai.UIPartsItemThumbnail.Setup x1
        // Async call: Sekai.UIPartsItemThumbnail.ShowInnerText x1
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetCount(int quantity, Action<int> onChangeSliderValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsSelectCost.Setup);

    B4:
        UnresolvedCall();
    }

    public UniTask Setup(UIPartsSelectNumberItemCell.ViewData viewData, string description, UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
    {
        // Async MoveNext: 1016 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.MysekaiInventoryScrapFixtureDialog.SetupBase x1
        // Async call: Sekai.MysekaiInventoryScrapFixtureDialog.SetupFixture x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(UIPartsSelectNumberItemCell.ViewData viewData, string description, string word, string title, ResourceBoxDetail resourceBoxDetail, int selectedNum)
    {
        // Async MoveNext: 1000 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.MysekaiInventoryScrapFixtureDialog.SetupBase x1
        // Async call: Sekai.MysekaiInventoryScrapFixtureDialog.SetupOther x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupBase(UIPartsSelectNumberItemCell.ViewData viewData, string description)
    {
        // Async MoveNext: 1296 bytes, 84 blocks, 33 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiInventoryUtility.SetSelectedNum x1
        // Async call: Sekai.MysekaiInventoryScrapFixtureDialog.SetCellData x1
        // Async call: System.Int32.ToString x2
        // Async call: System.String.op_Inequality x1
        // Generated implementations: 2, 1308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupFixture(UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
    {
        // Generated implementations: 2, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMysekaiFixtureDisassembleResource(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<MysekaiInventoryScrapFixtureDialog.<>c__DisplayClass19_1>(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        Mysekai.Inventory.DisassembleUtility.CalcDisassembleRewardFromDisassembleMaster(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        UIPartsItemThumbnail.ShowInnerText(/* … */);
        if (x8 == 0) goto B34;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B34;
        CallIndirect(x9);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B34;
        TailCall(Sekai.UI.UIPartsSelectCost.Setup);

    B23:
        if (x0 == 0) goto B34;
        Mysekai.Inventory.DisassembleRewardPreview.Setup(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B34;
        TailCall(Sekai.UI.UIPartsSelectCost.Setup);

    B34:
        UnresolvedCall();
    }

    private void SetupOther(ResourceBoxDetail resourceBoxDetail, int selectedNum, string word, string title)
    {
        // Generated implementations: 1, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UIPartsItemThumbnail.ShowInnerText(/* … */);
        if (x8 == 0) goto B19;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.UIPartsSelectCost.Setup);

    B19:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
