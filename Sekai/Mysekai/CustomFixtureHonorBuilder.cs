// Sekai.Mysekai.CustomFixtureHonorBuilder
namespace Sekai.Mysekai;

class CustomFixtureHonorBuilder
{
    public CustomFixtureHonorBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, int honorMasterId, int honorLevel, int missionProgress, int honorBackgroundId = 0, int honorWordId = 0)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 2252 bytes, 125 blocks, 41 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.HonorCustomize..ctor x1
        // Async call: Sekai.HonorRenderStudio.CreateToSetupToStartCapture x1
        // Async call: Sekai.MasterDataManager.GetMasterHonor x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x2
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.ReplaceTexture x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseRenderTexture x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureHonorCustomize x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 2, 2264 bytes total.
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
