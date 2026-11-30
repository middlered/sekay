// Sekai.Mysekai.ScreenLayerMysekaiInfoTab
namespace Sekai.Mysekai;

class ScreenLayerMysekaiInfoTab
{
    public ScreenLayerMysekaiInfoTab()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, #0
        UI.CustomImage.SetActive(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

}
