// Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo
namespace Sekai.MusicScoreMaker.Ingame.Views;

class BarLinePreview.TimeSignatureInfo
{
    public TimeSignatureInfo(int numerator, int denominator)
    {
        CallConstructor<System.Object>(/* … */);
        // cmp w20, #1
        // cmp w19, #1
        return Result();
    }

    public int GetBaseUnit()
    {
        // cmp w8, #6
        // ccmp w9, #0, #0, ge
        if (ArmCondition.EQ) goto B2;
        return Result();

    B2:
        // cmp w8, #7
        return Result();
    }

    public int GetGroupCount()
    {
        // cmp w0, #6
        // ccmp w9, #0, #0, ge
        if (ArmCondition.NE) goto B2;
        // cmp w8, #8

    B2:
        return Result();
    }

    public bool IsCompoundTimeSignature()
    {
        // cmp w8, #6
        // ccmp w9, #0, #0, ge
        if (ArmCondition.EQ) goto B2;
        return Result();

    B2:
        // cmp w8, #7
        return Result();
    }

    public int get_Denominator()
    {
        return Result();
    }

    public int get_Numerator()
    {
        return Result();
    }

    private void set_Denominator(int value)
    {
        return;
    }

    private void set_Numerator(int value)
    {
        return;
    }

}
