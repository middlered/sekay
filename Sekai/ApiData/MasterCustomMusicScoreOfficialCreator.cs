// Sekai.ApiData.MasterCustomMusicScoreOfficialCreator
namespace Sekai.ApiData;

class MasterCustomMusicScoreOfficialCreator
{
    public MasterCustomMusicScoreOfficialCreator()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B8;
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B15;
        UnresolvedCall();
        goto B12;

    B11:
        if (x20 == 0) goto B15;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #0
        return;

    B15:
        UnresolvedCall();
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public int[] get_TagIds()
    {
        return Result();
    }

    private void set_Difficulty(MusicDifficulty value)
    {
        return;
    }

    private void set_TagIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
