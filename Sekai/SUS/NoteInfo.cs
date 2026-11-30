// Sekai.SUS.NoteInfo
namespace Sekai.SUS;

class NoteInfo
{
    public NoteInfo(int bar, float barProgress, int lane, int width, NoteCategory category, NoteType type, NoteDirection direction, NoteLineType lineType, float speedRatio, int longNo = -1)
    {
        CallConstructor<System.Object>(/* … */);
        // cmp w22, #0xe
        return Result();
    }

    public void Update(NoteCategory category, NoteType type, NoteDirection direction, NoteLineType lineType, float speedRatio, int longNo = -1)
    {
        if (w1 == 0) goto B9;
        // cmp w1, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, #4
        if (ArmCondition.NE) goto B4;
        goto B8;

    B4:
        // cmp w1, #3
        if (ArmCondition.NE) goto B7;
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;
        goto B8;

    B7:
        // cmp w8, #5
        // ccmp w1, #1, #0, eq

    B8:

    B9:
        if (w2 == 0) goto B11;

    B11:
        if (w3 == 0) goto B13;

    B13:
        if (w4 == 0) goto B15;

    B15:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B17:
        // cmn w19, #1
        if (ArmCondition.EQ) goto B19;

    B19:
        return;
    }

    public int get_Bar()
    {
        return Result();
    }

    public float get_BarProgress()
    {
        return Result();
    }

    public NoteCategory get_Category()
    {
        return Result();
    }

    public NoteDirection get_Direction()
    {
        return Result();
    }

    public bool get_IsSkip()
    {
        return Result();
    }

    public int get_Lane()
    {
        return Result();
    }

    public NoteLineType get_LineType()
    {
        return Result();
    }

    public int get_LongNo()
    {
        return Result();
    }

    public float get_SpeedRatio()
    {
        return Result();
    }

    public NoteType get_Type()
    {
        return Result();
    }

    public int get_Width()
    {
        return Result();
    }

    private void set_Bar(int value)
    {
        return;
    }

    private void set_BarProgress(float value)
    {
        return;
    }

    private void set_Category(NoteCategory value)
    {
        return;
    }

    private void set_Direction(NoteDirection value)
    {
        return;
    }

    private void set_IsSkip(bool value)
    {
        return;
    }

    private void set_Lane(int value)
    {
        return;
    }

    private void set_LineType(NoteLineType value)
    {
        return;
    }

    private void set_LongNo(int value)
    {
        return;
    }

    public void set_SpeedRatio(float value)
    {
        return;
    }

    private void set_Type(NoteType value)
    {
        return;
    }

    private void set_Width(int value)
    {
        return;
    }

}
