// Sekai.Mysekai.CustomFixtureBondsHonorBuilder
namespace Sekai.Mysekai;

class CustomFixtureBondsHonorBuilder
{
    public CustomFixtureBondsHonorBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, int bondsHonorMasterId, HonorViewType viewType, int honorLevel, int bondsHonorWordId)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 2180 bytes, 119 blocks, 38 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.HonorRenderStudio.CreateToSetupToStartCapture x1
        // Async call: Sekai.MasterDataManager.GetMasterBondsHonor x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x2
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.ReplaceTexture x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseRenderTexture x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureAttachBondsHonorData x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 2, 2192 bytes total.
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
