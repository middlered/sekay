// Sekai.MasterMusicDifficultyModel
namespace Sekai;

class MasterMusicDifficultyModel
{
    public MasterMusicDifficultyModel(MasterMusicDifficulty musicDifficulty)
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

    B19:
        goto B21;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Debug.LogError);

    B10:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B19;

    B11:
        if (x8 == 0) goto B13;
        System.String.Concat(/* … */);
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Debug.LogError(/* … */);

    B21:
        if (x8 == 0) goto B13;
        return Result();

    B13:
        UnresolvedCall();
    }

    public bool get_ExistsDifficulty()
    {
        if (x0 == 0) goto B5;
        _ = MasterMusicDifficulty.MusicDifficulty;
        // cmp w0, #0
        return Result();

    B5:
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsAppend()
    {
        // cmp w8, #6
        return Result();
    }

    public bool get_IsPlus()
    {
        return Result();
    }

    public MusicDifficulty get_MusicDifficulty()
    {
        return Result();
    }

    public int get_MusicId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_PlayLevel()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_TotalNoteCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
