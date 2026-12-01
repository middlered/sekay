// Sekai.MysekaiFixtureShopItemFilterDialog
namespace Sekai;

class MysekaiFixtureShopItemFilterDialog
{
    public MysekaiFixtureShopItemFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public MysekaiFixtureShopFilterSettingData GetMysekaiFixtureShopFilterConfig()
    {
        return Result();
    }

    private void InitializeComponent()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        // cmp w8, #0
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B9;
        CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(/* … */);
        if (x20 == 0) goto B9;
        CharacterFilterContent.Setup(/* … */);
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B9:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x0 == 0) goto B6;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B6;
        // cmp w0, #0
        if (x0 == 0) goto B6;
        CharacterFilterContent.GetCheckedIds(/* … */);
        CharacterUtility.CheckedCharacterIdsToUnCheckedCharacterIds(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B6:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Async MoveNext: 608 bytes, 31 blocks, 9 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.MysekaiFixtureShopFilterSettingData..ctor x1
        // Async call: Sekai.MysekaiFixtureShopItemFilterDialog.InitializeComponent x1
        // Generated implementations: 2, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
