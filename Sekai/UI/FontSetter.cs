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
        if (w8 != 0) goto B12;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontDB);

    B6:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontEB);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 == 0) goto B14;
        UnityEngine.Debug.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Debug.LogError(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void Awake()
    {
        TailCall(Sekai.UI.FontSetter.Apply);
    }

}
