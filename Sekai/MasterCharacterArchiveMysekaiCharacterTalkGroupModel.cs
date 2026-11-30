// Sekai.MasterCharacterArchiveMysekaiCharacterTalkGroupModel
namespace Sekai;

class MasterCharacterArchiveMysekaiCharacterTalkGroupModel
{
    public MasterCharacterArchiveMysekaiCharacterTalkGroupModel(MasterCharacterArchiveMysekaiCharacterTalkGroup master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_CharacterArchiveMysekaiCharacterTalkGroupTagId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public ArchiveDisplayType get_DisplayType()
    {
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
