// Sekai.CharacterArchive.Voice.CharacterArchiveVoicePlayDialogViewData
namespace Sekai.CharacterArchive.Voice;

class CharacterArchiveVoicePlayDialogViewData
{
    public CharacterArchiveVoicePlayDialogViewData(CharacterArchiveVoicePlayDialogVoiceConfiguration firstVoiceConfiguration, CharacterArchiveVoicePlayDialogVoiceConfiguration secondVoiceConfiguration)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        // cmp x19, #0
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public CharacterArchiveVoicePlayDialogVoiceConfiguration get_FirstVoiceConfiguration()
    {
        return Result();
    }

    public bool get_IsPair()
    {
        // cmp x8, #0
        return Result();
    }

    public CharacterArchiveVoicePlayDialogVoiceConfiguration get_SecondVoiceConfiguration()
    {
        return Result();
    }

    public CharacterArchiveVoicePlayDialogViewData.ViewType get_TextViewType()
    {
        return Result();
    }

}
