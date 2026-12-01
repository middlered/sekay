// Sekai.MusicScoreMaker.Ingame.Views.SliderElementInfo
namespace Sekai.MusicScoreMaker.Ingame.Views;

class SliderElementInfo
{
    public SliderElementInfo(string displayName, float minValue, float maxValue, SliderValueType valueType, string format, Func<float> getFloatValue, Action<float> setFloatValue)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_DisplayName()
    {
        return Result();
    }

    public UIElementType get_ElementType()
    {
        return Result();
    }

    public string get_Format()
    {
        return Result();
    }

    public Func<float> get_GetFloatValue()
    {
        return Result();
    }

    public float get_MaxValue()
    {
        return Result();
    }

    public float get_MinValue()
    {
        return Result();
    }

    public Action<float> get_SetFloatValue()
    {
        return Result();
    }

    public SliderValueType get_ValueType()
    {
        return Result();
    }

    private void set_DisplayName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Format(string value)
    {
        TailCall(Unresolved);
    }

    private void set_GetFloatValue(Func<float> value)
    {
        TailCall(Unresolved);
    }

    private void set_MaxValue(float value)
    {
        return;
    }

    private void set_MinValue(float value)
    {
        return;
    }

    private void set_SetFloatValue(Action<float> value)
    {
        TailCall(Unresolved);
    }

    private void set_ValueType(SliderValueType value)
    {
        return;
    }

}
