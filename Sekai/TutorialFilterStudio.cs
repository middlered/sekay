// Sekai.TutorialFilterStudio
namespace Sekai;

class TutorialFilterStudio
{
    public TutorialFilterStudio()
    {
        TailCall(Sekai.SubScreenStudio..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.SubScreenStudio.Awake);
    }

    public GameObject get_ContentObject()
    {
        return Result();
    }

    public ScenarioStudioCamera get_StudioCamera()
    {
        return Result();
    }

}
