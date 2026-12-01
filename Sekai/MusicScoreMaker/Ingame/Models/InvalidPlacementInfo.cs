// Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo
namespace Sekai.MusicScoreMaker.Ingame.Models;

class InvalidPlacementInfo
{
    public InvalidPlacementInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public int get_ActualComboCount()
    {
        return Result();
    }

    public int get_ActualTapNotesCount()
    {
        return Result();
    }

    public int get_ComboCountMaximum()
    {
        return Result();
    }

    public int get_ComboCountMinimum()
    {
        return Result();
    }

    public long get_CorrectBarStartTicks()
    {
        return Result();
    }

    public long get_EndTicks()
    {
        return Result();
    }

    public int get_EstimatedMeshCount()
    {
        return Result();
    }

    public float get_GapActualSec()
    {
        return Result();
    }

    public float get_GapThresholdSec()
    {
        return Result();
    }

    public List<int> get_Ids()
    {
        return Result();
    }

    public int get_MeshPoolLimit()
    {
        return Result();
    }

    public int get_NoteDensityActualCount()
    {
        return Result();
    }

    public int get_NoteDensityThreshold()
    {
        return Result();
    }

    public float get_NoteDensityWindowSec()
    {
        return Result();
    }

    public MeshOverflowSpeedType get_OverflowSpeedType()
    {
        return Result();
    }

    public int get_OverlapLaneEnd()
    {
        return Result();
    }

    public int get_OverlapLaneStart()
    {
        return Result();
    }

    public int get_TapNotesMinimum()
    {
        return Result();
    }

    public long get_Ticks()
    {
        return Result();
    }

    public InvalidPlacementType get_Type()
    {
        return Result();
    }

    public void set_ActualComboCount(int value)
    {
        return;
    }

    public void set_ActualTapNotesCount(int value)
    {
        return;
    }

    public void set_ComboCountMaximum(int value)
    {
        return;
    }

    public void set_ComboCountMinimum(int value)
    {
        return;
    }

    public void set_CorrectBarStartTicks(long value)
    {
        return;
    }

    public void set_EndTicks(long value)
    {
        return;
    }

    public void set_EstimatedMeshCount(int value)
    {
        return;
    }

    public void set_GapActualSec(float value)
    {
        return;
    }

    public void set_GapThresholdSec(float value)
    {
        return;
    }

    public void set_Ids(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_MeshPoolLimit(int value)
    {
        return;
    }

    public void set_NoteDensityActualCount(int value)
    {
        return;
    }

    public void set_NoteDensityThreshold(int value)
    {
        return;
    }

    public void set_NoteDensityWindowSec(float value)
    {
        return;
    }

    public void set_OverflowSpeedType(MeshOverflowSpeedType value)
    {
        return;
    }

    public void set_OverlapLaneEnd(int value)
    {
        return;
    }

    public void set_OverlapLaneStart(int value)
    {
        return;
    }

    public void set_TapNotesMinimum(int value)
    {
        return;
    }

    public void set_Ticks(long value)
    {
        return;
    }

    public void set_Type(InvalidPlacementType value)
    {
        return;
    }

}
