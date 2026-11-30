// Sekai.ChallengeLiveUnlockSubWindowDialog
namespace Sekai;

class ChallengeLiveUnlockSubWindowDialog
{
    public ChallengeLiveUnlockSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(int characterId, bool unlockSupportMember)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w20, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B12;
        _ = MasterGameCharacter.FullName;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B8:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (x19 == 0) goto B12;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

}
