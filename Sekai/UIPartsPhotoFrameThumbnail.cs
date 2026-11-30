// Sekai.UIPartsPhotoFrameThumbnail
namespace Sekai;

class UIPartsPhotoFrameThumbnail
{
    public UIPartsPhotoFrameThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UIPartsPhotoFrameThumbnail.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B6;
        UI.UITextureLoader.Load(/* … */);
        UIPartsPhotoFrameThumbnail.SetupQuantity(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupQuantity(int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B5:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

}
