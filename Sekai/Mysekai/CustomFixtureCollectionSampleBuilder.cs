// Sekai.Mysekai.CustomFixtureCollectionSampleBuilder
namespace Sekai.Mysekai;

class CustomFixtureCollectionSampleBuilder
{
    public CustomFixtureCollectionSampleBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture)
    {
        TailCall(Sekai.Mysekai.CustomFixtureBuilderBase..ctor);
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 2444 bytes, 132 blocks, 43 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x3
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x3
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPreviewObject x3
        // Async call: Sekai.Mysekai.FixtureController.get_RawStackHeight x1
        // Async call: Sekai.Mysekai.MysekaiMaterialUtility.SetupSampleCustomFixtureAttach x1
        // Async call: System.String.Concat x3
        // Async call: UnityEngine.GameObject.get_transform x2
        // Generated implementations: 2, 2456 bytes total.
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
