// Sekai.MasterMusicVideoCharacterModel
namespace Sekai;

class MasterMusicVideoCharacterModel
{
    public MasterMusicVideoCharacterModel(MasterMusicVideoCharacter masterMusicVideoCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B10;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B11;

    B6:
        return Result();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Debug.LogError);

    B10:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B6;

    B11:
        if (x8 == 0) goto B13;
        System.String.Concat(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public int get_DancePriority()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public DefaultMusicType get_DefaultMusicType()
    {
        return Result();
    }

    public int get_GameCharacterUnitId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_MusicId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
