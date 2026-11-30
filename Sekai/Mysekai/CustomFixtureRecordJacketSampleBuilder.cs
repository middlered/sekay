// Sekai.Mysekai.CustomFixtureRecordJacketSampleBuilder
namespace Sekai.Mysekai;

class CustomFixtureRecordJacketSampleBuilder
{
    public CustomFixtureRecordJacketSampleBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture)
    {
        TailCall(Sekai.Mysekai.CustomFixtureBuilderBase..ctor);
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 1188 bytes, 56 blocks, 19 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.HidePreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
