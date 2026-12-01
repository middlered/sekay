// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.DefaultTabView
namespace Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab;

class DefaultTabView
{
    public DefaultTabView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(string title, bool isSelected)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.Show(/* … */);
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.TabViewBase.ApplySelected);

    B3:
        UnresolvedCall();
    }

}
