// Sekai.Mysekai.CustomFixtureRecordJacketBuilder
namespace Sekai.Mysekai;

class CustomFixtureRecordJacketBuilder
{
    public CustomFixtureRecordJacketBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, string jacketFileName, int resourceID)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 1748 bytes, 99 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMusicJacketThumbnailName x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.ReplaceTexture x1
        // Async call: Sekai.Mysekai.FixtureView.SetupCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureView.VisiblePreviewObject x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 2, 1760 bytes total.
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

}
