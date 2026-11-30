// Sekai.UI.FontSetter
namespace Sekai.UI;

class FontSetter
{
    public FontSetter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Apply()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontDB);

    B6:
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontEB);

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void Awake()
    {
        TailCall(Sekai.UI.FontSetter.Apply);
    }

}
