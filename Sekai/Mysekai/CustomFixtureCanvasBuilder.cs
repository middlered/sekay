// Sekai.Mysekai.CustomFixtureCanvasBuilder
namespace Sekai.Mysekai;

class CustomFixtureCanvasBuilder
{
    public CustomFixtureCanvasBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, int resourceId, bool isTraining)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 1584 bytes, 101 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetBundleNames.GetCardAssetBundleName x1
        // Async call: Sekai.AssetBundleNames.GetCharacterThumbnailName x1
        // Async call: Sekai.AssetBundleNames.GetMemberCutOutName x1
        // Async call: Sekai.AssetBundleNames.GetMemberSmallName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x3
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.ReplaceTexture x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCanvasData x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetCanvasTextureType x1
        // Async call: UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 2, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
