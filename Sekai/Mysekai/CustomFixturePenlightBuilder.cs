// Sekai.Mysekai.CustomFixturePenlightBuilder
namespace Sekai.Mysekai;

class CustomFixturePenlightBuilder
{
    public CustomFixturePenlightBuilder(FixtureController fixtureController, MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
    {
        CallConstructor<Mysekai.CustomFixtureBuilderBase>(/* … */);
        return Result();
    }

    public override UniTask Build(CancellationToken token)
    {
        // Async MoveNext: 4176 bytes, 250 blocks, 78 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.Extensions.TransformExtensions.FindDeep x2
        // Async call: Sekai.MasterDataManager.GetMasterPenlight x1
        // Async call: Sekai.MasterDataManager.GetMasterPenlightColor x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.GetWallRotateTransform x1
        // Async call: Sekai.Mysekai.CustomFixtureBuilderBase.InstantiateAttachModel x2
        // Async call: Sekai.Mysekai.CustomFixturePenlightBuilder.SetupPenlightOne x2
        // Async call: Sekai.Mysekai.FixtureController.AddUseAssetBundle x2
        // Async call: Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureResourceId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustomFixtureView x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPreviewObject x1
        // Async call: Sekai.Mysekai.FixtureController.get_RawStackHeight x1
        // Async call: Sekai.Mysekai.MysekaiMaterialUtility.ReplaceMaterialShader x1
        // Async call: System.String.Concat x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x4
        // Async call: UnityEngine.Object.Instantiate<object> x2
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.Renderer.get_materials x1
        // Async call: UnityEngine.Renderer.get_sharedMaterials x1
        // Async call: UnityEngine.Renderer.set_materials x1
        // Async call: UnityEngine.Transform.SetParent x1
        // Generated implementations: 2, 4188 bytes total.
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

    private void SetupPenlightOne(GameObject obj, MasterPenlightColor penlightColor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_localRotation(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B22;
        UnityEngine.Transform.Find(/* … */);
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (x19 != 0) goto B14;

    B33:
        return;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (x19 == 0) goto B33;

    B14:
        if ((w0 & (1UL << 0)) != 0) goto B33;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B22;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = MasterPenlightColor.Color;
        if (x20 == 0) goto B22;
        UnityEngine.Material.SetColor(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

}
