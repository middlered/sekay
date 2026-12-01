// Sekai.Mysekai.CutSceneFactory
namespace Sekai.Mysekai;

class CutSceneFactory
{
    private static UniTask<CutSceneView> CreateViewAsync(string assetBundleName, Transform parent, Transform startTransform)
    {
        // Async MoveNext: 992 bytes, 41 blocks, 12 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetCutSceneAssetName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.Mysekai.CutSceneFactory.InstantiateAndSetUpViewAsync x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1084 bytes total.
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
        return Result();
    }

    public static UniTask<ValueTuple<bool, CutScenePresenter>> DebugCreateAsync(PlayerAvatarPresenter player, int[] characterUnitIds, GameObject cutScenePrefab, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, string voiceAssetBundle)
    {
        // Async MoveNext: 844 bytes, 27 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.CutScenePresenter..ctor x1
        // Async call: Sekai.Mysekai.CutScenePresenter.DebugSetUpAsync x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 936 bytes total.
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

    public static UniTask<bool> FadeAndSetUpAsync(CutScenePresenter presenter, int[] characterUnitIds, int cutSceneId, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, Func<UniTask> onStartFadeInCallback, Func<UniTask> onEndFadeOutCallback)
    {
        // Async MoveNext: 680 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.CutScenePresenter.FadeAndSetUpAsync x1
        // Generated implementations: 2, 772 bytes total.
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

    public static UniTask<bool> FadeAndSetUpTutorialCutSceneAsync(CutScenePresenter presenter, int[] characterUnitIds, int tutorialCutSceneId, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, Func<UniTask> onStartFadeInCallback, Func<UniTask> onEndFadeOutCallback)
    {
        // Async MoveNext: 680 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.CutScenePresenter.FadeAndSetUpForTutorialAsync x1
        // Generated implementations: 2, 772 bytes total.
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

    public static UniTask<CutSceneView> InstantiateAndSetUpViewAsync(GameObject cutScenePrefab, Transform parent, Transform startTransform)
    {
        // Async MoveNext: 440 bytes, 22 blocks, 7 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: Sekai.Mysekai.CutSceneView.Setup x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 532 bytes total.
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
        return Result();
    }

    public static UniTask<CutSceneView> LoadAssetAndSetUpAsync(string timelineName, Transform parent, Transform startTransform)
    {
        // Async MoveNext: 676 bytes, 21 blocks, 7 conditional branches.
        // Async call: Sekai.Mysekai.CutSceneFactory.CreateViewAsync x1
        // Generated implementations: 2, 768 bytes total.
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
        return Result();
    }

}
