// Sekai.ItemDetailContent
namespace Sekai;

class ItemDetailContent
{
    public ItemDetailContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UserResource resource)
    {
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x21 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        Utility.ResourceBoxUtility.GetResourceDescription(/* … */);
        if (x21 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsIcon.Setup);

    B4:
        UnresolvedCall();
    }

}
