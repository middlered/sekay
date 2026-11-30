// Sekai.MultiLiveScoreData
namespace Sekai;

class MultiLiveScoreData
{
    public MultiLiveScoreData(MasterMusicAll musicAll, string liveType, int scoreFactor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetPlayLevelScore(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_A()
    {
        return Result();
    }

    public int get_B()
    {
        return Result();
    }

    public int get_C()
    {
        return Result();
    }

    public int get_S()
    {
        return Result();
    }

    private void set_A(int value)
    {
        return;
    }

    private void set_B(int value)
    {
        return;
    }

    private void set_C(int value)
    {
        return;
    }

    private void set_S(int value)
    {
        return;
    }

}
