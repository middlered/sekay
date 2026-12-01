// Sekai.MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCellData
namespace Sekai.MusicScoreMaker.Outgame;

class SaveDraftMusicScoreSlotCellData
{
    public SaveDraftMusicScoreSlotCellData()
    {
        TailCall(System.Object..ctor);
    }

    public void Apply(int number, string musicJacketAssetBundleName, string musicJacketFileName, string title, string memo, DateTime saveDate, bool hasBaseMusicScore, bool isSelected)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void ApplyEmpty(int number, bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public void ApplySelected(bool isSelected)
    {
        return;
    }

    public bool get_HasBaseMusicScore()
    {
        return Result();
    }

    public bool get_IsEmpty()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public string get_Memo()
    {
        return Result();
    }

    public string get_MusicJacketAssetBundleName()
    {
        return Result();
    }

    public string get_MusicJacketFileName()
    {
        return Result();
    }

    public int get_Number()
    {
        return Result();
    }

    public DateTime get_SaveDate()
    {
        return Result();
    }

    public string get_Title()
    {
        return Result();
    }

    private void set_HasBaseMusicScore(bool value)
    {
        return;
    }

    private void set_IsEmpty(bool value)
    {
        return;
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

    private void set_Memo(string value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicJacketAssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicJacketFileName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Number(int value)
    {
        return;
    }

    private void set_SaveDate(DateTime value)
    {
        return;
    }

    private void set_Title(string value)
    {
        TailCall(Unresolved);
    }

}
