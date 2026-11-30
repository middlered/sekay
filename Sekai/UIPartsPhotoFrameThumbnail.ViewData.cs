// Sekai.UIPartsPhotoFrameThumbnail.ViewData
namespace Sekai;

class UIPartsPhotoFrameThumbnail.ViewData
{
    public ViewData(int id, string frameAssetBundleName, string frameFileName, int quantity, bool isSelected, Action<int> onSelected)
    {
        CallConstructor<System.Object>(/* … */);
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

    public bool get_IsSelected()
    {
        return Result();
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

}
