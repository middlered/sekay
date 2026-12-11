// Sekai.ScenarioPlayer
namespace Sekai;

class ScenarioPlayer
{
    static ScenarioPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public ScenarioPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<Scenario.ScenarioPlayerData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddBusyLayoutCharacter(int character2dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private UniTask AddMusicVideoScene()
    {
        // Async MoveNext: 1428 bytes, 86 blocks, 35 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: CP.SystemUtility.DelayInboke x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScenarioPlayer.CleanUpMainScene x1
        // Async call: Sekai.SceneManager.AddScene x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 4, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int AdjustBookmarkSeaquenceId(int sequenceId)
    {
        // cmp w1, #1
        if (ArmCondition.LT) goto B26;
        if (x10 == 0) goto B38;
        if (x9 == 0) goto B38;
        // cmp w8, w1
        // cmp w1, w8
        if (ArmCondition.HS) goto B39;
        if (x11 == 0) goto B38;
        // cmp w12, #6
        if (ArmCondition.EQ) goto B10;
        // cmp w12, #1
        if (ArmCondition.NE) goto B14;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B26;
        if (ArmCondition.MI) goto B26;
        goto B45;

    B10:
        if (x12 == 0) goto B38;
        // cmp w11, w13
        if (ArmCondition.HS) goto B39;
        if (x11 == 0) goto B38;
        // cmp w11, #8
        if (ArmCondition.EQ) goto B26;

    B14:
        if (ArmCondition.MI) goto B27;
        goto B42;

    B16:
        // cmp w14, #1
        if (ArmCondition.EQ) goto B26;

    B17:
        // cmp w1, #0
        if (ArmCondition.LE) goto B27;

    B42:
        // cmp w11, w8
        if (ArmCondition.HS) goto B39;
        if (x13 == 0) goto B38;
        // cmp w14, #6
        if (ArmCondition.NE) goto B16;
        if (x14 == 0) goto B38;
        // cmp w13, w15
        if (ArmCondition.HS) goto B39;
        if (x13 == 0) goto B38;
        // cmp w13, #8
        if (ArmCondition.NE) goto B17;

    B26:
        return Result();

    B27:
        return Result();

    B44:
        // cmp w12, #0
        if (ArmCondition.LE) goto B26;

    B45:
        // cmp w10, w8
        if (ArmCondition.HS) goto B39;
        if (x13 == 0) goto B38;
        // cmp w14, #1
        if (ArmCondition.NE) goto B44;

    B48:
        // cmp w13, w1
        if (ArmCondition.GT) goto B44;
        // cmp w8, w13
        if (ArmCondition.EQ) goto B39;
        if (x14 == 0) goto B38;
        // cmp w14, #1
        if (ArmCondition.NE) goto B48;
        return Result();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private void AppearCharacter(int characterId, ScenarioCharacterLayout.Side appearSide, float offsetX, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B14;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        ScenarioPlayer.GetScenarioCharacterTransformData(/* … */);
        if (x21 == 0) goto B14;
        if (w8 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B26;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        Live2D.ScenarioModelView.SetTransformData(/* … */);
        Live2D.Live2DModelView<object>.SetOpacity(/* … */);
        Live2D.Live2DModelView<object>.FadeOpacity(/* … */);
        Live2D.ScenarioModelView.SetAmbientColor(/* … */);
        Live2D.ScenarioModelView.set_CurrentDisplayStatus(/* … */);
        Live2D.ScenarioModelView.VisibleScenarioEffect(/* … */);
        goto B13;

    B8:
        Live2D.ScenarioModelView.set_CurrentDisplayStatus(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;

    B26:
        ScenarioPlayer.CharacterMoveTo(/* … */);
        goto B13;

    B12:
        CP.SystemUtility.SafeCallback(/* … */);

    B13:
        ScenarioPlayer.AttachModelEffect(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void AttachBgCover(float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B11;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ColorFader.Play);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.ColorFader.Set);

    B13:
        UnresolvedCall();
    }

    public void AttachBgCover(float duration, Color color)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        // fcmp s12, #0.0
        if (ArmCondition.LS) goto B11;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ColorFader.Play);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.ColorFader.Set);

    B13:
        UnresolvedCall();
    }

    public void AttachModelEffect(ScenarioModelView.ModelEffectType effectType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        // cmp w20, #1
        if (ArmCondition.LE) goto B61;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B28;
        // cmp w20, #4
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B46;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        goto B8;

    B58:
        // cmp w20, w8
        if (ArmCondition.GE) goto B45;

    B8:
        if (x0 == 0) goto B46;
        // cmp w9, #2
        if (ArmCondition.NE) goto B58;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);
        goto B58;

    B61:
        if (w20 == 0) goto B4;
        // cmp w20, #1
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B46;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        goto B16;

    B63:
        Live2D.Live2DShadeTreeController.SetMaskOffset(/* … */);

    B15:
        // cmp w21, w8
        if (ArmCondition.GE) goto B45;

    B16:
        if (x0 == 0) goto B46;
        // cmp w9, #2
        if (ArmCondition.NE) goto B15;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x20 != 0) goto B63;

    B46:
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B46;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        goto B25;

    B24:
        // cmp w20, w8
        if (ArmCondition.GE) goto B45;

    B25:
        if (x0 == 0) goto B46;
        // cmp w9, #2
        if (ArmCondition.NE) goto B24;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);
        goto B24;

    B28:
        if (x0 == 0) goto B46;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        goto B33;

    B32:
        // cmp w21, w8
        if (ArmCondition.GE) goto B45;

    B33:
        if (x0 == 0) goto B46;
        // cmp w9, #2
        if (ArmCondition.NE) goto B32;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x20 == 0) goto B46;
        Live2D.Live2DCloudController.SetOffset(/* … */);
        goto B32;

    B4:
        if (x0 == 0) goto B46;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;

    B42:
        if (x0 == 0) goto B46;
        Live2D.ScenarioModelView.DetachEffect(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B42;

    B45:
        return;
    }

    public void AttachModelEffect(ScenarioModelView.ModelEffectType effectType, int character2dId, float intensity = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();

    B42:
        if (x22 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B52;
        if (x0 == 0) goto B20;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (w19 == 0) goto B11;
        // cmn w8, #3
        if (ArmCondition.HI) goto B18;
        // cmp w19, #7
        if (ArmCondition.NE) goto B52;
        if (x0 == 0) goto B20;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);
        if (x0 == 0) goto B20;
        Live2D.Live2DBlurController.SetBlurIntensity(/* … */);
        goto B52;

    B11:
        if (x0 == 0) goto B20;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B15:
        if (x0 == 0) goto B20;
        Live2D.ScenarioModelView.DetachEffect(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B15;
        goto B52;

    B18:
        if (x0 == 0) goto B20;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);

    B52:
        return;

    B20:
        UnresolvedCall();
    }

    private void AttachScenarioEffectToCharacter(int character2dId, string assetBundleName, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        if (x24 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x0 == 0) goto B7;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (x0 == 0) goto B8;
        Live2D.ScenarioModelView.AttachModelScenarioEffect(/* … */);

    B41:
        return;

    B42:
        UnresolvedCall();
        goto B19;

    B6:
        UnresolvedCall();
        goto B19;

    B7:
        UnresolvedCall();
        goto B19;

    B8:
        UnresolvedCall();
        goto B19;
        goto B13;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogException(/* … */);
        goto B41;

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AttachSceneData(ScenarioSceneData sceneData)
    {
        UnresolvedCall();
        TailCall(Sekai.ScenarioPlayer.Init);
    }

    private void Awake()
    {
        // Generated implementations: 1, 52 bytes total.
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserStoryLogSetting>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 != 0) goto B44;

    B16:
        UnresolvedCall();

    B17:

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B20:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B24;
        goto B35;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        ScenarioCharacterLayoutMap.Initialize(/* … */);
        if (x0 == 0) goto B35;
        _ = ColorFader.IsFoundFadeTarget;
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x0 == 0) goto B35;
        ColorFader.FindFadeTarget(/* … */);

    B30:
        if (x0 == 0) goto B35;
        _ = ColorFader.IsFoundFadeTarget;
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B35;
        ColorFader.FindFadeTarget(/* … */);

    B34:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

    private void BgLayerAlphaFade(float target, float duration, Action onFinished)
    {
        // Generated implementations: 3, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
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

    B12:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass347_0>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void ChangeCurrentPlayMode()
    {
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        ScenarioPlayer.SwapHideUI(/* … */);
        if (x8 == 0) goto B9;

    B14:
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;
        ScenarioPlayer.OnClickSkipMode(/* … */);
        if (x8 == 0) goto B9;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.ScenarioPlayer.OnClickAutoMode);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void ChangeLayoutFacial(ScenarioSnippetCharacterLayout layoutData, bool isForce)
    {
        if (x1 == 0) goto B7;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B7;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (w19 == 0) goto B6;
        TailCall(Sekai.ScenarioPlayer.ChangeModelFacialForce);

    B6:
        TailCall(Sekai.ScenarioPlayer.ChangeModelFacial);

    B7:
        UnresolvedCall();
    }

    private void ChangeModelFacial(ScenarioModelView chara, string facialName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailJumpIndirect(x2);

    B6:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailJumpIndirect(x3);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void ChangeModelFacialForce(ScenarioModelView chara, string facialName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        System.String.Concat(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Debug.LogWarning(/* … */);
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailJumpIndirect(x2);

    B8:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B12;
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailJumpIndirect(x3);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void CharacterMoveTo(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<CharacterMoveToCoroutine>d__317>(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    private IEnumerator CharacterMoveToCoroutine(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, Action onFinished)
    {
        // Generated implementations: 6, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<CharacterMoveToCoroutine>d__317>(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void CheckAndChangeCostume(int characterId, string costumeType)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass237_0>(/* … */);
        if (x23 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B52;
        if (x0 == 0) goto B15;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B52;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        ScenarioCharacterResourceSet.GetResourceKey(/* … */);
        if (x0 == 0) goto B15;
        ScenarioLive2dResourceManager.IsLoadedAndInstantiateCharacter(/* … */);
        if (w0 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B15;
        Live2D.Live2DModelView<object>.FadeOpacity(/* … */);
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        ScenarioLive2dResourceManager.Unload(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);

    B52:
        return;

    B15:
        UnresolvedCall();
    }

    private bool CheckAutoModeTalkNext()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B30;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return Result();

    B15:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B29;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B21;

    B20:
        // cmp w20, w8
        if (ArmCondition.GE) goto B28;

    B21:
        if (x22 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B29;
        _ = Live2D.ScenarioModel.IsMotionLoop;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B20;
        if (x0 == 0) goto B29;
        _ = Live2D.ScenarioModel.IsMotionFinished;
        if (w0 != 0) goto B20;
        goto B14;

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CleanUpMainScene()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x20 == 0) goto B15;
        ScreenLayerTouchEffect.EndAllEffect(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.FadeStopSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.StopBGM(/* … */);
        ScenarioPlayer.CleanupSounds(/* … */);
        TailCall(Sekai.ScenarioPlayer.CleanUpMemory);

    B15:
        UnresolvedCall();
    }

    private void CleanUpMemory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.ClearUnloadIgnoreSoundBundle(/* … */);
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        if (w8 == 0) goto B6;
        CP.ExpandableCacheBase.CleanupAll(/* … */);
        if (w8 == 0) goto B7;

    B5:
        System.GC.Collect(/* … */);
        System.GC.WaitForPendingFinalizers(/* … */);
        TailCall(System.GC.Collect);

    B6:
        UnresolvedCall();
        CP.ExpandableCacheBase.CleanupAll(/* … */);
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        goto B5;

    B8:
        UnresolvedCall();
    }

    private void CleanupEffectObject()
    {
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x0 == 0) goto B8;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        Live2D.ScenarioModelView.DetachEffectAll(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
        goto B21;

    B8:
        UnresolvedCall();
        goto B21;

    B9:
        UnresolvedCall();
        goto B21;
        goto B15;
        goto B15;
        goto B15;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(CP.LogUtility.LogException);

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CleanupSounds()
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
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        SoundManager.StopSE(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        BGMPlayer.set_AisacVolume(/* … */);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CloseDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScenarioMenu.Close);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void CloseWithoutAnimation()
    {
        if (x19 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);

    B14:
        UnresolvedCall();
    }

    private void CreateAndSetupTalkLogWindow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B17;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B17:
        ScreenManager.InstantiateDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TalkLogWindowDialog.Initialize(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x8 == 0) goto B15;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B15;
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
    }

    private string CreateFinalSerifBody(string bodyText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B14;
        TailCall(System.String.Replace);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public void CreateFirstLayout(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<CreateFirstLayoutCoroutine>d__307>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    private IEnumerator CreateFirstLayoutCoroutine(Action onFinished)
    {
        // Generated implementations: 7, 2084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<CreateFirstLayoutCoroutine>d__307>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void DebugAllSkip()
    {
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B4;

    B4:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        TailCall(Sekai.ScenarioPlayer.ExecuteAllSkip);

    B7:
        UnresolvedCall();
    }

    public UniTask<Dictionary<int, ScenarioSnippetTalk>> DebugGetTalkDatas()
    {
        // Async MoveNext: 1452 bytes, 74 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 6, 1776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DebugRefreshScenarioData()
    {
        TailCall(Unresolved);
    }

    private void DestroyExecuter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void DestroyObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        ScenarioPlayer.CleanupEffectObject(/* … */);
        ScenarioPlayer.DestroySideFadePlayer(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B14;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B14:
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B18:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (w8 != 0) goto B16;
        goto B15;

    B21:
        UnresolvedCall();
    }

    private void DestroySideFadePlayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B11:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void DetachBgCover(float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B12;
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B9;
        TailCall(Sekai.ColorFader.Play);

    B9:
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    public void DetachModelEffect()
    {
        if (x0 == 0) goto B7;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        Live2D.ScenarioModelView.DetachEffect(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void DetachScenarioEffectToCharacter(int character2dId)
    {
        if (x21 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x0 == 0) goto B7;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (x0 == 0) goto B8;
        Live2D.ScenarioModelView.DetachEffectAll(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();
        goto B18;

    B6:
        UnresolvedCall();
        goto B18;

    B7:
        UnresolvedCall();
        goto B18;

    B8:
        UnresolvedCall();
        goto B18;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogException(/* … */);
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DisposeAssetBundleForMemoryLeakFix(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B4;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B7:
        UnresolvedCall();
    }

    public void EnabledBookMarkButton(bool enabled)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void ExecuteAllSkip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScenarioPlayer.Stop(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B12;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B15;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        if (x0 == 0) goto B20;
        ScenarioTelopPlayer.Hide(/* … */);
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B13:
        if (x0 == 0) goto B20;
        CallIndirect(x9);

    B15:
        ScenarioPlayer.ReleaseMovie(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        SoundManager.Resume(/* … */);
        ScenarioPlayer.StopScenarioEffectAll(/* … */);
        ScenarioPlayer.CleanupSounds(/* … */);
        ScenarioPlayer.DestroyObjects(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        AdjustManager.TrackEvent(/* … */);
        ScenarioPlayer.ExecuteStoryLog(/* … */);
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.MonoBehaviour.StopAllCoroutines);

    B20:
        UnresolvedCall();
    }

    private void ExecuteStoryLog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        if (x9 == 0) goto B17;
        if (x9 == 0) goto B7;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp x9, #0
        if (x9 == 0) goto B12;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        UnresolvedCall();
        CallConstructor<UserStoryLogSetting>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    private bool ExistsActionTypeAhead(ScenarioSnippet.ActionType actionType)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B11;
        if (x11 == 0) goto B11;
        // cmp w8, w9

    B4:
        if (ArmCondition.LO) goto B9;
        // cmp w8, w9
        if (ArmCondition.HS) goto B12;
        if (x12 == 0) goto B11;
        // cmp w12, w1
        if (ArmCondition.NE) goto B4;

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void FinishLoadBgAfterProcess(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScenarioPlayer.IsSimpleBg(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B6:
        if (x8 == 0) goto B21;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B15;
        if (w9 != 0) goto B20;
        if (x0 == 0) goto B21;
        goto B27;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B13:
        if (x0 == 0) goto B21;
        TailCall(Sekai.ScenarioLive2dResourceManager.SetAmbientColor);

    B15:
        if (x0 == 0) goto B21;
        goto B27;

    B17:
        if (x0 == 0) goto B21;

    B27:
        ScenarioLive2dResourceManager.SetAmbientColor(/* … */);
        if (x8 == 0) goto B21;

    B20:
        TailCall(Sekai.ScenarioPlayer.AttachModelEffect);

    B21:
        UnresolvedCall();
    }

    private void FinishSnippet(ScenarioSnippet snippet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Debug.LogError);

    B9:
        UnresolvedCall();
    }

    private int GetNextMovieSequenceId(ScenarioSnippetSpecialEffect.SpecialEffectType effectType)
    {
        if (x9 == 0) goto B14;
        if (x8 == 0) goto B15;
        if (x11 == 0) goto B15;
        if (ArmCondition.LE) goto B14;
        // cmp x0, x12
        goto B20;

    B19:
        if (ArmCondition.EQ) goto B14;

    B20:
        // cmp w12, w10
        if (ArmCondition.EQ) goto B16;
        if (x13 == 0) goto B15;
        // cmp w14, #6
        if (ArmCondition.NE) goto B19;
        if (x14 == 0) goto B15;
        // cmp w13, w15
        if (ArmCondition.HS) goto B16;
        if (x13 == 0) goto B15;
        // cmp w13, w1
        if (ArmCondition.NE) goto B19;

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private Material GetOrCreateDollyZoomMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B10:
        if (w8 == 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    private ScenarioCharacterTransformData GetScenarioCharacterTransformData(ScenarioCharacterLayout.Side side, float offsetX)
    {
        if (x0 == 0) goto B19;
        ScenarioCharacterLayoutMap.FindBy(/* … */);
        // cmp w21, #6
        if (ArmCondition.GT) goto B39;
        // cmp w21, #3
        if (ArmCondition.GT) goto B43;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B3;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B3;
        goto B71;

    B39:
        // cmp w21, #9
        if (ArmCondition.GT) goto B47;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B24;
        // cmp w21, #8
        if (ArmCondition.EQ) goto B3;
        // cmp w21, #9
        if (ArmCondition.NE) goto B71;

    B3:
        if (x0 == 0) goto B19;
        ScenarioCharacterLayoutMap.FindBy(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B68;
        goto B71;

    B43:
        // cmp w21, #4
        if (ArmCondition.EQ) goto B66;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B24;
        // cmp w21, #6
        if (ArmCondition.NE) goto B71;
        if (x0 == 0) goto B19;
        goto B70;

    B47:
        // cmp w21, #0xa
        if (ArmCondition.EQ) goto B66;
        // cmp w21, #0xb
        if (ArmCondition.EQ) goto B24;
        // cmp w21, #0xc
        if (ArmCondition.NE) goto B71;

    B24:
        if (x0 == 0) goto B19;
        ScenarioCharacterLayoutMap.FindBy(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B68;
        goto B71;

    B66:
        if (x0 == 0) goto B19;
        ScenarioCharacterLayoutMap.FindBy(/* … */);
        // cmp w8, #4
        if (ArmCondition.HI) goto B71;

    B68:
        if (x0 == 0) goto B19;
        ScenarioCharacterLayoutMap.FindBy(/* … */);
        goto B71;

    B5:
        if (x0 == 0) goto B19;

    B70:
        ScenarioCharacterLayoutMap.FindBy(/* … */);

    B71:
        return Result();

    B19:
        UnresolvedCall();
    }

    private ScenarioPlayer.SnippetParam GetSnippetParam(ScenarioSnippet snippet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void HideBackground()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B16:
        if (w9 == 0) goto B19;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B11:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B17;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void HideBgLayer(float duration, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B5;
        ScenarioPlayer.BgLayerAlphaFade(/* … */);
        return;

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void HideCharacter(int characterId, float delay, Action onFinished)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass313_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Live2D.Live2DModelView<object>.FadeOpacity);

    B7:
        TailCall(CP.SystemUtility.SafeCallback);

    B8:
        UnresolvedCall();
    }

    private void HideMenuAndMenuButton(bool immediately = false)
    {
        ScenarioPlayer.HideMenuButton(/* … */);
        if (x21 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s3, #0.0
        if (ArmCondition.LE) goto B20;
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioMenu.Close);

    B20:
        return;

    B5:
        UnresolvedCall();
    }

    public void HideMenuAndShowMenuButton(bool immediately = false)
    {
        ScenarioPlayer.ShowMenuButton(/* … */);
        if (x21 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s3, #0.0
        if (ArmCondition.LE) goto B20;
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScenarioMenu.Close);

    B20:
        return;

    B5:
        UnresolvedCall();
    }

    private void HideMenuButton(bool immediately = false)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B8:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B9:
        UnresolvedCall();
    }

    private void HideSpecialBackgroundVisual(GameObject backgroundObj, ScenarioBackgroundMovie backgroundMovie)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x21 == 0) goto B27;
        ScenarioBackgroundMovie.HideVisual(/* … */);
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if (x20 == 0) goto B27;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;

    B14:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B14;
        goto B27;

    B18:
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        System.Array.Clear(/* … */);
        goto B22;

    B21:

    B22:
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;

    B24:
        // cmp w20, w8
        if (ArmCondition.GE) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 != 0) goto B24;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        if (w0 == 0) goto B31;
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        System.Array.Clear(/* … */);
        return;

    B31:
        return;
    }

    public void HideTalkLogWindow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        TailJumpIndirect(x2);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void Init()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B77;
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B77;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        ScenarioPlayer.DestroyObjects(/* … */);
        if (x0 == 0) goto B77;
        ScenarioLive2dResourceManager.SetAmbientColor(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        ScenarioStudioCamera.DetachEffect(/* … */);
        ScenarioPlayer.InitializeMenu(/* … */);
        if (x20 == 0) goto B77;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B77;
        CallIndirect(x9);
        ScenarioPlaceInfo.Reset(/* … */);
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B77;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B22:
        if (w8 == 0) goto B37;

    B23:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B38;

    B24:
        ScenarioPlayer.CreateAndSetupTalkLogWindow(/* … */);
        if (w8 == 0) goto B40;

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;

    B26:
        if (w8 == 0) goto B43;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B84;
        goto B46;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B30:
        if (x0 == 0) goto B77;
        TalkWindow.Init(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<TalkWindow.CheckAutoModeTalkNextHandler>(/* … */);
        if (x22 == 0) goto B77;
        UnresolvedCall();
        if (x8 == 0) goto B77;
        if (x9 == 0) goto B77;
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B24;

    B38:
        if (x0 == 0) goto B77;
        TalkLogWindowDialog.ResetCells(/* … */);
        if (w8 != 0) goto B25;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B41:
        if (x0 == 0) goto B77;
        ScenarioTelopPlayer.Initialize(/* … */);
        if (w8 != 0) goto B27;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B84:
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        UnresolvedCall();

    B46:
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        goto B48;

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B56:
        if (x20 == 0) goto B77;
        UnresolvedCall();
        if (w0 == 0) goto B60;
        // cmp w2, #1
        if (ArmCondition.LT) goto B61;
        System.Array.Clear(/* … */);
        goto B61;

    B60:

    B61:
        if (x0 == 0) goto B63;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B63:
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x0 == 0) goto B77;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B94;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B94:
        if (x0 == 0) goto B96;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B96:
        if (x0 == 0) goto B98;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B98:
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B77;
        _ = UnityEngine.Transform.parent;
        if ((w8 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();

    B102:
        if (x0 == 0) goto B77;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B77;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        ScenarioStudioCamera.CameraMove(/* … */);
        if (x0 == 0) goto B74;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B74:
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        return;

    B77:
        UnresolvedCall();
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B56;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InitBackground()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B20:
        ScenarioPlayer.ReleaseAndDestroySpecialBackgroundAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B14:
        return;

    B16:
        UnresolvedCall();
    }

    private void InitCharacterIfNoneApper(ScenarioModelView chara)
    {
        if (x1 == 0) goto B8;
        if (w8 == 0) goto B7;
        return;

    B7:
        TailCall(Sekai.Live2D.ScenarioModelView.set_CurrentDisplayStatus);

    B8:
        UnresolvedCall();
    }

    public void InitCurrentPlayMode()
    {
        if (x8 == 0) goto B5;
        ScenarioPlayer.ShowMenuButton(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void InitEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    private void InitEffectLayer()
    {
        ScenarioPlayer.CleanupEffectObject(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.LogUtility.LogException);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeMenu()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B3:
        return;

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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        ScenarioMenu.SetCallback(/* … */);
        ScenarioMenu.SetView(/* … */);
        if (x19 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);

    B9:
        UnresolvedCall();
    }

    private void InitializeMovie()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void InitializeTalkLogWindow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScenarioPlayer.CreateAndSetupTalkLogWindow);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.TalkLogWindowDialog.ResetCells);

    B8:
        UnresolvedCall();
    }

    public bool IsAllSkip()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsBookmarkableSnippet(ScenarioSnippet snippet)
    {
        if (x1 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #6
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        if (x8 == 0) goto B10;
        // cmp w8, #8
        if (ArmCondition.NE) goto B9;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private bool IsSimpleBg()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Object.op_Equality);

    B10:
        UnresolvedCall();
    }

    private UniTask JumpBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService selectedBookMarkService)
    {
        // Async MoveNext: 1820 bytes, 126 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.SaveToStorage x1
        // Async call: Sekai.MasterDataManager.GetMasterEventStoryEpisode x1
        // Async call: Sekai.MasterDataManager.GetMasterUnitStoryEpisode x1
        // Async call: Sekai.ScenarioPlayer.ExecuteAllSkip x1
        // Async call: Sekai.ScenarioPlayer.OnClickConsecutivePlay x1
        // Async call: Sekai.ScenarioUtility.CanPlayNextStory x1
        // Async call: Sekai.ScenarioUtility.GetBookMarkEpisodeInfo x1
        // Async call: Sekai.ScenarioUtility.GetEpisodeInfo x2
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
        // Generated implementations: 2, 1832 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void LoadLayoutBackGround(ScenarioCueData cueData)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass358_0>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.SetScreenCoverDirect(/* … */);
        if (x8 == 0) goto B14;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetScenarioBackgroundName(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScenarioPlayer.ShowBackground);

    B14:
        UnresolvedCall();
    }

    private List<ScenarioModelView> LoadLayoutCharacter(ScenarioCueData cueData)
    {
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B308;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B308:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B311;
        if (x21 == 0) goto B269;

    B310:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B265:
        if (x9 == 0) goto B266;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B271;
        if (ArmCondition.NE) goto B9;

    B266:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B312;
        goto B166;

    B311:
        UnresolvedCall();
        if (x21 != 0) goto B310;

    B269:
        if (w9 != 0) goto B270;
        UnresolvedCall();

    B270:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B265;

    B16:
        UnresolvedCall();

    B271:
        CallIndirect(x9);
        if (x0 == 0) goto B166;

    B312:
        goto B314;

    B313:
        if (x25 == 0) goto B166;

    B314:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B211;
        if (x25 == 0) goto B170;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B169;
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B167;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B319;
        if (x28 != 0) goto B322;
        goto B42;

    B319:
        UnresolvedCall();
        if (x28 != 0) goto B322;

    B42:
        if (w9 != 0) goto B321;
        UnresolvedCall();

    B321:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B322:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B313;
        if (x27 == 0) goto B173;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B172;
        if (x21 == 0) goto B171;
        if ((w8 & (1UL << 0)) != 0) goto B327;
        UnresolvedCall();

    B327:
        if (x0 == 0) goto B171;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B329;

    B50:
        ScenarioPlayer.AttachModelEffect(/* … */);

    B329:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if ((w9 & (1UL << 0)) != 0) goto B272;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B56;
        goto B331;

    B272:
        if ((w9 & (1UL << 0)) != 0) goto B331;

    B56:
        UnresolvedCall();

    B331:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B115;
        ScenarioPlayer.CheckAndChangeCostume(/* … */);
        if (x0 == 0) goto B116;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (x0 == 0) goto B113;
        if (x0 == 0) goto B114;
        Live2D.Live2DModel.set_IsRender(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (x0 == 0) goto B119;
        Live2D.ScenarioModel.ChangeMotionForce(/* … */);

    B64:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;
        if (x0 == 0) goto B118;
        CallIndirect(x9);

    B67:
        if (x8 == 0) goto B112;
        if (x8 == 0) goto B329;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B333;
        UnresolvedCall();
        UnresolvedCall();

    B333:
        if (x27 == 0) goto B117;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x0 == 0) goto B117;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B77;
        if (x0 == 0) goto B117;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (x0 == 0) goto B117;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);

    B77:
        if (x8 == 0) goto B121;
        if (x4 == 0) goto B122;
        if (x9 == 0) goto B123;
        if (x9 == 0) goto B125;
        // cmp w8, w10
        if (ArmCondition.HS) goto B124;
        ScenarioPlayer.AttachScenarioEffectToCharacter(/* … */);
        goto B329;

    B83:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B91;
        if ((w8 & (1UL << 0)) != 0) goto B339;
        UnresolvedCall();
        UnresolvedCall();

    B339:
        if (x21 == 0) goto B120;
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x0 == 0) goto B120;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B329;
        if (x0 == 0) goto B120;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (x0 == 0) goto B120;
        Live2D.ScenarioModelView.AttachEffect<object>(/* … */);
        goto B329;

    B91:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B96;
        if (x8 == 0) goto B126;
        if (x8 == 0) goto B127;
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        ScenarioPlayer.AttachModelEffect(/* … */);
        goto B329;

    B96:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B329;
        ScenarioPlayer.AttachModelEffect(/* … */);
        ScenarioPlayer.DetachScenarioEffectToCharacter(/* … */);
        goto B329;

    B98:

    B345:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x27 != 0) goto B174;
        // cmp w21, #0xf
        if (ArmCondition.EQ) goto B102;
        if (w21 != 0) goto B211;

    B102:
        if (x0 == 0) goto B175;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        // cmp w8, #2
        if (ArmCondition.HS) goto B349;
        ScenarioPlayer.LockCharacterDepth(/* … */);
        ScenarioPlayer.SetCharacterDepth(/* … */);
        goto B107;

    B349:
        // cmp w28, #3
        if (ArmCondition.NE) goto B107;
        ScenarioPlayer.ResetCharacterDepth(/* … */);

    B107:
        // cmp w8, #2
        if (ArmCondition.NE) goto B110;
        if (x8 == 0) goto B176;
        ScenarioPlayer.AppearCharacter(/* … */);
        goto B313;

    B110:
        if (x0 == 0) goto B177;
        UnresolvedCall();
        goto B313;

    B112:
        UnresolvedCall();
        goto B178;

    B113:
        UnresolvedCall();
        goto B178;

    B114:
        UnresolvedCall();
        goto B178;

    B115:
        UnresolvedCall();
        goto B178;

    B116:
        UnresolvedCall();
        goto B178;

    B117:
        UnresolvedCall();
        goto B178;

    B118:
        UnresolvedCall();
        goto B178;

    B119:
        UnresolvedCall();
        goto B178;

    B120:
        UnresolvedCall();
        goto B178;

    B121:
        UnresolvedCall();
        goto B178;

    B122:
        UnresolvedCall();
        goto B178;

    B123:
        UnresolvedCall();
        goto B178;

    B124:
        UnresolvedCall();
        goto B178;

    B125:
        UnresolvedCall();
        goto B178;

    B126:
        UnresolvedCall();
        goto B178;

    B127:
        UnresolvedCall();
        goto B178;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;

    B350:
        // cmp w27, #1
        if (ArmCondition.NE) goto B179;
        UnresolvedCall();
        UnresolvedCall();
        goto B345;

    B166:
        UnresolvedCall();
        goto B178;

    B167:
        UnresolvedCall();
        goto B178;

    B168:
        UnresolvedCall();
        goto B178;

    B169:
        UnresolvedCall();
        goto B178;

    B170:
        UnresolvedCall();
        goto B178;

    B171:
        UnresolvedCall();
        goto B178;

    B172:
        UnresolvedCall();
        goto B178;

    B173:
        UnresolvedCall();
        goto B178;

    B174:
        UnresolvedCall();
        goto B178;

    B175:
        UnresolvedCall();
        goto B178;

    B176:
        UnresolvedCall();
        goto B178;

    B177:
        UnresolvedCall();

    B178:

    B179:
        UnresolvedCall();
        goto B351;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;
        goto B208;

    B208:

    B351:
        // cmp w27, #1
        if (ArmCondition.NE) goto B222;
        UnresolvedCall();
        UnresolvedCall();

    B211:
        if (x20 == 0) goto B219;
        if (x9 == 0) goto B216;

    B214:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B217;
        if (ArmCondition.NE) goto B214;

    B216:
        UnresolvedCall();
        goto B218;

    B217:

    B218:
        CallIndirect(x8);

    B219:
        if (x0 != 0) goto B221;
        return Result();

    B221:
        UnresolvedCall();

    B222:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadLayoutEffect(ScenarioCueData cueData)
    {
        // Generated implementations: 2, 8 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B83;
        if (x8 == 0) goto B83;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w9, #2
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        goto B12;

    B9:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;

    B12:
        ScenarioStudioCamera.AttachEffect(/* … */);
        if (x8 == 0) goto B83;

    B13:
        if (x8 == 0) goto B25;
        // cmp w8, #0x15
        // ccmp w8, #4, #4, ne
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B83;
        goto B96;

    B19:
        // cmp w8, #2
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B83;

    B96:
        ColorFader.Set(/* … */);

    B25:
        if (x8 == 0) goto B83;
        if (x9 == 0) goto B28;
        ScenarioPlayer.ScreenShakeInfinity(/* … */);
        if (x8 == 0) goto B83;

    B28:
        if (x9 == 0) goto B31;
        if (x0 == 0) goto B83;
        TalkWindow.ShakeWindow(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B83;

    B31:
        if (x0 == 0) goto B83;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B98:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B80;
        if (x8 == 0) goto B81;
        if (x9 == 0) goto B79;
        // cmp w10, w11
        if (ArmCondition.HS) goto B78;
        ScenarioPlayer.PlayScenarioEffect(/* … */);
        goto B33;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        if (x8 == 0) goto B83;
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B63;
        if (x8 == 0) goto B83;
        if (x9 == 0) goto B83;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B83;
        if (w8 == 0) goto B102;
        if (x22 == 0) goto B103;

    B56:
        if (x21 != 0) goto B105;
        goto B83;

    B102:
        UnresolvedCall();
        if (x22 != 0) goto B56;

    B103:
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B83;

    B105:
        ScenarioStudioCamera.CameraMove(/* … */);

    B63:
        if (x8 == 0) goto B83;
        // fcmp s8, s0
        if (ArmCondition.EQ) goto B113;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        if (w9 == 0) goto B109;
        if (x1 == 0) goto B110;

    B108:
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x8 != 0) goto B113;
        goto B83;

    B109:
        UnresolvedCall();
        if (x1 != 0) goto B108;

    B110:
        if (w10 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x8 == 0) goto B83;

    B113:
        // cmp w8, #1
        if (ArmCondition.NE) goto B126;
        if (w9 == 0) goto B129;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B130;

    B124:
        if (x0 != 0) goto B131;
        goto B83;

    B126:
        if (w9 == 0) goto B148;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B132;
        goto B149;

    B129:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B124;

    B130:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B131:
        CallIndirect(x9);

    B132:
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.parent;
        if ((w8 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();

    B136:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B83;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B142;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B145;
        if (ArmCondition.VS) goto B145;

    B142:
        ScenarioPlayer.GetOrCreateDollyZoomMaterial(/* … */);
        if (w8 == 0) goto B155;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B156;
        goto B172;

    B145:
        if (w8 == 0) goto B161;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B162;
        goto B172;

    B148:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B132;

    B149:
        if (x0 == 0) goto B83;
        CallIndirect(x9);
        if (w9 != 0) goto B152;
        UnresolvedCall();

    B152:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B132;
        if (x0 == 0) goto B83;
        CallIndirect(x9);
        goto B132;

    B155:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B172;

    B156:
        if (x8 == 0) goto B83;
        if (x21 == 0) goto B83;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B83;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B83;
        goto B171;

    B161:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B172;

    B162:
        if (x0 == 0) goto B83;
        CallIndirect(x9);
        if (w9 == 0) goto B166;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B167;
        goto B172;

    B166:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B172;

    B167:
        if (x0 == 0) goto B83;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B83;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B83;

    B171:
        CallIndirect(x9);

    B172:
        return;

    B78:
        UnresolvedCall();
        goto B82;

    B79:
        UnresolvedCall();
        goto B82;

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;

    B116:
        // cmp w1, #1
        if (ArmCondition.NE) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B45;
        UnresolvedCall();

    B119:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator LoadLayoutFrom(ScenarioCueData cueData)
    {
        // Generated implementations: 6, 1252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<LoadLayoutFrom>d__356>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void LoadLayoutSound(ScenarioCueData cueData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        if (x8 == 0) goto B30;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B30;
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        SoundManager.SetValueToBGMAISAC(/* … */);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        SoundManager.SetFirstBGMBlockIndex(/* … */);
        if (x8 == 0) goto B30;
        ScenarioPlayer.PlayBgm(/* … */);
        if (x8 == 0) goto B30;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        BGMPlayer.set_AisacVolume(/* … */);

    B19:
        if (x8 == 0) goto B30;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        SoundManager.FadePlaySE(/* … */);
        if (x9 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void LoadLayoutTalkLog(ScenarioCueData cueData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B29;
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B19;
        if (x10 == 0) goto B19;
        // cmp w11, #1
        if (ArmCondition.NE) goto B19;
        if (w10 == 0) goto B33;
        if (x9 == 0) goto B32;

    B19:
        if (x9 == 0) goto B27;
        if (w10 == 0) goto B28;
        if (x9 == 0) goto B26;
        ScenarioPlayer.CreateFinalSerifBody(/* … */);
        if (x21 == 0) goto B31;
        TalkWindow.AddLog(/* … */);
        goto B5;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B34;

    B27:
        UnresolvedCall();
        goto B34;

    B28:
        UnresolvedCall();
        goto B34;

    B29:
        UnresolvedCall();
        goto B34;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadMovie(List<string> backgroundMovieBundleNames)
    {
        // Generated implementations: 8, 2672 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<LoadMovie>d__192>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool LoadSimpleBg(AssetBundleLoader loader, float duration)
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass336_0>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B21;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.parent;
        if (x23 == 0) goto B30;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 == 0) goto B30;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;
        if (x0 == 0) goto B44;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B44:
        UnresolvedCall();
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        goto B28;

    B21:
        if (x20 == 0) goto B30;
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 == 0) goto B30;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B30;
        if (w9 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B46;

    B26:
        ScenarioPlayer.OnBgLoadError(/* … */);
        goto B36;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B28;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        AssetManager.Dispose(/* … */);

    B28:

    B36:
        return Result();

    B30:
        UnresolvedCall();
    }

    private void LockCharacterDepth(int character2dId, ScenarioModelView.DrawOrder order)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(UnityEngine.Debug.LogWarning);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B36;
        // cmp w21, #2
        if (ArmCondition.NE) goto B27;
        if (w9 == 0) goto B38;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B28;

    B36:
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B28;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B21:
        goto B40;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B23:

    B40:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Debug.LogWarning(/* … */);

    B27:
        return;

    B28:
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    private IEnumerator MonitoringMovieTexture(UIMovieTexture movieTexture)
    {
        // Generated implementations: 6, 492 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<MonitoringMovieTexture>d__269>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private ScenarioSnippet NextSnippet(int index)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass174_0>(/* … */);
        if (x21 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnBgLoadError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B5;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;

    B5:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void OnChangeNextSnippet(ScenarioSnippet currentSnippet)
    {
        return;
    }

    private void OnCharacterMotionShakeFinished(ScenarioModelView chara)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.Live2D.ScenarioModelView.set_ShakePosition);

    B4:
        UnresolvedCall();
    }

    private void OnClickAllSkip()
    {
        // Generated implementations: 2, 108 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (x8 == 0) goto B28;
        // cmp w9, #1
        if (ArmCondition.NE) goto B31;
        ScenarioPlayer.OnClickAutoMode(/* … */);
        if (x8 == 0) goto B28;

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        ScenarioPlayer.OnClickSkipMode(/* … */);

    B32:
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        goto B19;

    B35:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B28;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w9 == 0) goto B41;

    B38:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B22:
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        TailCall(Sekai.SoundManager.Pause);

    B40:
        UnresolvedCall();
        if (w9 != 0) goto B38;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B42:
        return;

    B28:
        UnresolvedCall();
    }

    private void OnClickAllSkipCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.SoundManager.Resume);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickAllSkipCancelInMovie()
    {
        TailCall(Sekai.ScenarioPlayer.OnClickAllSkipCancel);
    }

    private void OnClickAllSkipOK()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x9 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B6;

    B6:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B20;
        if (x11 == 0) goto B20;
        // cmp w8, w9

    B10:
        if (x10 == 0) goto B15;
        // cmp w8, w9
        if (ArmCondition.HS) goto B21;
        if (x12 == 0) goto B20;
        // cmp w12, #3
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScenarioPlayer.ShowInputNameDialog);

    B15:
        ScenarioPlayer.GetNextMovieSequenceId(/* … */);
        // cmp w8, w0
        if (ArmCondition.GE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        SoundManager.StopSEAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        SoundManager.PlaySEOneShot(/* … */);
        ScenarioPlayer.CleanupSounds(/* … */);
        TailCall(Sekai.ScenarioPlayer.PlaySkipAt);

    B19:
        TailCall(Sekai.ScenarioPlayer.ExecuteAllSkip);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private void OnClickAllSkipOKInMovie()
    {
        TailCall(Sekai.ScenarioPlayer.StopMovie);
    }

    private void OnClickAutoMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B24:
        if (w9 == 0) goto B33;

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;
        goto B35;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B9:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        TalkWindow.SetAutoMode(/* … */);
        if (w9 != 0) goto B32;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B34:
        if (x1 == 0) goto B18;
        if (x8 == 0) goto B18;

    B35:
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        TailCall(Sekai.ScenarioMenu.SetView);

    B18:
        UnresolvedCall();
    }

    private void OnClickBookMark()
    {
        // Generated implementations: 3, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B57;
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

    B57:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass209_0>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B27;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B7:
        if (x1 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        ScenarioPlayer.OnClickAutoMode(/* … */);
        if (x1 == 0) goto B28;

    B37:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        ScenarioPlayer.OnClickSkipMode(/* … */);
        if (x1 == 0) goto B28;

    B38:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        ScenarioMenu.SetView(/* … */);

    B15:
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B28;
        if (x9 == 0) goto B28;
        // cmp w8, w10
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B28;
        goto B58;

    B52:

    B58:
        ScenarioPlayer.HideMenuAndShowMenuButton(/* … */);
        if (x25 != 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (x26 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B62:
        if (w8 == 0) goto B29;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        BookMarkUtility.CreateBookMark(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickConsecutivePlay()
    {
        if (x1 == 0) goto B3;
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnresolvedCall();
        TailCall(Sekai.ScenarioMenu.SetView);

    B3:
        UnresolvedCall();
    }

    private void OnClickLog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x20 == 0) goto B13;
        ScenarioPlayer.RefreshTalkWindow(/* … */);
        ScenarioPlayer.RefreshMenu(/* … */);
        ScenarioPlayer.HideMenuAndMenuButton(/* … */);
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B9:
        if (x0 == 0) goto B13;
        TailJumpIndirect(x2);

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B36:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickLogClose()
    {
        TailCall(Sekai.ScenarioPlayer.ShowMenuButton);
    }

    private void OnClickSkipMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B26;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B7:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TalkWindow.SetSkipMode(/* … */);
        if (x8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;

    B26:
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B30;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B16:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        ScenarioTelopPlayer.set_IsSkip(/* … */);

    B30:
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        TailCall(Sekai.ScenarioMenu.SetView);

    B21:
        UnresolvedCall();
    }

    private void OnClickTalkWindowStopAuto()
    {
        if (x8 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        ScenarioPlayer.OnClickAutoMode(/* … */);
        if (x8 == 0) goto B6;

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.ScenarioPlayer.OnClickSkipMode);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnClickWaitSkip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B20;
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x19 == 0) goto B21;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);

    B18:
        return;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.ScenarioPlayer.DestroyExecuter);
    }

    private void OnErrorCharacterLoaded(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogError(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnExecuteBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B50;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        goto B50;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;

    B52:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        TailCall(Sekai.ScenarioPlayer.ShowSkipMovieDialog);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B51;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B51;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B51;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B51;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B50;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B50;
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B50;
        TailCall(Sekai.ScenarioPlayer.OnClickAllSkip);

    B50:
        return;

    B51:
        UnresolvedCall();
    }

    private void OnFinishFirstBgLoaded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.FadeIn);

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

    private void OnFinishLoadBackground(AssetBundleLoader loader, float duration)
    {
        // Generated implementations: 1, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B43;
        // cmp w8, #2
        if (ArmCondition.NE) goto B37;
        _ = AssetBundleLoader.AB;
        if (x0 == 0) goto B121;
        UnityEngine.AssetBundle.LoadAllAssets(/* … */);
        if (x0 == 0) goto B134;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B134:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        ScenarioPlayer.ReleaseAndDestroySpecialBackgroundAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B139;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B139:
        UnresolvedCall();
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (x8 == 0) goto B122;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x8 == 0) goto B124;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();

    B24:
        if (x8 == 0) goto B123;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x8 == 0) goto B109;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B102;
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass335_0>(/* … */);
        if (x0 == 0) goto B47;
        ScenarioBackgroundMovie.Initialize(/* … */);
        if (x8 == 0) goto B48;
        if (x23 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x0 == 0) goto B51;
        ScenarioBackgroundMovie.Play(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B102;

    B37:
        TailCall(Sekai.ScenarioPlayer.OnBgLoadError);

    B38:
        ScenarioPlayer.LoadSimpleBg(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;

    B102:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();

    B105:
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B39;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        AssetManager.Dispose(/* … */);

    B39:
        UnresolvedCall();
        ScenarioPlayer.FinishLoadBgAfterProcess(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        goto B42;

    B40:
        ScenarioPlayer.LoadSimpleBg(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B102;

    B41:
        ScenarioPlayer.OnBgLoadError(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        goto B95;

    B122:
        UnresolvedCall();
        goto B95;

    B123:
        UnresolvedCall();
        goto B95;

    B124:
        UnresolvedCall();
        goto B95;

    B109:
        UnresolvedCall();
        goto B95;

    B44:
        UnresolvedCall();
        goto B95;

    B45:
        UnresolvedCall();
        goto B95;

    B46:
        UnresolvedCall();
        goto B95;

    B47:
        UnresolvedCall();
        goto B95;

    B48:
        UnresolvedCall();
        goto B95;

    B49:
        UnresolvedCall();
        goto B95;

    B50:
        UnresolvedCall();
        goto B95;

    B51:
        UnresolvedCall();
        goto B95;

    B52:
        UnresolvedCall();
        goto B95;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        CP.LogUtility.LogException(/* … */);
        ScenarioPlayer.OnBgLoadError(/* … */);
        goto B42;

    B94:
        UnresolvedCall();
        UnresolvedCall();

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishShakeCharacter(ScenarioModelView chara)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        Live2D.ScenarioModelView.set_ShakePosition(/* … */);
        TailCall(Sekai.ScenarioPlayer.FinishSnippet);

    B4:
        UnresolvedCall();
    }

    private void OnFinishShakeScreen(ScenarioSnippet snippet)
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.parent;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B8;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B8;
        UnityEngine.Transform.set_localPosition(/* … */);
        TailCall(Sekai.ScenarioPlayer.FinishSnippet);

    B8:
        UnresolvedCall();
    }

    private void OnFinishShakeWindow(ScenarioSnippet snippet)
    {
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        TailCall(Sekai.ScenarioPlayer.FinishSnippet);
    }

    private void OnFinishTalkWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x0 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        ScenarioPlaceInfo.Hide(/* … */);

    B5:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B29;
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        ScenarioPlayer.GetSnippetParam(/* … */);
        if (x0 == 0) goto B9;
        goto B9;

    B19:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x1 == 0) goto B22;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B22:
        if (x1 == 0) goto B41;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B41:
        if ((w8 & (1UL << 0)) == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        SoundManager.StopVoiceAll(/* … */);

    B27:
        ScenarioPlayer.FinishSnippet(/* … */);
        UnresolvedCall();

    B42:
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishTelopPlayer(ScenarioSnippet snippet)
    {
        TailCall(Sekai.ScenarioPlayer.FinishSnippet);
    }

    private void OnFinishVoice()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnPoppedMusicVideoScene(ScenarioSnippet snippet)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass266_0>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        ScenarioPlayer.CleanUpMainScene(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B19;
        if (x8 != 0) goto B6;
        ApplicationLocalSettings.SetupSystemVolume(/* … */);
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        SoundManager.SetupVolume(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.FadeOut(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        ScreenManager.FadeIn(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B15:
        if (x19 == 0) goto B19;
        TailCall(Sekai.ScreenLayerHeader.SetupOnUpdateUserDataCallBack);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void OnPushedMusicVideoScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScenarioPlayer.CleanupEffectObject(/* … */);
        ScenarioPlayer.CleanupSounds(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Sekai.ScenarioPlayer.OnClickAllSkipCancel);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnStopScenarioEffect(ScenarioEffector effector)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScenarioUtility.IsMemoryLeakFixEnabled;
        if (w0 == 0) goto B7;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B7:
        return;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.AssetManager.Dispose);

    B8:
        UnresolvedCall();
    }

    private void OnTalkWindowOnHalfLetter(int characterId, bool isLastLetter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B85;
        if (x9 == 0) goto B66;
        if (x9 == 0) goto B66;
        // cmp w8, w10
        if (ArmCondition.HS) goto B67;
        if (x24 == 0) goto B66;
        if (x25 == 0) goto B66;
        // cmp w8, #1
        if (ArmCondition.LT) goto B85;
        goto B12;

    B87:
        Live2D.Live2DVoice.Reset(/* … */);

    B118:
        // cmp x26, x8
        if (ArmCondition.GE) goto B85;

    B12:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B118;
        if (x19 == 0) goto B66;
        // cmp w23, w28
        if (ArmCondition.NE) goto B121;
        if (x22 == 0) goto B66;
        ScenarioLive2dResourceManager.GetAllCharacters(/* … */);
        if (x0 == 0) goto B66;
        if (w9 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B61;
        goto B22;

    B20:
        Live2D.Live2DVoice.Reset(/* … */);

    B93:
        // cmp w19, w8
        if (ArmCondition.GE) goto B61;

    B22:
        if (x9 == 0) goto B66;
        if (x9 == 0) goto B66;
        if (x0 == 0) goto B66;
        // cmp w9, #1
        if (ArmCondition.NE) goto B93;
        if (w9 == 0) goto B20;
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B93;

    B121:
        if (x22 == 0) goto B66;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B118;
        if (x0 == 0) goto B66;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (x0 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        // cmp w9, #1
        if (ArmCondition.NE) goto B118;
        if (w9 == 0) goto B100;
        if ((w9 & (1UL << 0)) != 0) goto B118;

    B100:
        if (w9 != 0) goto B87;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x8 == 0) goto B66;
        if (x10 == 0) goto B66;
        // cmp w9, w11
        if (ArmCondition.HS) goto B67;
        if (x0 == 0) goto B66;
        Live2D.Live2DVoice.SetValue(/* … */);
        goto B118;

    B103:
        // cmp w8, #1
        if (ArmCondition.LT) goto B61;
        goto B50;

    B105:
        // cmp w19, w8
        if (ArmCondition.GE) goto B61;

    B50:
        if (x9 == 0) goto B66;
        if (x9 == 0) goto B66;
        if (x23 == 0) goto B66;
        // cmp w9, #1
        if (ArmCondition.NE) goto B105;
        if (w9 == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B105;

    B56:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x8 == 0) goto B66;
        // cmp w9, w10
        if (ArmCondition.HS) goto B67;
        Live2D.Live2DVoice.SetValue(/* … */);
        goto B105;

    B61:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x8 == 0) goto B66;
        goto B118;

    B85:
        return;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
    }

    private void OnTalkWindowOnLetter(int characterId, bool isLastLetter)
    {
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B21;
        if (x9 == 0) goto B21;
        // cmp w8, w10
        if (ArmCondition.HS) goto B22;
        if (x21 == 0) goto B21;
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, w8
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B21;
        TalkWindow.GetVisibleWords(/* … */);
        if (x0 == 0) goto B21;

    B13:
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        if (x20 == 0) goto B21;
        // fcmp s0, s8
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B21;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        ScenarioPlayer.PlayTalkSnippetMotion(/* … */);
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.LT) goto B13;
        goto B6;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void Play(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<PlayCore>d__362>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(AdjustManager.TrackEvent);

    B10:
        UnresolvedCall();
    }

    private uint PlayBgm(string bgmName, float fadeTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.GetCurrentBGMStack(/* … */);
        if (w0 != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.GetCurrentBGMName(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.SoundManager.PushBGM);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.SoundManager.PlayBGM);

    B10:
        UnresolvedCall();
    }

    private IEnumerator PlayCore(Action onFinished)
    {
        // Generated implementations: 6, 1672 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<PlayCore>d__362>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private UniTask PlayFullScreenText(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect sEff)
    {
        // Async MoveNext: 2384 bytes, 180 blocks, 69 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScenarioFullScreenTextDialog.Play x1
        // Async call: Sekai.ScenarioPlayer.FinishSnippet x1
        // Async call: Sekai.ScenarioPlayer.HideMenuAndShowMenuButton x1
        // Async call: Sekai.ScenarioPlayer.NextSnippet x1
        // Async call: Sekai.ScenarioPlayer.PrevSnippet x1
        // Async call: Sekai.ScreenManager.GetLayerObject x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.UI.CustomButton.SetActive x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 4, 2652 bytes total.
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

    private UniTask PlayMovie(bool fadeOutStart, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        // Async MoveNext: 4064 bytes, 258 blocks, 96 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleNames.GetScenarioMovieName x1
        // Async call: Sekai.ColorFader.Play x3
        // Async call: Sekai.ColorFader.Set x1
        // Async call: Sekai.ScenarioPlayer.FinishSnippet x2
        // Async call: Sekai.ScenarioPlayer.HideMenuAndMenuButton x1
        // Async call: Sekai.ScenarioPlayer.MonitoringMovieTexture x1
        // Async call: Sekai.ScenarioPlayer.SetHideUI x3
        // Async call: Sekai.TutorialManager.get_IsTutorial x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.get_gameObject x4
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Generated implementations: 3, 4112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayMusicVideo(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        // Generated implementations: 2, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B30;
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

    B30:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass259_0>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterEpisodeMusicVideoCostume(/* … */);
        if (x0 == 0) goto B21;
        ScenarioPlayer.HideTalkLogWindow(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<MusicVideoLiveBootData>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<EpisodeMusicVideoWatchedData>(/* … */);
        if (x22 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B21:
        TailCall(Sekai.ScenarioPlayer.FinishSnippet);

    B22:
        UnresolvedCall();
    }

    private void PlayScenarioEffect(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B12;

    B10:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
        goto B42;

    B14:
        UnresolvedCall();
        goto B42;

    B15:
        UnresolvedCall();
        goto B42;

    B16:
        UnresolvedCall();
        goto B42;

    B17:
        UnresolvedCall();
        goto B42;

    B18:
        UnresolvedCall();
        goto B42;

    B19:
        UnresolvedCall();
        goto B42;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogException(/* … */);
        return;

    B41:
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PlaySkipAt(int restartSequenceId, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.StopVoiceAll(/* … */);

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.StopBGM(/* … */);
        ScenarioPlayer.Stop(/* … */);
        ScenarioPlayer.Init(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScenarioPlayer.Play);

    B9:
        UnresolvedCall();
    }

    private IEnumerator PlaySnippetUntil(int startSequenceId, Action onFinished)
    {
        // Generated implementations: 6, 640 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<PlaySnippetUntil>d__355>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private IEnumerator PlayTalkEffect(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        // Generated implementations: 6, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<PlayTalkEffect>d__231>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void PlayTalkSnippetMotion(ScenarioModelView motionChara, ScenarioSnippetTalkMotion tm)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);

    B7:
        TailCall(Sekai.ScenarioPlayer.ChangeModelFacial);

    B8:
        UnresolvedCall();
    }

    private IEnumerator PlayTalkSound(ScenarioSnippet snippet, ScenarioSnippetSound sound)
    {
        // Generated implementations: 6, 400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<PlayTalkSound>d__232>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void PlayUntil(int startSequenceId, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<PlaySnippetUntil>d__355>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
        UnresolvedCall();
    }

    private void PlayVoice(ScenarioSnippetTalkVoice scenarioSnippetTalkVoice, ScenarioModelView scenarioModelView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 == 0) goto B24;
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B17;
        TailCall(Sekai.SoundManager.PlayVoice);

    B24:
        if (x0 == 0) goto B17;
        SoundManager.StopVoiceAll(/* … */);
        if (x21 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B17;
        TailCall(Sekai.Live2D.Live2DVoice.Play);

    B17:
        UnresolvedCall();
    }

    public void PreloadLive2dModels(ScenarioSceneData useScenario)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScenarioLive2dResourceManager.PreLoadCharacters);

    B6:
        UnresolvedCall();
    }

    private ScenarioSnippet PrevSnippet(int index)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass173_0>(/* … */);
        if (x21 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void RefreshMenu(ScenarioPlayerData playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.ScenarioMenu.SetView);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void RefreshTalkWindow(ScenarioPlayerData playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        TalkWindow.RefreshMode(/* … */);
        if (x0 == 0) goto B13;
        _ = TalkWindow.IsOpen;
        if (w0 == 0) goto B12;
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w8, #0
        TailCall(Sekai.TalkWindow.SetVisible);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void RefreshUIAll(ScenarioPlayerData playerData)
    {
        ScenarioPlayer.RefreshTalkWindow(/* … */);
        TailCall(Sekai.ScenarioPlayer.RefreshMenu);
    }

    private ScenarioPlayer.WaitSkipCallBackParam RegisterWaitSkipCallBack(ScenarioSnippet snippet, Action<ScenarioPlayer.WaitSkipCallBackParam> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.WaitSkipCallBackParam>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private UniTask ReleaseAndDestroySpecialBackgroundAsync(GameObject backgroundObj, ScenarioBackgroundMovie backgroundMovie)
    {
        // Async MoveNext: 960 bytes, 57 blocks, 21 conditional branches.
        // Async call: Sekai.ScenarioBackgroundMovie.Release x1
        // Async call: Sekai.ScenarioBackgroundMovie.RequestSelfDestruct x1
        // Async call: Sekai.ScenarioPlayer.HideSpecialBackgroundVisual x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ReleaseMovie()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B2:
        if (w8 == 0) goto B16;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B4:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void RemoveBusyLayoutCharacter(int character2dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void ResetCharacterDepth(ScenarioModelView view)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B10:
        return;
    }

    private void SafeStopShakeEffect()
    {
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B12:
        TailCall(Unresolved);
    }

    private void SafeStopWindowShakeEffect()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    private void ScreenShakeInfinity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        DG.Tweening.ShortcutExtensions.DOShakePosition(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void SetAmbientColor(ScenarioSnippetSpecialEffect.SpecialEffectType specialEffectType)
    {
        // cmp w1, #2
        if (ArmCondition.HI) goto B8;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScenarioLive2dResourceManager.SetAmbientColor);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetBackgroundImage()
    {
        ScenarioPlayer.IsSimpleBg(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private UniTask SetBgmBlockIndex(int targetIdx)
    {
        // Async MoveNext: 2396 bytes, 155 blocks, 57 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: CriWare.CriAtomExPlayback.GetCurrentBlockIndex x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.SoundManager.GetPlayback x1
        // Async call: Sekai.SoundManager.SetBGMBlockIndex x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 4, 2660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetBookMarkService(BookMarkService bookMarkService)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B2;
        // cmp x19, #0

    B2:
        return;
    }

    private void SetCharacterDepth(int characterId, ScenarioModelView.DrawOrder order)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x19 == 0) goto B30;

    B6:
        goto B13;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B10:
        if (x0 == 0) goto B30;

    B11:
        _ = UnityEngine.Transform.childCount;
        if (x19 == 0) goto B30;

    B13:
        TailCall(Sekai.Live2D.ScenarioModelView.SetSibling);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w20, #2
        if (ArmCondition.NE) goto B35;
        if (w0 == 0) goto B35;
        if (x19 != 0) goto B6;
        goto B30;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B27;
        if (w8 == 0) goto B27;
        if (x0 != 0) goto B11;
        goto B30;

    B27:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.childCount;
        if (x19 == 0) goto B30;
        goto B13;

    B30:
        UnresolvedCall();
    }

    private void SetCharacterShake(ScenarioSnippetCharacterLayout layoutData, ScenarioSnippet snippet, Action<ScenarioModelView> onFinished)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass242_0>(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        ScenarioLive2dResourceManager.LoadCharacter(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x23 == 0) goto B18;
        Live2D.ScenarioModelView.set_ShakePosition(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #4
        if (ArmCondition.NE) goto B15;

    B11:
        if (w8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        goto B15;

    B14:

    B15:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOShakePosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B18:
        UnresolvedCall();
    }

    public void SetConfig(bool showCoverStillBgloaded)
    {
        return;
    }

    public void SetDebugMode(bool enableDebugMode)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void SetHideUI(bool isHide)
    {
        if (x8 == 0) goto B10;
        if (w1 == 0) goto B6;
        ScenarioPlayer.HideMenuAndMenuButton(/* … */);
        goto B7;

    B6:
        ScenarioPlayer.ShowMenuButton(/* … */);

    B7:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B10:
        UnresolvedCall();
    }

    public void SetListBookMarkServices(BookMarkService[] listBookMarkServices)
    {
        TailCall(Unresolved);
    }

    public void SetReferenceStudio(ScenarioStudio refStudio)
    {
        TailCall(Unresolved);
    }

    private void SetTalkCharacterLipSyncMode(ScenarioModelView chara, ScenarioSnippetTalk talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B31;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B17;
        if (x19 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x22 == 0) goto B31;
        Live2D.Live2DVoice.SetLipSyncK(/* … */);
        if (w8 == 0) goto B23;

    B10:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B28;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;

    B16:
        return;

    B17:
        if (x19 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x22 == 0) goto B31;
        Live2D.Live2DVoice.SetLipSyncK(/* … */);
        if (w8 != 0) goto B10;

    B23:
        if (x8 != 0) goto B29;
        goto B31;

    B25:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        TailCall(Sekai.Live2D.Live2DVoice.Reset);

    B28:
        if (x8 == 0) goto B31;

    B29:
        if (x8 == 0) goto B31;
        return;

    B31:
        UnresolvedCall();
    }

    private void SetupCharaLayoutDepth(ScenarioSnippetCharacterLayout.LayoutDepthType depthType, ScenarioModelView view, int character2dId)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #3
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.ScenarioPlayer.ResetCharacterDepth);

    B4:
        ScenarioPlayer.LockCharacterDepth(/* … */);
        TailCall(Sekai.ScenarioPlayer.SetCharacterDepth);

    B5:
        ScenarioPlayer.LockCharacterDepth(/* … */);
        TailCall(Sekai.ScenarioPlayer.SetCharacterDepth);

    B6:
        return;
    }

    public void SetupOutSideFill(bool isShow)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupSideFadePlayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B11:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        ScenarioSideFadePlayer.Initialize(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.SetAsLastSibling);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ShowBackground(ScenarioPlayer.BgType backgroundType, string bundleName, string fileName, Action onFinished, float duration = 0)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass334_0>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        TailCall(CP.SystemUtility.SafeCallback);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B7:
        UnresolvedCall();
    }

    public void ShowBgLayer(float duration, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B5;
        ScenarioPlayer.BgLayerAlphaFade(/* … */);
        return;

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void ShowInputNameDialog(Action onFinishedInputName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.InputNameDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void ShowMenuAndHideMenuButton(bool immediately = false)
    {
        ScenarioPlayer.HideMenuButton(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScenarioMenu.Open);

    B2:
        UnresolvedCall();
    }

    private void ShowMenuAndMenuButton(bool immediately = false)
    {
        ScenarioPlayer.ShowMenuButton(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScenarioMenu.Open);

    B2:
        UnresolvedCall();
    }

    private void ShowMenuButton(bool immediately = false)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B8:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B9:
        UnresolvedCall();
    }

    private void ShowSimpleSelectable(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<>c__DisplayClass270_0>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        ScenarioPlayer.HideMenuAndShowMenuButton(/* … */);
        if (x21 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.String.Split(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LE) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        TailCall(Sekai.AnswerChoiceDialog.Setup);

    B16:
        TailCall(Sekai.ScenarioPlayer.FinishSnippet);

    B17:
        UnresolvedCall();
    }

    private void ShowSkipMovieDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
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

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B9:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.SoundManager.Pause);

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void ShowUI()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        TailCall(Sekai.ScenarioPlayer.ShowSkipMovieDialog);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B10:
        return;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B25:
        TailCall(Sekai.ScenarioPlayer.SwapHideUI);
    }

    private IEnumerator SnippetActionChangeMotion(ScenarioSnippet snippet)
    {
        // Generated implementations: 6, 656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionChangeMotion>d__246>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SnippetActionCharacterLayout(ScenarioSnippet snippet)
    {
        // Generated implementations: 10, 3996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionCharacterLayout>d__240>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SnippetActionCharacterLayoutMode(ScenarioSnippet snippet)
    {
        // Generated implementations: 6, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionCharacterLayoutMode>d__289>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SnippetActionInputName(ScenarioSnippet snippet)
    {
        // Generated implementations: 7, 652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionInputName>d__244>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SnippetActionNone(ScenarioSnippet snippet)
    {
        // Generated implementations: 6, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionNone>d__226>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SnippetActionSound(ScenarioSnippet snippet)
    {
        // Generated implementations: 9, 3564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionSound>d__288>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SnippetActionSpecialEffect(ScenarioSnippet snippet)
    {
        // Generated implementations: 32, 8792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionSpecialEffect>d__251>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SnippetActionTalk(ScenarioSnippet snippet)
    {
        // Generated implementations: 7, 3392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SnippetActionTalk>d__228>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator SpecialEffectChangeCharacterShader(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        // Generated implementations: 6, 1236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<SpecialEffectChangeCharacterShader>d__272>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (w8 == 0) goto B38;

    B9:
        ScenarioPlayer.InitEffectLayer(/* … */);
        ScenarioPlayer.InitializeMenu(/* … */);
        if (x20 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B37;
        CallIndirect(x9);
        ScenarioPlaceInfo.Reset(/* … */);
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B14:
        if (w8 == 0) goto B33;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B34;

    B16:
        ScenarioPlayer.CreateAndSetupTalkLogWindow(/* … */);
        if (w8 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B43;
        return;

    B43:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        return;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B22:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        TalkWindow.Init(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<TalkWindow.CheckAutoModeTalkNextHandler>(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        UnityEngine.Transform.SetAsFirstSibling(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B34:
        if (x0 == 0) goto B37;
        TalkLogWindowDialog.ResetCells(/* … */);
        if (w8 != 0) goto B18;
        goto B17;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B32:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        UnresolvedCall();
        Extensions.DoTweenExtention.SafeKill(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        goto B10;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B23;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        System.Array.Clear(/* … */);

    B22:
        return;

    B23:
        return;

    B24:
        UnresolvedCall();
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void StopBgm(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.StopBGM);

    B4:
        UnresolvedCall();
    }

    private void StopMovie()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B6:
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B16;
        ColorFader.Play(/* … */);
        ScenarioPlayer.ReleaseMovie(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x1 == 0) goto B11;
        ScenarioPlayer.FinishSnippet(/* … */);
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.Resume(/* … */);
        if (x8 == 0) goto B16;
        ScenarioPlayer.ShowMenuButton(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B16:
        UnresolvedCall();
    }

    private void StopScenarioEffect(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        UnityEngine.Transform.GetEnumerator(/* … */);
        if (x0 == 0) goto B47;
        goto B8;

    B6:
        CallIndirect(x9);

    B7:
        if (x21 == 0) goto B47;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x21 == 0) goto B49;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        // cmp w10, w9
        if (ArmCondition.LO) goto B46;
        // cmp x8, x1
        if (ArmCondition.NE) goto B46;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        if (x21 == 0) goto B52;
        if (x8 == 0) goto B50;
        if (x19 == 0) goto B51;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B53;
        if ((w9 & (1UL << 0)) == 0) goto B6;
        CallIndirect(x9);
        goto B7;

    B35:

    B88:
        UnresolvedCall();
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B89;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B89:
        UnresolvedCall();
        goto B90;

    B42:

    B90:
        CallIndirect(x9);

    B44:
        if (x19 != 0) goto B56;

    B45:
        return;

    B46:
        UnresolvedCall();
        goto B85;

    B47:
        UnresolvedCall();
        goto B85;

    B48:
        UnresolvedCall();
        goto B85;

    B49:
        UnresolvedCall();
        goto B85;

    B50:
        UnresolvedCall();
        goto B85;

    B51:
        UnresolvedCall();
        goto B85;

    B52:
        UnresolvedCall();
        goto B85;

    B53:
        UnresolvedCall();
        goto B85;

    B54:
        UnresolvedCall();
        goto B85;

    B55:
        UnresolvedCall();
        goto B85;

    B56:
        UnresolvedCall();
        goto B85;
        goto B61;
        goto B61;
        goto B61;

    B61:
        goto B79;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w20, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        goto B88;

    B78:
        UnresolvedCall();

    B79:
        // cmp w20, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        CP.LogUtility.LogException(/* … */);
        goto B45;

    B84:
        UnresolvedCall();
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void StopScenarioEffectAll(bool isForceStop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B52;
        UnityEngine.Transform.GetEnumerator(/* … */);
        if (x0 == 0) goto B46;
        goto B8;

    B6:
        CallIndirect(x9);

    B7:
        if (x21 == 0) goto B46;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x21 == 0) goto B48;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B47;
        // cmp w10, w9
        if (ArmCondition.LO) goto B45;
        // cmp x8, x1
        if (ArmCondition.NE) goto B45;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        if (x21 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w19 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        CallIndirect(x9);
        goto B7;

    B34:

    B82:
        UnresolvedCall();
        if (x0 == 0) goto B43;
        if (x9 == 0) goto B83;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B83:
        UnresolvedCall();
        goto B84;

    B41:

    B84:
        CallIndirect(x9);

    B43:
        if (x19 != 0) goto B53;

    B44:
        return;

    B45:
        UnresolvedCall();
        goto B79;

    B46:
        UnresolvedCall();
        goto B79;

    B47:
        UnresolvedCall();
        goto B79;

    B48:
        UnresolvedCall();
        goto B79;

    B49:
        UnresolvedCall();
        goto B79;

    B50:
        UnresolvedCall();
        goto B79;

    B51:
        UnresolvedCall();
        goto B79;

    B52:
        UnresolvedCall();
        goto B79;

    B53:
        UnresolvedCall();
        goto B79;
        goto B58;
        goto B58;
        goto B69;
        goto B58;

    B58:
        goto B73;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w20, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        goto B82;

    B72:
        UnresolvedCall();

    B73:
        // cmp w20, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        CP.LogUtility.LogException(/* … */);
        goto B44;

    B78:
        UnresolvedCall();
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void StopTalkMotionTimingCoroutine()
    {
        TailCall(CP.SystemUtility.StopCoroutine);
    }

    private void StopTargetCoroutine(IEnumerator targetCoroutine)
    {
        if (x1 == 0) goto B2;
        TailCall(UnityEngine.MonoBehaviour.StopCoroutine);

    B2:
        return;
    }

    private void SwapHideUI()
    {
        if (x8 == 0) goto B3;
        if (w9 == 0) goto B17;
        ScenarioPlayer.ShowMenuButton(/* … */);
        if (x8 != 0) goto B18;
        goto B3;

    B17:
        ScenarioPlayer.HideMenuAndMenuButton(/* … */);
        if (x8 == 0) goto B3;

    B18:
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x20 == 0) goto B3;
        ScenarioPlayer.RefreshTalkWindow(/* … */);
        TailCall(Sekai.ScenarioPlayer.RefreshMenu);

    B3:
        UnresolvedCall();
    }

    private IEnumerator TalkMotionChangeSyncVoiceTime(ScenarioSnippet snippet)
    {
        // Generated implementations: 6, 528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<TalkMotionChangeSyncVoiceTime>d__236>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Unload()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B52;
        Scenario.ScenarioPlayerData.Initialize(/* … */);
        if (x0 == 0) goto B118;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B118:
        if (x0 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B119;
        if ((w9 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B112:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        AssetManager.Dispose(/* … */);
        goto B6;

    B119:

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B55;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B17;
        if (w23 != 0) goto B49;

    B17:
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B57;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B58;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B113:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (x20 == 0) goto B51;
        CallIndirect(x9);
        goto B21;

    B32:

    B33:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B59;
        // cmp w21, #9
        if (ArmCondition.EQ) goto B36;
        if (w21 != 0) goto B49;

    B36:
        if (x0 == 0) goto B60;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x0 == 0) goto B63;
        CallIndirect(x9);

    B42:
        if (x0 == 0) goto B61;
        TalkWindow.Init(/* … */);
        if (x0 == 0) goto B62;
        ScenarioLive2dResourceManager.UnloadAll(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x0 == 0) goto B64;
        TalkLogWindowDialog.CloseImmediately(/* … */);
        UnresolvedCall();

    B49:
        return;

    B50:
        UnresolvedCall();
        goto B108;

    B51:
        UnresolvedCall();
        goto B108;

    B52:
        UnresolvedCall();
        goto B108;

    B53:
        UnresolvedCall();
        goto B108;

    B54:
        UnresolvedCall();
        goto B108;

    B55:
        UnresolvedCall();
        goto B108;

    B56:
        UnresolvedCall();
        goto B108;

    B57:
        UnresolvedCall();
        goto B108;

    B58:
        UnresolvedCall();
        goto B108;

    B59:
        UnresolvedCall();
        goto B108;

    B60:
        UnresolvedCall();
        goto B108;

    B61:
        UnresolvedCall();
        goto B108;

    B62:
        UnresolvedCall();
        goto B108;

    B63:
        UnresolvedCall();
        goto B108;

    B64:
        UnresolvedCall();
        goto B108;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        goto B101;
        goto B93;
        goto B93;
        goto B93;
        goto B97;
        goto B97;
        goto B97;
        goto B93;
        goto B93;
        goto B97;

    B93:
        // cmp w20, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B96:
        UnresolvedCall();
        goto B101;

    B97:
        // cmp w20, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        goto B16;

    B100:
        UnresolvedCall();

    B101:
        // cmp w20, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B107;
        UnresolvedCall();
        if (x19 == 0) goto B109;
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        UnityEngine.Debug.LogError(/* … */);
        goto B49;

    B107:
        UnresolvedCall();
        UnresolvedCall();

    B108:

    B109:
        UnresolvedCall();
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UseConsecutivePlayButton(bool enable)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private IEnumerator WaitAllFinished()
    {
        // Generated implementations: 6, 292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitAllFinished>d__299>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator WaitCharacterLoaded(int characterId, Action<int> onError)
    {
        // Generated implementations: 6, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitCharacterLoaded>d__310>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator WaitCharacterLoadedThroughTimeOut(int characterId, float timeoutSecond)
    {
        // Generated implementations: 6, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitCharacterLoadedThroughTimeOut>d__311>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator WaitDelay(float delayTime, Action onFinish, bool enableTapSkip = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitDelay>d__302>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator WaitDelay(float delayTime, bool enableTapSkip = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitDelay>d__301>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator WaitDelaySnippet(ScenarioSnippet snippet, bool enableTapSkip = false)
    {
        // Generated implementations: 7, 1004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitDelaySnippet>d__300>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator WaitOtherFinished(ScenarioSnippet snippet)
    {
        // Generated implementations: 6, 328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitOtherFinished>d__298>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private IEnumerator WaitTime(float waitTime)
    {
        // Generated implementations: 6, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<WaitTime>d__303>(/* … */);
        if (x19 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private void WindowShakeInfinity()
    {
        if (x0 == 0) goto B2;
        TalkWindow.ShakeWindow(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public int get_BookmarkSequenceId()
    {
        return Result();
    }

    public bool get_ContinuousPlayStart()
    {
        return Result();
    }

    public ScenarioSceneData get_CurrentSceneData()
    {
        return Result();
    }

    public int get_CurrentSequenceId()
    {
        return Result();
    }

    public ScenarioSnippet get_CurrentSnippet()
    {
        return Result();
    }

    public int get_EpisodeId()
    {
        return Result();
    }

    public Color get_FirstCoverColor()
    {
        return Result();
    }

    public int get_FirstViewCount()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public bool get_IsConsecutiveScenarioPlay()
    {
        return Result();
    }

    public bool get_IsMovieSkipEnable()
    {
        return Result();
    }

    public bool get_IsPlayVoice()
    {
        return Result();
    }

    public bool get_IsPlaying()
    {
        // cmp x8, #0
        return Result();
    }

    private bool get_IsPlayingMovie()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    private bool get_IsSkipEnablePlayingMovie()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Object.op_Inequality);

    B10:
        return Result();
    }

    public string get_OverwriteBackgroundFileName()
    {
        return Result();
    }

    public string get_OverwriteBackgroundName()
    {
        return Result();
    }

    public ScenarioLive2dResourceManager get_ScenarioLive2dResourceManager()
    {
        return Result();
    }

    private IEnumerator onFinishAnswerDialog(ScenarioSnippet snippet)
    {
        // Generated implementations: 6, 340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ScenarioPlayer.<onFinishAnswerDialog>d__271>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void set_ActionSetPlayer(ActionSetPlayer value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void set_BookmarkSequenceId(int value)
    {
        return;
    }

    public void set_ContinuousPlayStart(bool value)
    {
        return;
    }

    public void set_EpisodeId(int value)
    {
        return;
    }

    public void set_FirstCoverColor(Color value)
    {
        return;
    }

    public void set_IsConsecutiveScenarioPlay(bool value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_IsMovieSkipEnable(bool value)
    {
        return;
    }

    public void set_IsPlayVoice(bool value)
    {
        return;
    }

    public void set_OverwriteBackgroundFileName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_OverwriteBackgroundName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_PlayScenarioType(ScreenLayerScenario.PlayScenarioType value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_ScenarioLive2dResourceManager(ScenarioLive2dResourceManager value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 12.
}
