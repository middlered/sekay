// Sekai.MasterRankMatchSeasonPlayableTime.TimeData
namespace Sekai;

class MasterRankMatchSeasonPlayableTime.TimeData
{
    public TimeData(string text)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        System.String.Split(/* … */);
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B12;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0

    B5:
        if (x19 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.GE) goto B9;

    B8:
        return Result();

    B9:
        System.Int32.TryParse(/* … */);
        // cmp w0, #0
        // cmp w10, #2
        if (ArmCondition.LE) goto B8;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public int get_Hour()
    {
        return Result();
    }

    public int get_Minutes()
    {
        return Result();
    }

    public int get_Seconds()
    {
        return Result();
    }

    public int get_TimeOffsetSeconds()
    {
        return Result();
    }

    public long get_TotalSeconds()
    {
        return Result();
    }

    public void set_TimeOffsetSeconds(int value)
    {
        return;
    }

}
