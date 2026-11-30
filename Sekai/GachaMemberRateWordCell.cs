// Sekai.GachaMemberRateWordCell
namespace Sekai;

class GachaMemberRateWordCell
{
    public GachaMemberRateWordCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(GachaMemberRateWordType type, TextAlignmentOptions align = (TextAlignmentOptions)514, float fontSize = 32)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B6;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B6;
        TMPro.TMP_Text.set_alignment(/* … */);
        if (x0 == 0) goto B6;
        TMPro.TMP_Text.set_fontSize(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}
