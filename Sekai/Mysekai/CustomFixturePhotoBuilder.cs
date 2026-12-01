// Sekai.Mysekai.CustomFixturePhotoBuilder
namespace Sekai.Mysekai;

class CustomFixturePhotoBuilder
{
    public CustomFixturePhotoBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, string texturePath, int photoSeq, int photoFilmId)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 2052 bytes, 105 blocks, 32 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.ReplaceTexture x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseRenderTexture x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: Sekai.Mysekai.MysekaiPhotoUtility.CreatePhotoThumbnailViewData x1
        // Async call: Sekai.Mysekai.PhotoRenderStudio.CaptureFinish x1
        // Async call: Sekai.Mysekai.PhotoRenderStudio.ExecuteAsync x1
        // Async call: Sekai.Mysekai.PhotoRenderStudio.get_Instance x2
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 2, 2064 bytes total.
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
