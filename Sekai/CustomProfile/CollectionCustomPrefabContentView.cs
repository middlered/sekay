// Sekai.CustomProfile.CollectionCustomPrefabContentView
namespace Sekai.CustomProfile;

class CollectionCustomPrefabContentView
{
    public CollectionCustomPrefabContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public void RefreshAsync(GenerateCollectionData collectionData, MasterResource masterResource, Action<GameObject> onLoadedObject)
    {
        // Async MoveNext: 2792 bytes, 199 blocks, 68 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: Sekai.AssetBundleLoader.GetFullAssetName x1
        // Async call: Sekai.AssetBundleLoader.LoadResourceAsync<object> x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: Sekai.CustomProfile.MasterResource.get_ResourceLoadType x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.GameObject.get_gameObject x2
        // Generated implementations: 4, 3204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override float get_Alpha()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B5:
        UnresolvedCall();
    }

    public GenerateCollectionData get_CollectionData()
    {
        return Result();
    }

    public override bool get_Duplicatable()
    {
        return Result();
    }

    public override bool get_Editable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    public override bool get_IsLoadResource()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public GameObject get_Target()
    {
        return Result();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

    public override void set_Alpha(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void set_CollectionData(GenerateCollectionData value)
    {
        TailCall(Unresolved);
    }

    public override void set_Editable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    private void set_Target(GameObject value)
    {
        TailCall(Unresolved);
    }

}
