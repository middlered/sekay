// Sekai.Mysekai.MysekaiGateSendInvitationCompletedViewDataModel
namespace Sekai.Mysekai;

class MysekaiGateSendInvitationCompletedViewDataModel
{
    public MysekaiGateSendInvitationCompletedViewDataModel(int gameCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        CharacterUtility.GetMasterCharacterId(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B6;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public string get_Description()
    {
        return Result();
    }

    public int get_GameCharacterUnitId()
    {
        return Result();
    }

}
