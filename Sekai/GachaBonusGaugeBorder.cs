// Sekai.GachaBonusGaugeBorder
namespace Sekai;

class GachaBonusGaugeBorder
{
    static GachaBonusGaugeBorder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public GachaBonusGaugeBorder()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int gachaBonusPoint, bool isShowBorderLine)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomImage.SetActive(/* … */);
        if (w22 == 0) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B11;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);

    B9:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

}
