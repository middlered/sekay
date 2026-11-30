// Sekai.UIPartsActionSetThumbnail
namespace Sekai;

class UIPartsActionSetThumbnail
{
    public UIPartsActionSetThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

}
