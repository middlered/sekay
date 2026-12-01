// Sekai.Mysekai.CustomFixtureTapestryBuilder
namespace Sekai.Mysekai;

class CustomFixtureTapestryBuilder
{
    public CustomFixtureTapestryBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 1860 bytes, 102 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.MasterDataManager.get_CustomProfileResourcesTable x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.ReplaceTexture x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x2
        // Async call: Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 3, 1908 bytes total.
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
