// Sekai.Mysekai.MysekaiGateInvitationSelectionViewDataModel
namespace Sekai.Mysekai;

class MysekaiGateInvitationSelectionViewDataModel
{
    public MysekaiGateInvitationSelectionViewDataModel(MysekaiItemModel invitationItemModel, int[] gameCharacterUnitIdArray, int selectedCharacterUnitId, Action<int> onDecide)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void InvokeOnDecide()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void SetSelectedCharacterUnitId(int characterUnitId)
    {
        return;
    }

    public int get_CharacterCount()
    {
        return Result();
    }

    public int[] get_GameCharacterUnitIdArray()
    {
        return Result();
    }

    public MysekaiItemModel get_InvitationItemModel()
    {
        return Result();
    }

    public Action<int> get_OnDecide()
    {
        return Result();
    }

    public int get_SelectedCharacterUnitId()
    {
        return Result();
    }

    private void set_SelectedCharacterUnitId(int value)
    {
        return;
    }

}
