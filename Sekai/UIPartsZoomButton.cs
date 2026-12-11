// Sekai.UIPartsZoomButton
namespace Sekai;

class UIPartsZoomButton
{
    public UIPartsZoomButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetOnClick(Action onClick)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

}
