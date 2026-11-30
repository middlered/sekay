// Sekai.CommonVerticalTextListCell
namespace Sekai;

class CommonVerticalTextListCell
{
    public CommonVerticalTextListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(CommonTextListCellViewData viewData)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

}
