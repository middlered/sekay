// Sekai.CharacterArchive.Archive.CharacterArchiveVoicePageContainer
namespace Sekai.CharacterArchive.Archive;

class CharacterArchiveVoicePageContainer
{
    public CharacterArchiveVoicePageContainer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public GachaCategoryVoicePageView get_GachaPageView()
    {
        return Result();
    }

    public LiveCategoryVoicePageView get_LivePageView()
    {
        return Result();
    }

    public OneWordCategoryVoicePageView get_OneWordPageView()
    {
        return Result();
    }

    public TrainingCategoryVoicePageView get_TrainingPageView()
    {
        return Result();
    }

}
