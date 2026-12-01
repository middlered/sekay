// Sekai.Mysekai.FixtureDescription
namespace Sekai.Mysekai;

class FixtureDescription
{
    public FixtureDescription()
    {
        TailCall(Sekai.Mysekai.FixtureDescriptionPage..ctor);
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B4;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.Dispose);

    B4:
        UnresolvedCall();
    }

    private void OnSelectedTag(UIPartsHashTagViewModel tagViewModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B20;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B8:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x25d
        if (ArmCondition.EQ) goto B13;
        // cmp w0, #0x267
        if (ArmCondition.EQ) goto B12;
        // cmp w0, #0x25f
        if (ArmCondition.NE) goto B19;
        goto B21;

    B12:
        goto B21;

    B13:

    B21:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureFilterSettingChangedEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B20;
        TailJumpIndirect(x2);

    B19:
        return;

    B20:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void OnSuccess(AssetManager.BundleElement _)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private UniTask SetFixture()
    {
        // Async MoveNext: 2072 bytes, 148 blocks, 52 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetPlantPreview x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetupLayoutCost x1
        // Async call: Sekai.Mysekai.Inventory.HashTagListView.Setup x1
        // Async call: Sekai.Mysekai.Inventory.RecycleLabel.Setup x1
        // Async call: Sekai.Mysekai.MysekaiFixtureTagUtility.CreateHashTagViewModels x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetGridSizeText x1
        // Async call: Sekai.Mysekai.SystemFixtureIcon.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: TMPro.TMP_Text.get_transform x2
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_activeSelf x2
        // Async call: UnityEngine.Transform.get_parent x2
        // Generated implementations: 2, 2084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetFixturePreview(MasterMysekaiFixture master)
    {
        // Async MoveNext: 2156 bytes, 148 blocks, 61 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprint x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x2
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupCanvasAsync x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 2168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetHashTagSE(SeType seType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void SetPlantPreview(MasterMysekaiFixture master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetMysekaiFixturePlantPreviewImage(/* … */);
        if (x0 == 0) goto B11;
        UI.UITextureLoader.Unload(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        UI.UITextureLoader.Load(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public UniTask Setup(int fixtureId, int cardId, bool isSpecialTraining, MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, Action onClose)
    {
        // Async MoveNext: 1000 bytes, 59 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.FixtureDescription.SetFixture x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetupFixtureBonus x1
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

    public UniTask Setup(int fixtureId, int textureId, MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, Action onClose)
    {
        // Async MoveNext: 988 bytes, 59 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.FixtureDescription.SetFixture x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetupFixtureBonus x1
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

    public UniTask SetupCanvas(int fixtureId, int cardId, int textureId, string characterName, bool isSpecialTraining, int canvasBonusValue, string cardName, Action onClose)
    {
        // Async MoveNext: 1456 bytes, 86 blocks, 36 conditional branches.
        // Async call: CP.TextUtility.FormatText x1
        // Async call: Sekai.Mysekai.FixtureDescription.SetFixture x1
        // Async call: Sekai.WordingManager.Get x1
        // Generated implementations: 2, 1468 bytes total.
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

    private void SetupFixtureBonus(MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus)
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
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupsById(/* … */);
        if (x0 == 0) goto B19;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;
        CharacterUtility.GetCharacterFullName(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B13:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        if (x19 == 0) goto B36;
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B21:
        if (w8 == 0) goto B34;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B29:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.GameObject.SetActive);

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupLayoutCost(MasterMysekaiFixture mysekaiFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiFixtureUtility.GetLayoutCostText(/* … */);
        if (x20 == 0) goto B12;
        TailJumpIndirect(x3);

    B9:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    private static bool TryGetSearchTargetType(out MysekaiFixtureFilteredData.SearchTargetType searchTargetType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x25f
        // cmp w0, #0x267
        // cmp w0, #0x25d
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
