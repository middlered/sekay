// Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPool
namespace Sekai.MusicScoreMaker.OutGame.Common.Content;

class ContentPool
{
    public ContentPool(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>..ctor);
    }

    protected override string GetPrefabPath(Defines.ContentType key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();
    }

    protected override void OnGameObjectCreated(Defines.ContentType key, GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x19 == 0) goto B4;
        UnityEngine.Object.set_name(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

}
