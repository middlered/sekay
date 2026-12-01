// Sekai.Mysekai.EmoticonFactory
namespace Sekai.Mysekai;

class EmoticonFactory
{
    public static UniTask<IAvatarEmoticonView> CreateEmoticonAsync(string label)
    {
        // Async MoveNext: 1672 bytes, 79 blocks, 28 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.LogUtility.LogError x3
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: System.String.Concat x3
        // Async call: System.String.Format x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
