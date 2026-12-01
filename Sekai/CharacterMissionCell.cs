// Sekai.CharacterMissionCell
namespace Sekai;

class CharacterMissionCell
{
    public CharacterMissionCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(CharacterMissionCell.ViewData viewData, Action<CharacterMissionCell> OnClick)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B50;
        CharacterMissionCell.SetupItemQuantityBalloon(/* … */);
        // cmp w9, #1
        if (ArmCondition.LT) goto B21;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B50;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B50;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B50;
        UnityEngine.Transform.set_localPosition(/* … */);

    B13:
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B50;
        CallIndirect(x9);
        if (x0 == 0) goto B50;
        AtlasImage.set_SpriteName(/* … */);
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B31;
        goto B49;

    B21:
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B50;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B50;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B50;
        UnityEngine.Transform.set_localPosition(/* … */);

    B27:
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        AtlasImage.set_SpriteName(/* … */);
        // cmp w8, #0x12
        if (ArmCondition.EQ) goto B49;

    B31:
        if (x8 == 0) goto B34;
        if (x8 != 0) goto B35;
        goto B50;

    B34:
        if (x8 == 0) goto B50;

    B35:
        PaletteUtility.GetColor(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        // cmp w23, w22
        if (ArmCondition.LT) goto B41;
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B50;
        CallIndirect(x9);
        goto B43;

    B41:
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B50;
        CallIndirect(x9);

    B43:
        PaletteUtility.GetColor(/* … */);
        if (x22 == 0) goto B50;
        CallIndirect(x9);
        if (x0 == 0) goto B50;
        CallIndirect(x9);
        if (x0 == 0) goto B50;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B50;
        CharacterArchiveMissionUtility.ReplaceMissionProgressSentence(/* … */);
        if (x19 == 0) goto B50;
        UI.CustomTextMesh.SetText(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();
    }

    private void SetupItemQuantityBalloon(int receivableExp, int receivableItemQuantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UIPartsBalloon.set_Enable(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B23;
        if (x0 == 0) goto B38;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B38;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B18:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B38;
        CallIndirect(x9);

    B23:
        // cmp w19, #1
        if (ArmCondition.LT) goto B37;
        if (x0 == 0) goto B38;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B32:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B38;
        CallIndirect(x9);

    B37:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    public CharacterMissionType get_CharacterMissionType()
    {
        return Result();
    }

    public CharacterMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    private void set_viewData(CharacterMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
