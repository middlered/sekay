// Sekai.Mysekai.CustomFixtureBuilderBase
namespace Sekai.Mysekai;

class CustomFixtureBuilderBase
{
    public CustomFixtureBuilderBase(FixtureController fixtureController, MasterMysekaiCustomFixture masterCustomFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterFixture(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureController.Dispose);

    B2:
        return;
    }

    protected Transform GetFloorRotateTransform(GameObject attachObject)
    {
        if (x1 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_transform);

    B2:
        return Result();
    }

    protected Transform GetWallRotateTransform(GameObject attachObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        TailCall(UnityEngine.GameObject.get_transform);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    protected UniTask<GameObject> InstantiateAttachModel(FixtureController fixtureController, string assetBundleName, string fileName, Vector3 position, CancellationToken token)
    {
        // Async MoveNext: 1060 bytes, 58 blocks, 16 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: System.Exception..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.GameObject.get_transform x2
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 2, 1152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected int ReplaceTexture(Material[] materials, string materialName, Texture texture)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B8;
        if (x20 == 0) goto B10;
        // cmp w0, w8
        if (ArmCondition.HS) goto B11;
        if (x0 == 0) goto B10;
        UnityEngine.Material.set_mainTexture(/* … */);
        goto B9;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public FixtureController get_FixtureController()
    {
        return Result();
    }

}
