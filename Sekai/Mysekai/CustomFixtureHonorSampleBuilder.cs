// Sekai.Mysekai.CustomFixtureHonorSampleBuilder
namespace Sekai.Mysekai;

class CustomFixtureHonorSampleBuilder
{
    public CustomFixtureHonorSampleBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture)
    {
        TailCall(Sekai.Mysekai.CustomFixtureBuilderBase..ctor);
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 1872 bytes, 96 blocks, 32 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x2
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x2
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 1884 bytes total.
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
