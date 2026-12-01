// Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint
namespace Sekai.MusicScoreMaker.Ingame.Models;

class NoteShapeFingerprint
{
    public NoteShapeFingerprint(int laneStart, int laneEnd, NoteCategory category, NoteType type, MusicScoreNoteBase.NoteBaseType noteBaseType, NoteDirection direction, float speedRatio, NoteLineType noteLineType, bool isSkip)
    {
        return Result();
    }

    public bool Equals(NoteShapeFingerprint other)
    {
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        return Result();

    B9:
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        // cmp x8, x1
        if (ArmCondition.NE) goto B14;
        // cmp x8, x9
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static NoteShapeFingerprint FromNote(MusicScoreNoteBase note)
    {
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        return Result();
    }

    public NoteShapeFingerprint Mirror(int laneCount)
    {
        // cmp w10, #2
        // cmp w10, #1
        return Result();
    }

    public NoteShapeFingerprint ToPositionOnly()
    {
        return Result();
    }

    public static bool op_Equality(NoteShapeFingerprint left, NoteShapeFingerprint right)
    {
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        return Result();

    B9:
        return Result();
    }

    public static bool op_Inequality(NoteShapeFingerprint left, NoteShapeFingerprint right)
    {
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B9;
        // cmp w9, w8
        return Result();

    B9:
        return Result();
    }

}
