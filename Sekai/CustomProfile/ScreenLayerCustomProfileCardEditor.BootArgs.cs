// Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.BootArgs
namespace Sekai.CustomProfile;

class ScreenLayerCustomProfileCardEditor.BootArgs
{
    public BootArgs(ProfileCardData referenceData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public BootArgs(int groupId, int cardId, int seq)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public BootArgs(int profileId, int cardId, int seq, ProfileCardData reference)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public int get_CardId()
    {
        return Result();
    }

    public int get_ProfileId()
    {
        return Result();
    }

    public ProfileCardData get_ReferenceData()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

}
