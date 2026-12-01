// Sekai.Mysekai.CustomFixtureAcryicStandBuilder
namespace Sekai.Mysekai;

class CustomFixtureAcryicStandBuilder
{
    public CustomFixtureAcryicStandBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 3392 bytes, 183 blocks, 55 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiAcrylicStandTextureAttachName x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.MasterDataManager.get_CustomProfileResourcesTable x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x2
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x2
        // Async call: Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.get_RawStackHeight x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x3
        // Async call: System.String.Contains x1
        // Async call: UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Material.SetTexture x1
        // Async call: UnityEngine.Material.set_mainTexture x1
        // Async call: UnityEngine.Object.get_name x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Generated implementations: 3, 3440 bytes total.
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
