// Sekai.TutorialFilterStudio
namespace Sekai;

class TutorialFilterStudio
{
    public TutorialFilterStudio()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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
