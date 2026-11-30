// Sekai.ScreenLayerTutorialUnitQuestion.QuestionData
namespace Sekai;

class ScreenLayerTutorialUnitQuestion.QuestionData
{
    public QuestionData()
    {
        TailCall(System.Object..ctor);
    }

    public Dictionary<UnitType, string> get_AnswerImages()
    {
        return Result();
    }

    public string get_Title()
    {
        return Result();
    }

    public void set_AnswerImages(Dictionary<UnitType, string> value)
    {
        TailCall(Unresolved);
    }

    public void set_Title(string value)
    {
        TailCall(Unresolved);
    }

}
