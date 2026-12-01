// Sekai.Mysekai.CustomFixtureSilverTapeBuilder
namespace Sekai.Mysekai;

class CustomFixtureSilverTapeBuilder
{
    public CustomFixtureSilverTapeBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 2840 bytes, 184 blocks, 60 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x2
        // Async call: Sekai.MasterDataManager.get_CustomProfileResourcesTable x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.ReplaceTexture x1
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x2
        // Async call: Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.get_RawStackHeight x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Async call: System.Text.RegularExpressions.Regex.IsMatch x1
        // Async call: UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x4
        // Async call: UnityEngine.Material.SetFloat x2
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Async call: UnityEngine.Transform.set_localPosition x2
        // Generated implementations: 3, 2888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
