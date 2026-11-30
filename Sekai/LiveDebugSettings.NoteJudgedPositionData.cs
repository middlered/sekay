// Sekai.LiveDebugSettings.NoteJudgedPositionData
namespace Sekai;

class LiveDebugSettings.NoteJudgedPositionData
{
    public NoteJudgedPositionData()
    {
        TailCall(System.Object..ctor);
    }

    public float get_BarTime()
    {
        return Result();
    }

    public float get_OffsetTime()
    {
        return Result();
    }

    public Vector3[] get_Positions()
    {
        return Result();
    }

    public float get_Time()
    {
        return Result();
    }

    public void set_BarTime(float value)
    {
        return;
    }

    public void set_OffsetTime(float value)
    {
        return;
    }

    public void set_Positions(Vector3[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Time(float value)
    {
        return;
    }

}
