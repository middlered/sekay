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
        // Async MoveNext: 1248 bytes, 61 blocks, 23 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x1
        // Async call: Sekai.Mysekai.FixtureView.SetupCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureView.VisiblePreviewObject x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1260 bytes total.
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
