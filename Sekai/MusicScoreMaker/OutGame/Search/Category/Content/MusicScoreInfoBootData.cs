// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoBootData
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreInfoBootData
{
    public MusicScoreInfoBootData()
    {
        TailCall(System.Object..ctor);
    }

    public MusicScoreData get_MusicScoreData()
    {
        return Result();
    }

    public string get_MusicScoreId()
    {
        return Result();
    }

    public void set_MusicScoreData(MusicScoreData value)
    {
        TailCall(Unresolved);
    }

    public void set_MusicScoreId(string value)
    {
        TailCall(Unresolved);
    }

}
