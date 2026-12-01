// Sekai.TutorialManager
namespace Sekai;

class TutorialManager
{
    public TutorialManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void ChangeSeq(int seq)
    {
        return;
    }

    public void ChangeStatus(TutorialManager.Status status, bool executeAPI = true, Action onSuccess)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<TutorialManager.<>c__DisplayClass60_0>(/* … */);
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (w21 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TutorialManager.ExecuteTurorialAPI(/* … */);
        goto B9;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        // cmp w19, #0xb
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public UniTask CreateBootScreen()
    {
        // Async MoveNext: 3404 bytes, 205 blocks, 78 conditional branches.
        // Async call: AdjustManager.TrackEvent x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleNames.GetTutorialStoryVoiceBundleName x3
        // Async call: Sekai.ScreenManager.AddScreen x2
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.SoundManager.IsLoadedSoundBundle x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: Sekai.SoundManager.PlayBGM x3
        // Async call: Sekai.TutorialManager.ChangeStatus x2
        // Async call: Sekai.TutorialManager.PlayScenario x3
        // Async call: Sekai.TutorialManager.StartInGame x1
        // Async call: System.Action..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 7, 4060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UIPartsTutorialCursor CreateTutorialCursor(DisplayLayerType displayLayer, Vector3 worldPosition)
    {
        TutorialManager.DestroyTutorialCursor(/* … */);
        TutorialUtility.CreateTutorialCursor(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void DestroyTutorialCursor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void DisableHeader()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        ScreenLayerHeader.set_EnableButton(/* … */);
        ScreenLayerHeader.VisiblePlayerInfoCover(/* … */);
        TailCall(Sekai.ScreenLayerHeader.set_EnableBackUIScreen);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void EnableHeader()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        ScreenLayerHeader.set_EnableButton(/* … */);
        ScreenLayerHeader.VisiblePlayerInfoCover(/* … */);
        TailCall(Sekai.ScreenLayerHeader.set_EnableBackUIScreen);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void ExecuteEpisodeAPI(int episodeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<PostUserStoryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void ExecuteTurorialAPI(TutorialManager.Status status, Action<bool> onFinish)
    {
        // Generated implementations: 1, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<TutorialManager.<>c__DisplayClass52_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w8, #0xb
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        CallConstructor<PatchUserTutorialAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void HideUICover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void HighlightObject(string objectName, GameObject gameObject, DisplayLayerType displayLayer = (DisplayLayerType)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerObject(/* … */);
        if (x19 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        CallConstructor<TutorialManager.HighlightContent>(/* … */);
        if (x21 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x22 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x20 == 0) goto B15;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Transform.SetAsLastSibling);

    B15:
        UnresolvedCall();
    }

    public static void Initialize(TutorialManager.Status status)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B5:
        // cmp w19, #0xb
        if (ArmCondition.NE) goto B8;

    B6:
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B7:
        UnresolvedCall();
        // cmp w19, #0xb
        if (ArmCondition.EQ) goto B6;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    public void LowlightObject(string objectName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void LowlightObjectAll()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B13;

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B6;

    B13:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B27;

    B14:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x20 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        TutorialManager.LowlightObject(/* … */);
        goto B17;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B42;
        goto B42;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnExitStartScenario()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B18;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x20 == 0) goto B18;
        ScreenLayerHeader.ShowScreen(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B15:
        ScreenManager.FadeInLayer(/* … */);
        if (x8 == 0) goto B17;
        TailJumpIndirect(x2);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private static void OnFinishSkipTutorialAPI(APICore<UserTutorialRequest, SuiteUserCommonResponse> core)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SceneManager.RequestScene);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        TailCall(Sekai.TutorialManager.ChangeStatus);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void PlayScenario(int unitStoryEpisodeId, MenuScreenType backgroundTransitionScreen = (MenuScreenType)0, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterUnitStoryEpisode(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetUnitStoryScenarioBundleName(/* … */);
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        TutorialManager.PlayScenario(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void PlayScenario(string assetBundleName, string voiceBundleName, string scenarioId, MenuScreenType backgroundTransitionScreen = (MenuScreenType)0, Action onFinished)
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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B7:
        if (w8 == 0) goto B13;

    B8:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B14;
        goto B24;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B11:
        if (x23 == 0) goto B24;
        ScreenLayerHeader.HideScreen(/* … */);
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B14:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B24;
        ScreenLayerScenario.SetupScenario(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (w8 != 0) goto B29;
        goto B22;

    B28:
        UnresolvedCall();
        if (w8 == 0) goto B22;

    B29:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;

    B22:
        TailCall(Sekai.ScreenLayerScenario.SetMovieSkipEnable);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void ResetSeq()
    {
        return;
    }

    public DownloadConfirmDialog ShowDownloadDialog(Action onSelectOK)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;

    B3:
        if (x21 == 0) goto B9;

    B4:
        if (x20 != 0) goto B12;
        goto B14;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B14;

    B12:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        DownloadConfirmDialog.Setup(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public void ShowScenarioRewardDialog(Action onFinished)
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

    B2:
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B32;
        if (x24 == 0) goto B32;
        // cmp w8, #1
        if (x21 == 0) goto B18;
        if (ArmCondition.LT) goto B27;
        goto B9;

    B34:
        // cmp x26, x8
        if (ArmCondition.GE) goto B27;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B32;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B34;
        if (x27 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;

    B36:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.LT) goto B36;
        goto B34;

    B17:
        return;

    B18:
        if (ArmCondition.LT) goto B32;
        goto B38;

    B20:
        // cmp x19, x8
        if (ArmCondition.GE) goto B27;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B32;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B32;
        // cmp w9, #1
        if (ArmCondition.LT) goto B20;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();

    B27:
        if (x21 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UserDataManager.GetUnreadTopics(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UIUtility.ShowRewardDialog(/* … */);
        TailCall(Unresolved);

    B32:
        UnresolvedCall();
    }

    public void ShowUICover(DisplayLayerType displayLayer = (DisplayLayerType)2)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public static void SkipTutorial(TutorialManager.Status targetStatus, int seq)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<TutorialManager.<>c__DisplayClass49_0>(/* … */);
        if (x19 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        // cmp w8, #0xb
        if (ArmCondition.EQ) goto B6;
        // cmp w20, w8
        if (ArmCondition.LE) goto B15;

    B22:
        // cmp w8, w9
        if (ArmCondition.GE) goto B6;

    B23:
        // cmp w10, #4
        // cmp w8, #5
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 != 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B18;
        TutorialManager.ChangeStatus(/* … */);
        // cmp w20, #5
        // cmp w8, w9
        if (ArmCondition.LE) goto B23;
        goto B6;

    B27:
        UnresolvedCall();
        // cmp w8, #0xb
        if (ArmCondition.NE) goto B28;

    B6:
        return;

    B28:
        // cmp w20, w8
        if (ArmCondition.GT) goto B22;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(UnityEngine.Debug.Log);

    B18:
        UnresolvedCall();
    }

    public void StartInGame()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMusicAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B22;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<FreeLiveBootData>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.AddScreen(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public static TutorialManager.NavigatinType get_CurrentNavigation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static TutorialManager.Status get_CurrentStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static bool get_IsRequireDownloadSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #5
        return Result();
    }

    public static bool get_IsTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #0xb
        return Result();
    }

    public Action get_OnReceiveScenarioReward()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public static void set_CurrentNavigation(TutorialManager.NavigatinType value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    private static void set_CurrentStatus(TutorialManager.Status value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public void set_OnReceiveScenarioReward(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_Seq(int value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
