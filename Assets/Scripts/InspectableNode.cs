using UnityEngine;

// Attached to 3D models so tapping them displays their definition or solves in-scene tasks
public class InspectableNode : MonoBehaviour
{
    public string componentTitle = "Component Name";
    [TextArea(2, 4)]
    public string componentDescription = "Plain-English explanation of what this OS memory hardware/structure does.";

    // Set to 0, 1, 2, or 3 on Frame_0, Frame_1, Frame_2, Frame_3, and 99 on Hard_Disk_Cylinder
    public int validChallengeID = -1;
}