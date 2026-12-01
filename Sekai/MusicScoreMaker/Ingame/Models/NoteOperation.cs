// Sekai.MusicScoreMaker.Ingame.Models.NoteOperation
namespace Sekai.MusicScoreMaker.Ingame.Models;

class NoteOperation
{
    public NoteOperation(int id, int startLane, int endLane, long ticks)
    {
        return Result();
    }

    public int get_EndLane()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public int get_StartLane()
    {
        return Result();
    }

    public long get_Ticks()
    {
        return Result();
    }

    public static bool op_Equality(NoteOperation left, NoteOperation right)
    {
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        // cmp x8, x9
        return Result();

    B4:
        return Result();
    }

    public static bool op_Inequality(NoteOperation left, NoteOperation right)
    {
        // cmp w8, w11
        // ccmp w9, w12, #0, eq
        // ccmp w10, w13, #0, eq
        if (ArmCondition.EQ) goto B2;
        return Result();

    B2:
        // cmp x9, x8
        return Result();
    }

}
