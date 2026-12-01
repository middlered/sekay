// Sekai.MusicScoreMaker.Ingame.Views.CheckBoxElementInfo
namespace Sekai.MusicScoreMaker.Ingame.Views;

class CheckBoxElementInfo
{
    public CheckBoxElementInfo(string displayName, Func<bool> getBoolValue, Action<bool> setBoolValue)
    {
        CallConstructor<System.Object>(/* … */);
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

    public Func<bool> get_GetBoolValue()
    {
        return Result();
    }

    public Action<bool> get_SetBoolValue()
    {
        return Result();
    }

    private void set_DisplayName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_GetBoolValue(Func<bool> value)
    {
        TailCall(Unresolved);
    }

    private void set_SetBoolValue(Action<bool> value)
    {
        TailCall(Unresolved);
    }

}
