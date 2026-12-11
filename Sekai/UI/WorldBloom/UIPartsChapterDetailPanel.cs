// Sekai.UI.WorldBloom.UIPartsChapterDetailPanel
namespace Sekai.UI.WorldBloom;

class UIPartsChapterDetailPanel
{
    static UIPartsChapterDetailPanel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public UIPartsChapterDetailPanel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        UIPartsSpineCharacterViewer.Destroy(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UIPartsSpineCharacterViewer GetOrCreateSpineView(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B14;
        UIPartsSpineCharacterViewer.Initialize(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private string GetRankingText(long rankInChapter, bool isAggregate, UserRankingStatus rankingStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        // cmp w21, #2
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.WordingManager.Get);

    B6:
        if (w20 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.WordingManager.Get);

    B10:
        TailCall(Sekai.Utility.WorldBloomUtility.GetRankingValueText);
    }

    private void HideAllSpines()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask<Texture2D> LoadCharacterAlphabetNameTextureAsync(int characterId, CancellationToken ct)
    {
        // Async MoveNext: 1104 bytes, 39 blocks, 11 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task x1
        // Async call: Sekai.AssetBundleNames.GetCharacterNameAlphabetAssetBundleName x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(UIPartsChapterDetailPanel.ViewData viewData, UIPartsWorldBloomEventTopGroupViewModel.ChapterCountType chapterCountType, bool isFinale)
    {
        // Generated implementations: 1, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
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

    B40:
        UnresolvedCall();
        CallConstructor<UI.WorldBloom.UIPartsChapterDetailPanel.<>c__DisplayClass29_0>(/* … */);
        if (x23 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        ColorUtility.GetCharacterColor(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (w20 == 0) goto B11;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        goto B17;

    B11:
        if (x8 == 0) goto B35;
        UI.WorldBloom.UIPartsChapterDetailPanel.GetRankingText(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;

    B17:
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B35;
        _ = MasterGameCharacter.FullName;
        if (x24 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B35;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B35;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B35;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B35;
        UI.WorldBloom.UIPartsChapterDetailPanel.SetupDatePeriodText(/* … */);
        UI.WorldBloom.UIPartsChapterDetailPanel.HideAllSpines(/* … */);
        if (x8 == 0) goto B35;
        UI.WorldBloom.UIPartsChapterDetailPanel.SetupCharacterSpineView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Cysharp.Threading.Tasks.UniTask.Void(/* … */);
        if (x8 == 0) goto B35;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (x19 == 0) goto B35;
        UI.CustomButton.SetActive(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

    private void SetupCharacterSpineView(int characterId, string costumeBundleName, UIPartsWorldBloomEventTopGroupViewModel.ChapterCountType chapterCountType, bool isFinale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.WorldBloom.UIPartsChapterDetailPanel.GetOrCreateSpineView(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        AssetBundleNames.GetAreaSDName(/* … */);
        if (x24 == 0) goto B23;
        UIPartsSpineCharacterViewer.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #0
        // cmp w21, #0
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x20 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x19 == 0) goto B23;
        // cmp w21, #0
        TailCall(UnityEngine.Transform.set_localScale);

    B23:
        UnresolvedCall();
    }

    private void SetupDatePeriodText(DateTime startAt, DateTime endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B5:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<int> get_OnSupportUnitButton()
    {
        return Result();
    }

    private int get_SelectedChapterNo()
    {
        return Result();
    }

    public void set_OnSupportUnitButton(Action<int> value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedChapterNo(int value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 2.
}
