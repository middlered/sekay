// Sekai.AreaObjectCharacter.WalkPathPlayData
namespace Sekai;

class AreaObjectCharacter.WalkPathPlayData
{
    public WalkPathPlayData()
    {
        TailCall(System.Object..ctor);
    }

    public int get_CurrentIndex()
    {
        return Result();
    }

    public PanoramaAreaWalkPathSnippet get_CurrentPath()
    {
        return Result();
    }

    public PanoramaAreaWalkPathData get_Data()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public float get_Progress()
    {
        return Result();
    }

    public void set_CurrentIndex(int value)
    {
        return;
    }

    public void set_CurrentPath(PanoramaAreaWalkPathSnippet value)
    {
        TailCall(Unresolved);
    }

    public void set_Data(PanoramaAreaWalkPathData value)
    {
        TailCall(Unresolved);
    }

    public void set_Duration(float value)
    {
        return;
    }

    public void set_Progress(float value)
    {
        return;
    }

}
