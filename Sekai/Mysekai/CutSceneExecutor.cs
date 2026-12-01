// Sekai.Mysekai.CutSceneExecutor
namespace Sekai.Mysekai;

class CutSceneExecutor
{
    public static UniTask<ValueTuple<bool, CutScenePresenter>> DebugCreateAndSetupAsync(PlayerAvatarPresenter player, int[] characterUnitIds, GameObject cutSceneView, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, string voiceAssetBundle)
    {
        // Async MoveNext: 664 bytes, 21 blocks, 7 conditional branches.
        // Async call: Sekai.Mysekai.CutSceneFactory.DebugCreateAsync x1
        // Generated implementations: 2, 756 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask DebugPlayAsync(CutScenePresenter presenter)
    {
        // Async MoveNext: 1024 bytes, 62 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.CutScenePresenter.PlayAsync x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<bool> FadeAndSetUpAsync(CutScenePresenter presenter, int[] characterUnitIds, int cutSceneId, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, Func<UniTask> onStartFadeInCallback, Func<UniTask> onEndFadeOutCallback)
    {
        // Async MoveNext: 656 bytes, 21 blocks, 7 conditional branches.
        // Async call: Sekai.Mysekai.CutSceneFactory.FadeAndSetUpAsync x1
        // Generated implementations: 2, 748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<bool> FadeAndSetUpTutorialCutSceneAsync(CutScenePresenter presenter, int[] characterUnitIds, int tutorialCutSceneId, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, Func<UniTask> onStartFadeInCallback, Func<UniTask> onEndFadeOutCallback)
    {
        // Async MoveNext: 656 bytes, 21 blocks, 7 conditional branches.
        // Async call: Sekai.Mysekai.CutSceneFactory.FadeAndSetUpTutorialCutSceneAsync x1
        // Generated implementations: 2, 748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void HideFixtureAll()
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
        if (x0 == 0) goto B49;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B65;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B6;

    B65:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B45;

    B67:
        CallIndirect(x9);
        if (x0 == 0) goto B45;

    B11:
        goto B13;

    B12:
        if (x19 == 0) goto B45;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x19 == 0) goto B47;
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
        if (x0 == 0) goto B46;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Mysekai.FixtureController.SetVisible(/* … */);
        goto B12;

    B35:
        if (x20 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x19 != 0) goto B50;
        return;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B36;
        goto B43;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask PlayAsync(int[] characterUnitIds, int cutSceneId, Transform startTransform, bool useAlreadyExistCharacter, Camera camera, bool hidePlayer, bool showUI = true, Func<UniTask> onStartFadeInCallBack, Func<UniTask> onEndFadeOutCallback, Action onSkip, bool restoreBGM = true)
    {
        // Async MoveNext: 2588 bytes, 151 blocks, 56 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.FadeAndSetUpAsync x1
        // Async call: Sekai.Mysekai.CutScenePresenter..ctor x1
        // Async call: Sekai.Mysekai.CutScenePresenter.Dispose x1
        // Async call: Sekai.Mysekai.CutScenePresenter.EndAsync x1
        // Async call: Sekai.Mysekai.CutScenePresenter.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiMagicaClothManager.RequestReset x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.GameObject.Find x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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

    public static UniTask PlayTutorialCutSceneAsync(int[] characterUnitIds, int tutorialcutSceneId, Transform startTransform, bool useAlreadyExistCharacter, Camera camera, bool showUI = true, Func<UniTask> onEndFadeOutCallback, Func<UniTask> onStartFadeInCallBack, bool hidePlayer = true, float fadeDuration = 0.5, bool restoreBgm = true)
    {
        // Async MoveNext: 2920 bytes, 175 blocks, 66 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.FadeAndSetUpTutorialCutSceneAsync x1
        // Async call: Sekai.Mysekai.CutScenePresenter..ctor x1
        // Async call: Sekai.Mysekai.CutScenePresenter.Dispose x1
        // Async call: Sekai.Mysekai.CutScenePresenter.EndAsync x1
        // Async call: Sekai.Mysekai.CutScenePresenter.PlayAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.GameObject.Find x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 2932 bytes total.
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
        return Result();
    }

    public static void ShowFixtureAll()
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
        if (x0 == 0) goto B49;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B65;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B6;

    B65:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B45;

    B67:
        CallIndirect(x9);
        if (x0 == 0) goto B45;

    B11:
        goto B13;

    B12:
        if (x19 == 0) goto B45;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x19 == 0) goto B47;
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
        if (x0 == 0) goto B46;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Mysekai.FixtureController.SetVisible(/* … */);
        goto B12;

    B35:
        if (x20 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x19 != 0) goto B50;
        return;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B36;
        goto B43;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
