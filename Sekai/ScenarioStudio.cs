// Sekai.ScenarioStudio
namespace Sekai;

class ScenarioStudio
{
    public ScenarioStudio()
    {
        TailCall(Sekai.SubScreenStudio..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.SubScreenStudio.Awake);
    }

    public GameObject get_ScenarioObject()
    {
        return Result();
    }

    public ScenarioStudioCamera get_StudioCamera()
    {
        return Result();
    }

}
