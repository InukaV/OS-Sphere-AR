using UnityEngine;

public enum TargetStation
{
    CPU = 0,
    MMU = 1,
    PageTable = 2,
    Frame0 = 3,
    Frame1 = 4,
    Frame2 = 5,
    Frame3 = 6,
    HardDisk = 7
}

[System.Serializable]
public class LessonStep
{
    public string stepTitle;
    [TextArea(2, 4)] public string subtitleNarrationText;
    public AudioClip voiceoverClip;
    public int highlightedCodeLineIndex;

    [Header("3D Visual State Changes (Auto-Snaps to Target!)")]
    public int activePageObjectIndex = 0; // 0 = Page_0, 1 = Page_1, 2 = Page_2, 3 = Page_3
    public TargetStation targetStation = TargetStation.MMU;
    public bool showFragmentationWarning = false;

    [Header("In-Scene Problem-Solving Task")]
    public bool requiresUserTapChallenge = false;
    [TextArea(1, 2)] public string challengePrompt;
    public int expectedChallengeNodeID = 0;
}

[System.Serializable]
public class QuizQuestion
{
    [TextArea(2, 4)] public string questionText;
    public string[] options = new string[4];
    public int correctOptionIndex;
    [TextArea(2, 3)] public string explanationFeedback;
}

[CreateAssetMenu(fileName = "OS_Module", menuName = "AR_OS_App/Lesson Module Data")]
public class LessonDataSO : ScriptableObject
{
    public string moduleTitle = "Module 1: Contiguous Allocation & Fragmentation";
    public string moduleLinkTag = "Linked to Module: Operating Systems";
    public string bloomObjective = "Objective (Analyse): Distinguish internal vs. external fragmentation.";

    [TextArea(4, 8)]
    public string[] codeLines;
    public LessonStep[] steps;
}