// Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScorePublishRequestData
{
    public MusicScorePublishRequestData(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    public void ApplyDescription(string description)
    {
        TailCall(Unresolved);
    }

    public void ApplyDifficulty(MusicDifficulty difficulty)
    {
        return;
    }

    public void ApplyIsDerivativeAllowed(bool isDerivativeAllowed)
    {
        return;
    }

    public void ApplyPlayLevel(int playLevel, bool isPlus)
    {
        return;
    }

    public void ApplyTagIdArray(int[] tagIdArray)
    {
        TailCall(Unresolved);
    }

    public void ApplyTitle(string title)
    {
        TailCall(Unresolved);
    }

    public string get_Description()
    {
        return Result();
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public bool get_IsDerivativeAllowed()
    {
        return Result();
    }

    public bool get_IsPlus()
    {
        return Result();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public int get_PlayLevel()
    {
        return Result();
    }

    public int[] get_TagIdArray()
    {
        return Result();
    }

    public string get_Title()
    {
        return Result();
    }

    private void set_Description(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Difficulty(MusicDifficulty value)
    {
        return;
    }

    private void set_IsDerivativeAllowed(bool value)
    {
        return;
    }

    private void set_IsPlus(bool value)
    {
        return;
    }

    private void set_MusicId(int value)
    {
        return;
    }

    private void set_PlayLevel(int value)
    {
        return;
    }

    private void set_TagIdArray(int[] value)
    {
        TailCall(Unresolved);
    }

    private void set_Title(string value)
    {
        TailCall(Unresolved);
    }

}
