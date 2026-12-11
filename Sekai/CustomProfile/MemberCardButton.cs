// Sekai.CustomProfile.MemberCardButton
namespace Sekai.CustomProfile;

class MemberCardButton
{
    public MemberCardButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public void Refresh(UserCard card, bool afterSpecialTraining, bool isMemorial, bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x22 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UIPartsCardThumbnail.SetActiveAttribute(/* … */);
        if (x0 == 0) goto B9;
        UIPartsCardThumbnail.SetActiveRarity(/* … */);
        if (x0 == 0) goto B9;
        UIPartsCardThumbnail.SetActiveLvParam(/* … */);
        if (x0 == 0) goto B9;
        UIPartsCardThumbnail.SetActiveMasterLv(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsCardThumbnail.SetMemorialEffect);

    B9:
        UnresolvedCall();
    }

}
