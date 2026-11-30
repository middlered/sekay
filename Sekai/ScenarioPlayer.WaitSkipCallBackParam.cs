// Sekai.ScenarioPlayer.WaitSkipCallBackParam
namespace Sekai;

class ScenarioPlayer.WaitSkipCallBackParam
{
    public WaitSkipCallBackParam()
    {
        TailCall(System.Object..ctor);
    }

    public Action<ScenarioPlayer.WaitSkipCallBackParam> get_CallBack()
    {
        return Result();
    }

    public object get_Obj()
    {
        return Result();
    }

    public ScenarioSnippet get_Snippet()
    {
        return Result();
    }

    public void set_CallBack(Action<ScenarioPlayer.WaitSkipCallBackParam> value)
    {
        TailCall(Unresolved);
    }

    public void set_Obj(object value)
    {
        TailCall(Unresolved);
    }

    public void set_Snippet(ScenarioSnippet value)
    {
        TailCall(Unresolved);
    }

}
