using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizAndSafetyManager : MonoBehaviour
{
    [System.Serializable]
    public class QuizQuestion
    {
        [TextArea(2, 4)] public string questionPrompt;
        public string[] options = new string[4];
        public int correctOptionIndex;
        [TextArea(2, 3)] public string explanation;
    }

    [Header("20 Unique Questions (10 Pre-Quiz + 10 Post-Quiz)")]
    public List<QuizQuestion> preQuizQuestions = new List<QuizQuestion>();
    public List<QuizQuestion> postQuizQuestions = new List<QuizQuestion>();

    [Header("Quiz Modal UI References")]
    public GameObject quizModalPanel;
    public TextMeshProUGUI quizHeaderTitleText;
    public TextMeshProUGUI questionPromptText;
    public Button[] optionButtons = new Button[4];
    public TextMeshProUGUI[] optionButtonTexts = new TextMeshProUGUI[4];
    public TextMeshProUGUI instantFeedbackText;
    public Button nextQuestionButton;

    [Header("Top Bar Score Summary")]
    public TextMeshProUGUI savedScoreSummaryText;

    [Header("Safety & Guide Modal UI References")]
    public GameObject safetyPrivacyStartupModal;
    public GameObject guideModalPanel;

    private List<QuizQuestion> activeQuestionList;
    private int currentQuestionIndex = 0;
    private int currentScore = 0;
    private bool isPostQuiz = false;
    private bool questionAnswered = false;

    private int savedPreQuizScore = 0;
    private int savedPostQuizScore = 0;

    private void Awake()
    {
        if (preQuizQuestions == null || preQuizQuestions.Count < 10 ||
            postQuizQuestions == null || postQuizQuestions.Count < 10)
        {
            PopulateAll20Questions();
        }
    }

    private void Start()
    {
        savedPreQuizScore = PlayerPrefs.GetInt("PreQuizScore", 0);
        savedPostQuizScore = PlayerPrefs.GetInt("PostQuizScore", 0);
        UpdateScoreSummaryUI();

        if (safetyPrivacyStartupModal != null)
            safetyPrivacyStartupModal.SetActive(true);

        if (quizModalPanel != null)
            quizModalPanel.SetActive(false);

        if (guideModalPanel != null)
            guideModalPanel.SetActive(false);
    }

    [ContextMenu("Load All 20 Default OS Questions (10 Pre + 10 Post)")]
    public void PopulateAll20Questions()
    {
        // ================= 10 PRE-QUIZ QUESTIONS (BASELINE) =================
        preQuizQuestions = new List<QuizQuestion>
        {
            new QuizQuestion
            {
                questionPrompt = "Pre-Q1 (Mod 1): A 4 KB RAM frame is allocated to a 3 KB process, leaving 1 KB of unused space trapped inside that frame. What is this called?",
                options = new string[] { "External Fragmentation", "Internal Fragmentation", "Page Fault", "Thrashing" },
                correctOptionIndex = 1,
                explanation = "Correct! Internal fragmentation occurs when fixed-sized memory blocks leave unused space inside an allocated partition/frame."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q2 (Mod 1): Total free RAM is 10 KB, but it is split into non-contiguous 2 KB holes, preventing a 6 KB process from loading. What is this called?",
                options = new string[] { "External Fragmentation", "Internal Fragmentation", "Demand Paging", "Belady's Anomaly" },
                correctOptionIndex = 0,
                explanation = "Correct! External fragmentation happens when enough total free memory exists, but it is not contiguous."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q3 (Mod 2): Which hardware component translates a CPU-generated logical address (p, d) into a physical RAM address (f, d) at runtime?",
                options = new string[] { "Hard Disk Controller", "Arithmetic Logic Unit (ALU)", "Memory Management Unit (MMU)", "Scheduler" },
                correctOptionIndex = 2,
                explanation = "Correct! The MMU translates logical addresses from the CPU into physical RAM addresses using the Page Table."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q4 (Mod 2): During logical-to-physical address translation in paging, what happens to the page offset (d)?",
                options = new string[] { "It is replaced by the frame number", "It remains unchanged and is appended to the frame number", "It is multiplied by page size", "It is stored on disk" },
                correctOptionIndex = 1,
                explanation = "Correct! Because pages and frames have the exact same fixed size, the offset d remains identical."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q5 (Mod 3): What does a Valid-Invalid bit set to 0 (Invalid) in a Page Table Entry indicate when the CPU requests that page?",
                options = new string[] { "The page is in CPU cache", "The page is not in physical RAM, triggering a Page Fault trap", "The page is read-only", "The RAM frame is corrupted" },
                correctOptionIndex = 1,
                explanation = "Correct! An invalid bit (0) traps to the OS kernel (Page Fault handler) so the missing page can be fetched from disk."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q6 (Mod 3): Where do pages reside when they are marked Invalid (0) in the Page Table during demand paging?",
                options = new string[] { "In the ALU registers", "On secondary backing store (Hard Disk / Swap Space)", "Inside the address bus", "In the TLB" },
                correctOptionIndex = 1,
                explanation = "Correct! Pages not currently loaded into physical RAM frames are stored on secondary backing store (disk/swap)."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q7 (Mod 4): When physical RAM is completely full and a page fault occurs, what must the OS do?",
                options = new string[] { "Reboot the computer", "Run a Page Replacement algorithm to select a victim frame to evict", "Delete the Page Table", "Halt the CPU permanently" },
                correctOptionIndex = 1,
                explanation = "Correct! When no free frames exist, the OS selects a victim page to evict using a Page Replacement policy (FIFO, Optimal, LRU)."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q8 (Mod 4): Why does the OS check the Dirty (Modify) bit of a victim page before evicting it from RAM?",
                options = new string[] { "To see if the page was modified and must be written back to disk", "To check for malware", "To measure CPU clock speed", "To calculate internal fragmentation" },
                correctOptionIndex = 0,
                explanation = "Correct! If the dirty bit is 1, changes made in RAM must be saved to disk before the frame is overwritten."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q9 (Mod 5): What is the primary symptom of system Thrashing in an operating system?",
                options = new string[] { "High CPU utilization and zero disk activity", "Extreme page fault rate where the OS spends more time swapping than executing", "Faster program execution", "Zero internal fragmentation" },
                correctOptionIndex = 1,
                explanation = "Correct! Thrashing occurs when processes lack enough frames for their Working Set, causing constant page faulting and collapsing CPU utilization."
            },
            new QuizQuestion
            {
                questionPrompt = "Pre-Q10 (Mod 5): What does a process's Working Set represent?",
                options = new string[] { "The total size of the hard disk", "The set of pages actively referenced by the process within a recent time window", "The number of CPU cores", "Unused RAM frames" },
                correctOptionIndex = 1,
                explanation = "Correct! The Working Set is the collection of pages a process is actively using within its current locality window."
            }
        };

        // ================= 10 POST-QUIZ QUESTIONS (APPLIED EVALUATION) =================
        postQuizQuestions = new List<QuizQuestion>
        {
            new QuizQuestion
            {
                questionPrompt = "Post-Q1 (Mod 1): Which memory management technique eliminates External Fragmentation by allowing a process's physical memory to be non-contiguous?",
                options = new string[] { "First-Fit Contiguous Allocation", "Paging", "Fixed Partitioning", "Batch Processing" },
                correctOptionIndex = 1,
                explanation = "Correct! Paging divides logical memory into fixed-size pages that can map to any available physical RAM frame, eliminating external fragmentation."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q2 (Mod 1): Under First-Fit contiguous allocation, if the OS compacts memory to resolve external fragmentation, what is the main trade-off?",
                options = new string[] { "High CPU overhead from copying and relocating processes in RAM", "It deletes user files on disk", "It disables the MMU", "It increases external fragmentation" },
                correctOptionIndex = 0,
                explanation = "Correct! Compaction merges free holes into one contiguous block, but moving processes in RAM consumes significant CPU time."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q3 (Mod 2): A logical address has Page p = 2 and Offset d = 140. If the Page Table maps Page 2 -> Frame 5 (frame size = 1024 bytes), what happens during translation?",
                options = new string[] { "MMU outputs Frame 2, Offset 5", "MMU replaces p=2 with f=5 and keeps offset d=140", "MMU triggers a page fault", "MMU writes to disk" },
                correctOptionIndex = 1,
                explanation = "Correct! The MMU looks up index 2 in the Page Table, retrieves Frame 5, and pairs it directly with the unchanged offset 140."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q4 (Mod 2): Why do modern CPUs include a Translation Lookaside Buffer (TLB) inside the MMU?",
                options = new string[] { "To avoid a double memory access penalty by caching recent Page Table translations", "To cool down the CPU", "To store permanent files like a hard drive", "To replace the ALU" },
                correctOptionIndex = 0,
                explanation = "Correct! Because the Page Table sits in RAM, looking it up takes an extra memory cycle; the TLB hardware cache speeds up address translation."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q5 (Mod 3): Put the Page Fault handling sequence in the correct chronological order:",
                options = new string[] { "1. Restart instruction -> 2. Trap to OS -> 3. Disk I/O", "1. Trap to OS -> 2. Fetch page from Disk to RAM -> 3. Update Page Table (v=1) -> 4. Restart instruction", "1. Format Disk -> 2. Reboot", "1. Update Page Table -> 2. Delete RAM" },
                correctOptionIndex = 1,
                explanation = "Correct! A page fault traps to the OS, reads the page from disk into a free frame, updates the Page Table valid bit to 1, and restarts the instruction."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q6 (Mod 3): Which operation dominates the Effective Access Time (EAT) during a Page Fault?",
                options = new string[] { "Checking the valid bit in the Page Table", "Restarting the CPU program counter", "Page-in I/O transfer time from secondary storage (Hard Disk/SSD)", "Updating the frame number in the Page Table" },
                correctOptionIndex = 2,
                explanation = "Correct! Disk/swap I/O takes milliseconds (thousands of times slower than nanosecond RAM access), making page fault rate critical to performance."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q7 (Mod 4): Why is the Least Recently Used (LRU) page replacement algorithm widely used in practice instead of Optimal (OPT) replacement?",
                options = new string[] { "LRU produces fewer page faults than OPT", "OPT is impossible to implement in a real OS because it requires knowing future page requests", "LRU does not use a Page Table", "OPT causes Belady's Anomaly" },
                correctOptionIndex = 1,
                explanation = "Correct! Optimal replacement requires future knowledge of memory references, so real operating systems approximate it using LRU (past reference history)."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q8 (Mod 4): Which page replacement algorithm can suffer from Belady's Anomaly (where adding more RAM frames paradoxically increases page faults)?",
                options = new string[] { "FIFO (First-In, First-Out)", "Optimal (OPT)", "LRU (Least Recently Used)", "Working Set Model" },
                correctOptionIndex = 0,
                explanation = "Correct! FIFO is not a stack algorithm and can experience more page faults when given more physical frames (Belady's Anomaly)."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q9 (Mod 5): If an naive OS notices low CPU utilization during Thrashing and loads EVEN MORE processes into RAM, what happens?",
                options = new string[] { "Thrashing resolves immediately", "Each process gets even fewer frames, causing page faults to spiral further and CPU utilization to collapse", "Disk I/O drops to zero", "RAM capacity doubles" },
                correctOptionIndex = 1,
                explanation = "Correct! Increasing the degree of multiprogramming during thrashing steals frames from already-starved processes, worsening the page fault spiral."
            },
            new QuizQuestion
            {
                questionPrompt = "Post-Q10 (Mod 5): How does the OS recover from Thrashing using Working Set / Page-Fault Frequency control?",
                options = new string[] { "By suspending one or more processes and reallocating their frames so remaining processes fit their Working Sets", "By shrinking page sizes to 1 byte", "By turning off virtual memory", "By running FIFO replacement" },
                correctOptionIndex = 0,
                explanation = "Correct! Swapping out/suspending a process reduces the degree of multiprogramming so active processes have enough frames to satisfy their Working Set."
            }
        };
    }

    public void AcceptSafetyAndPrivacy()
    {
        if (safetyPrivacyStartupModal != null)
            safetyPrivacyStartupModal.SetActive(false);
    }

    public void ToggleGuideModal(bool show)
    {
        if (guideModalPanel != null)
            guideModalPanel.SetActive(show);
    }

    public void StartPreQuiz()
    {
        StartQuiz(false);
    }

    public void StartPostQuiz()
    {
        StartQuiz(true);
    }

    private void StartQuiz(bool postQuizMode)
    {
        if (preQuizQuestions == null || preQuizQuestions.Count < 10 ||
            postQuizQuestions == null || postQuizQuestions.Count < 10)
        {
            PopulateAll20Questions();
        }

        isPostQuiz = postQuizMode;
        activeQuestionList = isPostQuiz ? postQuizQuestions : preQuizQuestions;
        currentQuestionIndex = 0;
        currentScore = 0;

        if (quizModalPanel != null)
            quizModalPanel.SetActive(true);

        DisplayCurrentQuestion();
    }

    private void DisplayCurrentQuestion()
    {
        questionAnswered = false;
        QuizQuestion q = activeQuestionList[currentQuestionIndex];

        if (quizHeaderTitleText != null)
        {
            string modeTitle = isPostQuiz ? "Post-Quiz Assessment (10 Applied Questions)" : "Pre-Quiz Baseline (10 Concept Questions)";
            quizHeaderTitleText.text = $"{modeTitle} — Q{currentQuestionIndex + 1}/{activeQuestionList.Count}";
        }

        if (questionPromptText != null)
            questionPromptText.text = q.questionPrompt;

        if (instantFeedbackText != null)
            instantFeedbackText.text = "Select an option above.";

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] != null)
                optionButtons[i].interactable = true;

            if (i < optionButtonTexts.Length && optionButtonTexts[i] != null && i < q.options.Length)
                optionButtonTexts[i].text = q.options[i];
        }

        if (nextQuestionButton != null)
            nextQuestionButton.interactable = false;
    }

    public void SubmitAnswer(int selectedIndex)
    {
        if (questionAnswered) return;
        questionAnswered = true;

        QuizQuestion q = activeQuestionList[currentQuestionIndex];
        bool isCorrect = (selectedIndex == q.correctOptionIndex);

        if (isCorrect)
        {
            currentScore++;
            if (instantFeedbackText != null)
                instantFeedbackText.text = $"<color=#009E73><b>{q.explanation}</b></color>";
        }
        else
        {
            string correctAns = q.options[q.correctOptionIndex];
            if (instantFeedbackText != null)
                instantFeedbackText.text = $"<color=#D55E00><b>Incorrect.</b> Correct Answer: {correctAns}</color>\n{q.explanation}";
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] != null)
                optionButtons[i].interactable = false;
        }

        if (nextQuestionButton != null)
            nextQuestionButton.interactable = true;
    }

    public void NextQuestion()
    {
        currentQuestionIndex++;
        if (currentQuestionIndex < activeQuestionList.Count)
        {
            DisplayCurrentQuestion();
        }
        else
        {
            FinishQuiz();
        }
    }

    private void FinishQuiz()
    {
        if (isPostQuiz)
        {
            savedPostQuizScore = currentScore;
            PlayerPrefs.SetInt("PostQuizScore", savedPostQuizScore);
        }
        else
        {
            savedPreQuizScore = currentScore;
            PlayerPrefs.SetInt("PreQuizScore", savedPreQuizScore);
        }
        PlayerPrefs.Save();

        UpdateScoreSummaryUI();

        if (quizModalPanel != null)
            quizModalPanel.SetActive(false);
    }

    private void UpdateScoreSummaryUI()
    {
        if (savedScoreSummaryText != null)
        {
            int gainPercent = (savedPostQuizScore - savedPreQuizScore) * 10;
            string sign = gainPercent >= 0 ? "+" : "";
            savedScoreSummaryText.text = $"Pre-Quiz: {savedPreQuizScore}/10 | Post-Quiz: {savedPostQuizScore}/10 | Gain: {sign}{gainPercent}%";
        }
    }
}