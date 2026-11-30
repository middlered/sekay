// Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmitThumbnailTextureLoader
{
    public SubmitThumbnailTextureLoader(string thumbnailPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<ThumbnailTextureLoader>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask<Texture2D> ExecuteAsync(CancellationToken ct)
    {
        // Async MoveNext: 716 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.ThumbnailTextureLoader.ExecuteAsync x1
        // Generated implementations: 2, 808 bytes total.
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
        return Result();
    }

}
