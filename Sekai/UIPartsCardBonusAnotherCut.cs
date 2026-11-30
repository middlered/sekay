// Sekai.UIPartsCardBonusAnotherCut
namespace Sekai;

class UIPartsCardBonusAnotherCut
{
    public UIPartsCardBonusAnotherCut()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterAnother3dmvCutIn masterAnother3dmvCutIn, string fullName, Action<MasterAnother3dmvCutIn> onClickAnotherCut)
    {
        // Generated implementations: 1, 32 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B26;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x21 == 0) goto B26;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B26;
        _ = MasterMusicModel.Title;
        if (x0 == 0) goto B26;
        // cmp w8, #0x13
        if (ArmCondition.LT) goto B13;
        System.String.Remove(/* … */);
        if (x0 == 0) goto B26;
        System.String.Insert(/* … */);

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B16:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B26;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B23:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B26;
        TailJumpIndirect(x3);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

}
