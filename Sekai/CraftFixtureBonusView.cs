// Sekai.CraftFixtureBonusView
namespace Sekai;

class CraftFixtureBonusView
{
    public CraftFixtureBonusView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool enable)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(GameCharacterIconConfiguration iconConfiguration, float bonusRate, bool isCreated)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        Extensions.FloatExtensions.TruncatedToDecimalPlaces(/* … */);
        System.Single.ToString(/* … */);
        if (x23 == 0) goto B24;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B11:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        if (x21 == 0) goto B24;
        CallIndirect(x9);
        if ((w19 & (1UL << 0)) == 0) goto B17;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B18;

    B17:
        PaletteUtility.GetColor(/* … */);

    B18:
        if (x21 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomImage.SetActive(/* … */);
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B8:
        UnresolvedCall();
    }

}
