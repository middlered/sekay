// Sekai.UIPartsPhotoAlbumThumbnail.ViewData
namespace Sekai;

class UIPartsPhotoAlbumThumbnail.ViewData
{
    public ViewData(int photoSeq, string photoThumbnailImagePath, string frameAssetBundleName, string frameAssetBundleFileName, Action<int> onSelected)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void SetSelected(bool isSelected)
    {
        return;
    }

    public void SetSetting(bool inSetting)
    {
        return;
    }

    public bool get_InSetting()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    private void set_InSetting(bool value)
    {
        return;
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

}
