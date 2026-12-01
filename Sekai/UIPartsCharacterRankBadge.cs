// Sekai.UIPartsCharacterRankBadge
namespace Sekai;

class UIPartsCharacterRankBadge
{
    public UIPartsCharacterRankBadge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int characterRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(int characterRank, int characterId, bool isAnimation = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (w21 == 0) goto B23;
        if (x0 == 0) goto B18;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B18;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);

    B23:
        if (w9 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B25:
        return;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B14:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UIPartsDeformationCharacterIcon.set_CharacterId(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

}
