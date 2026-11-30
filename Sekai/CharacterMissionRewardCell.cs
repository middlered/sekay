// Sekai.CharacterMissionRewardCell
namespace Sekai;

class CharacterMissionRewardCell
{
    public CharacterMissionRewardCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetExMissionLoopsText(int exMissionLoops)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B14;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B5:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(CharacterMissionRewardCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        // cmp w9, #0xa
        if (ArmCondition.HS) goto B6;
        if ((w10 & (1UL << 0)) != 0) goto B8;

    B6:
        // cmp w8, #3
        // cmp w8, #0
        if (x0 != 0) goto B9;
        goto B18;

    B8:
        if (x0 == 0) goto B18;

    B9:
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        CharacterArchiveMissionUtility.GetRewardUserResource(/* … */);
        if (x0 == 0) goto B18;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B18;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B18;
        UIPartsThumbnail.SetSize(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.CharacterMissionRewardCell.SetExMissionLoopsText);

    B18:
        UnresolvedCall();
    }

}
