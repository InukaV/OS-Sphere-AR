using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class StepThroughEngine : MonoBehaviour
{
    [Header("5 Required Learning Modules")]
    public LessonDataSO[] allModules;
    private int currentModuleIndex = 0;
    private int currentStepIndex = 0;

    [Header("3D Scene Objects")]
    public Transform memoryBoardRoot;
    public Transform[] movablePageBlocks;      // Size 4: Page_0, Page_1, Page_2, Page_3
    public Transform[] stationTargets;         // Size 8: 0=CPU, 1=MMU, 2=PageTable, 3=Frame0, 4=Frame1, 5=Frame2, 6=Frame3, 7=HardDisk
    public float hoverHeightOffset = 0.25f;    // Lifts the Page block slightly above the target
    public GameObject fragmentationWarningObj; // Fragmentation_Warning_Cube
    public GameObject busLayersGroup;          // BusLayers_Group

    [Header("UI References")]
    public TMP_Text moduleHeaderText;
    public TMP_Text bloomObjectiveText;
    public TMP_Text subtitleText;
    public TMP_Text codeDisplayText;
    public TMP_Text inspectPopupText;
    public GameObject challengeBanner;
    public TMP_Text challengePromptText;
    public GameObject guideModalPanel;
    public AudioSource narrationAudioSource;

    private bool waitingForChallengeTap = false;
    private int targetChallengeID = -1;
    private Vector3 currentTargetWorldPos;
    private Transform activeMovingBlock;

    void Start()
    {
        LoadModule(0);
    }

    void Update()
    {
        // 1. Smoothly move the active 3D Page block with safety checks
        if (activeMovingBlock != null)
        {
            activeMovingBlock.position = Vector3.Lerp(
                activeMovingBlock.position,
                currentTargetWorldPos,
                Time.deltaTime * 4f
            );
        }

        // 2. Cross-Platform Tap Detection
        bool tapped = false;
        Vector2 screenPos = Vector2.zero;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            {
                tapped = true;
                screenPos = Input.GetTouch(0).position;
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
            {
                tapped = true;
                screenPos = Input.mousePosition;
            }
        }

        if (tapped && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                InspectableNode node = hit.collider.GetComponentInParent<InspectableNode>();
                if (node != null && inspectPopupText != null)
                {
                    inspectPopupText.text = $"<b>{node.componentTitle}:</b> {node.componentDescription}";

                    if (waitingForChallengeTap && node.validChallengeID == targetChallengeID)
                    {
                        waitingForChallengeTap = false;
                        if (challengeBanner != null) challengeBanner.SetActive(false);
                        inspectPopupText.text = "<color=#56B4E9><b>Correct!</b> In-scene task solved. Advancing...</color>";
                        NextStep();
                    }
                    else if (waitingForChallengeTap)
                    {
                        inspectPopupText.text = "<color=#D55E00><b>Incorrect target!</b> Read the prompt and tap the right 3D component.</color>";
                    }
                }
            }
        }
    }

    public void LoadModule(int index)
    {
        if (allModules == null || index < 0 || index >= allModules.Length || allModules[index] == null) return;
        currentModuleIndex = index;
        currentStepIndex = 0;
        ApplyCurrentStep();
    }

    public void NextStep()
    {
        if (waitingForChallengeTap) return;
        if (allModules == null || currentModuleIndex < 0 || currentModuleIndex >= allModules.Length || allModules[currentModuleIndex] == null) return;

        LessonDataSO mod = allModules[currentModuleIndex];
        if (mod.steps != null && currentStepIndex < mod.steps.Length - 1)
        {
            currentStepIndex++;
            ApplyCurrentStep();
        }
    }

    public void PreviousStep()
    {
        waitingForChallengeTap = false;
        if (currentStepIndex > 0)
        {
            currentStepIndex--;
            ApplyCurrentStep();
        }
    }

    private void ApplyCurrentStep()
    {
        if (allModules == null || currentModuleIndex < 0 || currentModuleIndex >= allModules.Length || allModules[currentModuleIndex] == null) return;
        LessonDataSO mod = allModules[currentModuleIndex];
        if (mod.steps == null || mod.steps.Length == 0 || currentStepIndex >= mod.steps.Length) return;

        LessonStep step = mod.steps[currentStepIndex];
        if (step == null) return;

        if (moduleHeaderText != null) moduleHeaderText.text = $"{mod.moduleTitle}\n<size=16>{mod.moduleLinkTag}</size>";
        if (bloomObjectiveText != null) bloomObjectiveText.text = mod.bloomObjective;
        if (subtitleText != null) subtitleText.text = $"<b>Step {currentStepIndex + 1}/{mod.steps.Length} ({step.stepTitle}):</b> {step.subtitleNarrationText}";

        // Highlight active line of code
        if (codeDisplayText != null && mod.codeLines != null)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < mod.codeLines.Length; i++)
            {
                if (i == step.highlightedCodeLineIndex)
                    sb.AppendLine($"<mark=#E69F0066><b>> {mod.codeLines[i]}</b></mark>");
                else
                    sb.AppendLine($"  {mod.codeLines[i]}");
            }
            codeDisplayText.text = sb.ToString();
        }

        // Safe 3D Station Target positioning
        int stationIdx = (int)step.targetStation;
        if (movablePageBlocks != null && step.activePageObjectIndex >= 0 && step.activePageObjectIndex < movablePageBlocks.Length && movablePageBlocks[step.activePageObjectIndex] != null &&
            stationTargets != null && stationIdx >= 0 && stationIdx < stationTargets.Length && stationTargets[stationIdx] != null)
        {
            activeMovingBlock = movablePageBlocks[step.activePageObjectIndex];
            float scaleFactor = (memoryBoardRoot != null) ? memoryBoardRoot.localScale.y : 1f;
            currentTargetWorldPos = stationTargets[stationIdx].position + (Vector3.up * hoverHeightOffset * scaleFactor);
        }

        if (fragmentationWarningObj != null)
            fragmentationWarningObj.SetActive(step.showFragmentationWarning);

        if (narrationAudioSource != null && step.voiceoverClip != null)
        {
            narrationAudioSource.Stop();
            narrationAudioSource.clip = step.voiceoverClip;
            narrationAudioSource.Play();
        }

        waitingForChallengeTap = step.requiresUserTapChallenge;
        targetChallengeID = step.expectedChallengeNodeID;

        // Reset stuck "Incorrect target!" message whenever a new step or module loads
        if (inspectPopupText != null)
        {
            inspectPopupText.text = waitingForChallengeTap
                ? "<color=#E69F00><b>Challenge Active:</b> Tap the correct 3D component on the board!</color>"
                : "Tap any 3D component on the board to inspect it.";
        }

        if (challengeBanner != null)
        {
            challengeBanner.SetActive(waitingForChallengeTap);
            if (challengePromptText != null) challengePromptText.text = step.challengePrompt;
        }
    }

    public void OnRotationSliderChanged(float angle)
    {
        if (memoryBoardRoot != null)
            memoryBoardRoot.localEulerAngles = new Vector3(0, angle, 0);
    }

    public void OnScaleSliderChanged(float scaleVal)
    {
        if (memoryBoardRoot != null)
            memoryBoardRoot.localScale = Vector3.one * scaleVal;
    }

    public void ToggleBusLayers()
    {
        if (busLayersGroup != null)
            busLayersGroup.SetActive(!busLayersGroup.activeSelf);
    }

    public void ToggleGuideModal()
    {
        if (guideModalPanel != null)
            guideModalPanel.SetActive(!guideModalPanel.activeSelf);
    }
}