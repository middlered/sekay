// Sekai.Mysekai.MysekaiPhotoUtility
namespace Sekai.Mysekai;

class MysekaiPhotoUtility
{
    public static UIPartsPhotoThumbnail.ViewData CreatePhotoThumbnailViewData(int seq, string imagePath, int photoFilmId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiPhotoFilm(/* … */);
        if (x0 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiPhotoFramePreview(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<UIPartsPhotoThumbnail.ViewData>(/* … */);
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B11;

    B10:
        UnresolvedCall();
        System.String.Concat(/* … */);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
