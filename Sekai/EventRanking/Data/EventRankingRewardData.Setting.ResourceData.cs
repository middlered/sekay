// Sekai.EventRanking.Data.EventRankingRewardData.Setting.ResourceData
namespace Sekai.EventRanking.Data;

class EventRankingRewardData.Setting.ResourceData
{
    public int get_Id()
    {
        return Result();
    }

    public int get_Level()
    {
        return Result();
    }

    public int get_Quantity()
    {
        return Result();
    }

    public UserResource get_Resource()
    {
        return Result();
    }

    public string get_Type()
    {
        return Result();
    }

    public void set_Id(int value)
    {
        return;
    }

    public void set_Level(int value)
    {
        return;
    }

    public void set_Quantity(int value)
    {
        return;
    }

    public void set_Resource(UserResource value)
    {
        TailCall(Unresolved);
    }

    public void set_Type(string value)
    {
        TailCall(Unresolved);
    }

}
