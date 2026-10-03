using UnityEngine;

public class LawyerStoryManager : MonoBehaviour
{
    public static LawyerStoryManager Instance { get; private set; }

    public GameState State => GameManager.Instance.State;

    [Header("Story State")]
    public LawyerStoryState StoryState = new LawyerStoryState();

    [Header("Managers")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private ChoiceManager choiceManager;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private DayManager dayManager;


 
    // UNITY


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }


    // START STORY
    

    public void StartStory()
    {
        Debug.Log("=== LAWYER STORY START ===");

        ResetStoryState();

        if (choiceManager != null)
        {
            choiceManager.HideChoices();
        }

        // Make sure the dialogue box is visible when the Lawyer story begins.
        if (dialogueManager != null &&
            dialogueManager.dialogueUI != null &&
            dialogueManager.dialogueUI.dialogueBox != null)
        {
            dialogueManager.dialogueUI.dialogueBox.SetActive(true);
        }

        StartScene1();
    }

    private void ResetStoryState()
    {
        StoryState.Reset();

        Debug.Log("Lawyer story state reset.");
    }


    // HELPER METHODS
   

    private void AdvanceTime(int minutes)
    {
        if (timeManager != null)
        {
            timeManager.AdvanceTime(minutes);
        }
    }

    private void ChangeEnergy(int amount)
    {
        State.energy += amount;

        // Prevent energy from going below zero.
        if (State.energy < 0)
        {
            State.energy = 0;
        }

        // Prevent energy from going above the maximum.
        if (State.energy > 20)
        {
            State.energy = 20;
        }
    }

    private void AddCarryingGold(int amount)
    {
        State.carryingGold += amount;
    }

    private void DepositCarryingGold()
    {
        State.depositedGold += State.carryingGold;
        State.carryingGold = 0;
    }


    // DIALOGUE HELPERS


    private DialogueLine Narration(string text)
    {
        return new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = text
        };
    }

    private DialogueLine Thief(string text)
    {
        return new DialogueLine
        {
            speaker = "Thief [Lawyer]",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Left,
            type = DialogueType.Dialogue,
            text = text
        };
    }

    private DialogueLine ThiefMonologue(string text)
    {
        return new DialogueLine
        {
            speaker = "Thief [Lawyer]",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Left,
            type = DialogueType.InternalMonologue,
            text = text
        };
    }

    private DialogueLine Sumi(string text)
    {
        return new DialogueLine
        {
            speaker = "Sumi",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }

    private DialogueLine BankClerk(string text)
    {
        return new DialogueLine
        {
            speaker = "Bank Clerk",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }

    private DialogueLine Judge(string text)
    {
        return new DialogueLine
        {
            speaker = "Judge",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }

    private void ShowDialogue(DialogueLine[] lines)
    {
        dialogueManager.StartDialogue(lines);
    }

    private void ShowDialogue(
        DialogueLine[] lines,
        System.Action onComplete)
    {
        dialogueManager.StartDialogue(lines, onComplete);
    }


    // CHOICE HELPERS

    private void ShowChoice(
        string question,
        string option1,
        string option2,
        System.Action<int> callback)
    {
        if (dialogueManager != null &&
            dialogueManager.dialogueUI != null &&
            dialogueManager.dialogueUI.dialogueBox != null)
        {
            dialogueManager.dialogueUI.dialogueBox.SetActive(false);
        }

        choiceManager.ShowChoice(
            question,
            option1,
            option2,
            callback
        );
    }

    private void ShowChoice(
        string question,
        string option1,
        string option2,
        string option3,
        System.Action<int> callback)
    {
        if (dialogueManager != null &&
            dialogueManager.dialogueUI != null &&
            dialogueManager.dialogueUI.dialogueBox != null)
        {
            dialogueManager.dialogueUI.dialogueBox.SetActive(false);
        }

        choiceManager.ShowChoice(
            question,
            option1,
            option2,
            option3,
            callback
        );
    }



    // SCENE 1
    // A DIFFERENT LIFE

    private void StartScene1()
    {
        Debug.Log("LAWYER — Scene 1: A Different Life");

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("At exactly six in the morning, the thief opened his eyes."),

            Narration("The ceiling was unfamiliar."),

            Narration("So was the room."),

            Narration("He sat up slowly."),

            Narration(
                "A neat desk stood beside the bed. Papers were arranged in careful stacks. A coat hung beside the door."
            ),

            Narration("He looked down at his hands."),

            Narration("They weren't his usual hands."),

            Narration("The thief stared at them for a moment."),

            ThiefMonologue("Right."),

            Narration("A pause."),

            ThiefMonologue("This is going to take some getting used to."),

            Narration("On the desk was a nameplate."),

            Narration("LAWYER"),

            Narration("The thief picked it up."),

            Thief("So this is what a lawyer's room looks like."),

            Thief("Disappointingly normal.")
        };

        ShowDialogue(scene, StartScene1Search);
    }

    private void StartScene1Search()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("He searched through the Lawyer's belongings."),

            Narration("Inside a small cloth money bag were ten gold bars."),

            Thief("Well."),

            Narration("He slipped the bag into his pocket.")
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);
            ChangeEnergy(-2);
            AddCarryingGold(10);

            Debug.Log("+0.5 Hour | -2 Energy | +10 Carrying Gold");
            Debug.Log("Carrying Gold: " + State.carryingGold);

            ShowChoice(
                "WHAT SHOULD I DO WITH THE 10 GOLD?",
                "DEPOSIT IT",
                "KEEP IT",
                OnInitialGoldChoice
            );
        });
    }

    private void OnInitialGoldChoice(int choice)
    {
        if (choice == 0)
        {
            DepositInitialGold();
        }
        else
        {
            KeepInitialGold();
        }
    }

    private void DepositInitialGold()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief walked all the way back to the tree where his real body was waiting."
            ),

            Narration(
                "He placed the ten gold bars safely beside it before making his way back."
            ),

            Thief("Money's safer here.")
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            State.depositedGold += 10;
            State.carryingGold -= 10;

            Debug.Log("+1 Hour | -1 Energy");
            Debug.Log(
                "Deposited: 10 | Carrying: " + State.carryingGold
            );

            StartBreakfastChoice();
        });
    }

    private void KeepInitialGold()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The thief put the gold away."),

            Thief("I think it's safer with me for now.")
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log("+0 Hour | +0 Energy");
            Debug.Log("Carrying: " + State.carryingGold);

            StartBreakfastChoice();
        });
    }

    private void StartBreakfastChoice()
    {
        ShowChoice(
            "BREAKFAST?",
            "COOK FOOD",
            "SKIP BREAKFAST",
            OnBreakfastChoice
        );
    }

    private void OnBreakfastChoice(int choice)
    {
        if (choice == 0)
        {
            CookBreakfast();
        }
        else
        {
            SkipBreakfast();
        }
    }

    private void CookBreakfast()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("He prepared a quick breakfast and made some coffee."),

            Thief("Not bad.")
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);
            ChangeEnergy(+4);

            Debug.Log("+0.5 Hour | +4 Energy");

            StartScene2();
        });
    }

    private void SkipBreakfast()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The thief looked at the food."),

            Narration("Then at the clock."),

            Thief("Food can wait."),

            Narration("A pause."),

            Thief("Money can't.")
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log("+0 Hour | +0 Energy");

            StartScene2();
        });
    }


    // SCENE 2
    // SUMI'S CALL

    private void StartScene2()
    {
        Debug.Log("LAWYER — Scene 2: Sumi's Call");

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief left the house and began walking through the village."
            ),

            Narration("His phone rang."),

            Narration("He answered."),

            Sumi("Hello? This is Sumi."),

            Narration("A hesitant voice."),

            Sumi("I... I think I feel a little better now."),

            Narration("A pause."),

            Sumi(
                "If you're willing to help me, could we meet at the training ground?"
            ),

            Thief("Of course."),

            Narration("The call ended."),

            Narration("The thief continued walking."),

            ThiefMonologue("Right."),

            Narration("He glanced around the village."),

            ThiefMonologue(
                "I have to follow the Lawyer's routine today."
            ),

            Narration("A pause."),

            ThiefMonologue(
                "Wouldn't want anyone wondering why their lawyer suddenly forgot how to be a lawyer."
            ),

            Narration("He smiled faintly."),

            ThiefMonologue(
                "Now let's see if there's any money in this."
            )
        };

        ShowDialogue(scene, StartScene3);
    }


    // SCENE 3
    // SUMI'S HOME

    private void StartScene3()
    {
        Debug.Log("LAWYER — Scene 3: Sumi's Home");

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "On the way to the training ground, the thief noticed a small house beside the road."
            ),

            Narration("A wooden sign stood outside."),

            Narration("SUMI"),

            Thief("So this is Sumi's place."),

            Narration("He looked at the house."),

            Narration("Then at the road ahead."),

            ThiefMonologue("Sumi."),

            Narration("A faint grin."),

            ThiefMonologue(
                "Her name practically says she's innocent."
            ),

            Narration("He looked toward the house."),

            ThiefMonologue("Let's find out.")
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "INVESTIGATE SUMI'S HOME?",
                "INVESTIGATE",
                "SKIP",
                OnInvestigationChoice
            );
        });
    }

    private void OnInvestigationChoice(int choice)
    {
        if (choice == 0)
        {
            InvestigateSumiHome();
        }
        else
        {
            SkipSumiInvestigation();
        }
    }

    private void InvestigateSumiHome()
    {
        StoryState.investigatedSumi = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The house was empty."),

            Narration("Sumi was already at the training ground."),

            Narration("The thief began looking around."),

            Narration("Photographs."),

            Narration("Medals."),

            Narration("Old race results."),

            Narration("Training records."),

            Narration("Newspaper articles."),

            Narration(
                "He found records showing that Sumi had once been an exceptional athlete."
            ),

            Narration(
                "Her more recent results, however, had declined."
            ),

            Narration(
                "Then he found articles about the accusation."
            ),

            Narration("Performance-enhancing drugs."),

            Narration("Suspicious testing results."),

            Narration("He examined the testing documents."),

            Narration("Something didn't quite add up."),

            ThiefMonologue("Huh."),

            Narration("He looked at the report again."),

            ThiefMonologue("That could be useful."),

            Narration(
                "He put everything back exactly where he found it."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-2);

            Debug.Log("+1 Hour | -2 Energy");
            Debug.Log("Investigation Complete");

            StartScene4();
        });
    }

    private void SkipSumiInvestigation()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The thief glanced at the house."),

            ThiefMonologue("I'll ask Sumi herself."),

            Narration(
                "He continued toward the training ground."
            )
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log("+0 Hour | +0 Energy");

            StartScene4();
        });
    }


   
    // SCENE 4
    // MEETING SUMI
  

    private void StartScene4()
    {
        Debug.Log("LAWYER — Scene 4: Meeting Sumi");

        DialogueLine[] opening = new DialogueLine[]
        {
            Narration("Sumi was waiting at the training ground."),

            Narration(
                "When she saw him, some of the tension left her face."
            ),

            Sumi("Thank you for coming.")
        };

        ShowDialogue(opening, () =>
        {
            if (StoryState.investigatedSumi)
            {
                DetailedQuestioning();
            }
            else
            {
                ShortQuestioning();
            }
        });
    }

    private void ShortQuestioning()
    {
        StoryState.detailedQuestioning = false;

        DialogueLine[] scene = new DialogueLine[]
        {
            Thief("So... what exactly happened?"),

            Sumi("You don't know?"),

            Thief("Just tell me."),

            Sumi("They think I used performance-enhancing drugs."),

            Thief("And you didn't?"),

            Sumi("No."),

            Narration("A pause."),

            Thief("When did they accuse you?"),

            Sumi("After the race."),

            Thief("Right."),

            Narration("He glanced at the clock."),

            ThiefMonologue("Let's wrap this up."),

            Narration(
                "He didn't know enough to ask anything useful."
            ),

            Narration(
                "And he still hadn't figured out whether this was going to make him any money."
            ),

            Thief("Anything else?"),

            Narration("Sumi lowered her eyes."),

            Narration(
                "She was already struggling with the accusation."
            ),

            Narration(
                "Now she wasn't even sure her own lawyer understood the case."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);

            Debug.Log("+0.5 Hour | +0 Energy");

            StartScene5();
        });
    }

    private void DetailedQuestioning()
    {
        StoryState.detailedQuestioning = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The two sat down."),

            Narration(
                "The thief had several questions in his mind after going through her home."
            ),

            Narration(
                "He knew enough to keep the conversation going."
            ),

            Thief("Let's start from the beginning."),

            Narration("He asked about her training."),

            Narration("Her old records."),

            Narration("Her recent performance."),

            Narration("The race."),

            Narration("The testing."),

            Narration("And the people around her."),

            Narration(
                "Slowly, Sumi began to relax."
            ),

            Sumi("I used to be one of the best."),

            Narration("A pause."),

            Sumi("I represented the country."),

            Narration(
                "She looked toward the track."
            ),

            Sumi("Then my times started getting worse."),

            Sumi("I guess my physical strength is temporary."),

            Thief("Huh."),

            Narration("A small pause."),

            Thief("That's interesting."),

            Narration("Sumi continued."),

            Narration(
                "She was holding an old photograph in her hands."
            ),

            Narration(
                "The thief looked at it."
            ),

            Thief(
                "The girl in that photograph... was she your sister?"
            ),

            Sumi("She was."),

            Narration("A pause."),

            Sumi("She was the reason I started running."),

            Narration(
                "Her voice became softer."
            ),

            Sumi("She was an incredible athlete."),

            Narration(
                "She looked at the photograph."
            ),

            Sumi(
                "She died from cardiac arrest during a race."
            ),

            Narration("Silence."),

            Sumi("After that, I kept running."),

            Narration("She took a breath."),

            Sumi(
                "I just wanted to finish what she couldn't."
            ),

            Narration("A pause."),

            Sumi("To keep her memory alive."),

            Narration(
                "She looked toward the track."
            ),

            Sumi(
                "And, in some way, fulfill the dreams she never got the chance to."
            ),

            Narration(
                "The thief watched her quietly."
            ),

            ThiefMonologue("So that's why."),

            Narration(
                "Sumi continued explaining the accusation, the testing and what happened after the race."
            ),

            Narration(
                "By the end, the thief had a much clearer picture of the case."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            Debug.Log("+1 Hour | -1 Energy");
            Debug.Log("Detailed information acquired.");

            StartScene5();
        });
    }



    // SCENE 5
    // SB BANK

    private void StartScene5()
    {
        Debug.Log("LAWYER — Scene 5: The SB Bank");

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "After speaking with Sumi, the thief continued walking."
            ),

            Narration(
                "He thought about the money he had collected so far."
            ),

            Narration(
                "Then another thought occurred to him."
            ),

            ThiefMonologue("Wait."),

            Narration("A pause."),

            ThiefMonologue("If I'm a lawyer..."),

            Narration("He smiled."),

            ThiefMonologue(
                "...the lawyer probably has money in the bank."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "WHAT SHOULD I DO?",
                "GO TO SB BANK",
                "SKIP BANK",
                OnBankChoice
            );
        });
    }

    private void OnBankChoice(int choice)
    {
        if (choice == 0)
        {
            GoToBank();
        }
        else
        {
            SkipBank();
        }
    }

    private void SkipBank()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief looked toward the bank."
            ),

            Narration(
                "Then toward the road ahead."
            ),

            Thief("Maybe later."),

            Narration(
                "He continued toward the court."
            )
        };

        ShowDialogue(scene, StartScene6);
    }

    private void GoToBank()
    {
        StoryState.wentToBank = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief entered SB Bank."
            ),

            BankClerk("Counter one is closed."),

            Thief("Wonderful."),

            Narration(
                "He moved to the next counter."
            ),

            BankClerk("You need counter three."),

            Thief("Naturally."),

            Narration(
                "He walked to counter three."
            ),

            Narration(
                "After explaining what he needed—"
            ),

            BankClerk(
                "Take this form and fill it out."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "FILL OUT THE FORM?",
                "FILL THE FORM",
                "LEAVE",
                OnFillFormChoice
            );
        });
    }

    private void OnFillFormChoice(int choice)
    {
        if (choice == 0)
        {
            FillBankForm();
        }
        else
        {
            LeaveBank();
        }
    }

    private void FillBankForm()
    {
        StoryState.filledBankForm = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief sat down and filled out the form."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-2);

            Debug.Log("+1 Hour | -2 Energy");

            DialogueLine[] response = new DialogueLine[]
            {
                BankClerk(
                    "You'll have to wait until after lunch."
                ),

                Narration(
                    "The thief looked at the clock."
                )
            };

            ShowDialogue(response, () =>
            {
                ShowChoice(
                    "WAIT FOR LUNCH?",
                    "WAIT",
                    "LEAVE",
                    OnWaitForLunchChoice
                );
            });
        });
    }

    private void OnWaitForLunchChoice(int choice)
    {
        if (choice == 0)
        {
            WaitForLunch();
        }
        else
        {
            LeaveBank();
        }
    }

    private void WaitForLunch()
    {
        StoryState.waitedForBank = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The thief waited."),

            Narration("And waited.")
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-2);

            Debug.Log("+2 Hours | -2 Energy");

            DialogueLine[] response = new DialogueLine[]
            {
                Narration(
                    "After lunch, he returned to the counter."
                ),

                BankClerk(
                    "This form is incomplete."
                ),

                Thief("Incomplete?"),

                BankClerk(
                    "You need the Village Chief's signature and stamp."
                ),

                Narration(
                    "The thief stared at him."
                ),

                Thief("Of course."),

                Narration("A pause."),

                Thief(
                    "Why tell me that now?"
                )
            };

            ShowDialogue(response, () =>
            {
                ShowChoice(
                    "GET THE CHIEF'S SIGNATURE & STAMP?",
                    "GET IT",
                    "LEAVE",
                    OnChiefSignatureChoice
                );
            });
        });
    }

    private void OnChiefSignatureChoice(int choice)
    {
        if (choice == 0)
        {
            GetChiefSignature();
        }
        else
        {
            LeaveBank();
        }
    }

    private void GetChiefSignature()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "To complete the form, the thief had to get the Village Chief's signature and stamp."
            ),

            Narration(
                "He made his way to the Chief, obtained both, and returned to SB Bank."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-2);

            StoryState.gotChiefSignature = true;
            StoryState.bankRouteComplete = true;

            Debug.Log("+2 Hours | -2 Energy");

            DialogueLine[] response = new DialogueLine[]
            {
                Narration(
                    "The bank doors were closed."
                ),

                Narration(
                    "An employee was locking them."
                ),

                BankClerk("Sorry. We're closed."),

                Thief("Five hours."),

                Narration("A pause."),

                Thief(
                    "Five hours for absolutely nothing."
                )
            };

            ShowDialogue(response, () =>
            {
                Debug.Log("Bank Route Complete");
                Debug.Log("+5 Hours | -6 Energy | +0 Gold");

                StartScene6();
            });
        });
    }

    private void LeaveBank()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief stared at the form."
            ),

            Narration(
                "Then at the handwriting."
            ),

            Thief("Nah, man."),

            Narration("A pause."),

            Thief(
                "If only I knew how to read and write."
            ),

            Narration(
                "He placed the form down and walked out."
            )
        };

        ShowDialogue(scene, StartScene6);
    }


    // SCENE 6
    // GOLD ON THE ROAD

    private void StartScene6()
    {
        Debug.Log("LAWYER — Scene 6: Gold on the Road");

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "On the way to the court, something caught the thief's eye."
            ),

            Narration(
                "A small cloth bag lay beside the road."
            ),

            Narration("He stopped."),

            Narration("Nobody was around."),

            Narration("Inside were ten gold bars.")
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "WHAT SHOULD I DO WITH THE GOLD?",
                "IGNORE IT",
                "PICK UP & KEEP IT",
                "PICK UP & DEPOSIT IT",
                OnRoadGoldChoice
            );
        });
    }

    private void OnRoadGoldChoice(int choice)
    {
        if (choice == 0)
        {
            IgnoreRoadGold();
        }
        else if (choice == 1)
        {
            KeepRoadGold();
        }
        else
        {
            DepositRoadGold();
        }
    }

    private void IgnoreRoadGold()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief looked at the bag."
            ),

            Thief("Not worth stopping for."),

            Narration(
                "He walked on."
            )
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log("+0 Hour | +0 Energy | +0 Gold");

            StartScene7();
        });
    }

    private void KeepRoadGold()
    {
        StoryState.foundRoadGold = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "He picked up the bag."
            ),

            Thief("Finders keepers.")
        };

        ShowDialogue(scene, () =>
        {
            AddCarryingGold(10);

            Debug.Log("+0 Hour | +0 Energy | +10 Gold");
            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            StartScene7();
        });
    }

    private void DepositRoadGold()
    {
        StoryState.foundRoadGold = true;
        StoryState.roadGoldDeposited = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "He picked up the bag."
            ),

            Narration(
                "Then changed direction."
            ),

            Narration(
                "The thief walked all the way back to the tree where his real body waited."
            ),

            Narration(
                "He placed the money there."
            ),

            Narration(
                "Then returned toward the court."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            State.depositedGold += 10;

            Debug.Log(
                "+1 Hour | -1 Energy | +10 Gold"
            );

            Debug.Log("Deposited: +10");

            StartScene7();
        });
    }


    // SCENE 7
    // THE COURT


    private void StartScene7()
    {
        Debug.Log("LAWYER — Scene 7: The Court");

        if (StoryState.investigatedSumi &&
            StoryState.detailedQuestioning)
        {
            CaseWon();
        }
        else
        {
            CaseLost();
        }
    }

    private void CaseWon()
    {
        StoryState.caseWon = true;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The courtroom was quiet."),

            Narration(
                "Sumi sat across from the officials."
            ),

            Narration(
                "The thief stood beside her."
            ),

            Narration(
                "The hearing began."
            ),

            Judge(
                "Sumi's recent performance was significantly faster than her recent results."
            ),

            Narration(
                "The thief presented her older competition records."
            ),

            Thief(
                "Her recent performance wasn't unprecedented."
            ),

            Narration(
                "He continued."
            ),

            Narration(
                "He presented the information surrounding her training and history."
            ),

            Narration(
                "Then the testing documents."
            ),

            Thief(
                "And this test raises another question."
            ),

            Narration(
                "The judge examined the documents."
            ),

            Narration(
                "There were inconsistencies in the testing procedure."
            ),

            Narration(
                "The accusation was no longer as certain as it had first appeared."
            ),

            Narration(
                "The thief continued."
            ),

            Narration("Finally—"),

            Judge(
                "The evidence is insufficient to establish the use of performance-enhancing substances."
            ),

            Narration("A pause."),

            Judge(
                "The allegation is dismissed."
            ),

            Narration(
                "Sumi looked at the thief."
            ),

            Narration(
                "Relief filled her face."
            ),

            Sumi("Thank you."),

            Narration(
                "She hesitated."
            ),

            Narration(
                "Then held out a small pouch."
            ),

            Sumi("Please."),

            Thief("What is this?"),

            Sumi("Just a thank you."),

            Narration(
                "She smiled."
            ),

            Sumi("For helping me."),

            Narration(
                "The thief opened the pouch."
            ),

            Narration("Gold."),

            ThiefMonologue(
                "Now that's a warm gesture."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(240);
            ChangeEnergy(-4);

            // The case reward is kept as carrying gold
            // until the player makes the final decision.
            AddCarryingGold(100);

            Debug.Log(
                "+4 Hours | -4 Energy | CASE WON"
            );

            Debug.Log("+100 Carrying Gold");

            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            StartScene8();
        });
    }

    private void CaseLost()
    {
        StoryState.caseWon = false;

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The courtroom was quiet."
            ),

            Narration(
                "Sumi sat across from the officials."
            ),

            Narration(
                "The thief stood beside her."
            ),

            Narration(
                "The hearing began."
            ),

            Narration(
                "He presented what little he knew."
            ),

            Narration(
                "But there wasn't enough."
            ),

            Narration(
                "Sumi's history hadn't been properly established."
            ),

            Narration(
                "The questions surrounding the testing remained unanswered."
            ),

            Narration("Finally—"),

            Judge(
                "The evidence presented is insufficient to dismiss the allegation."
            ),

            Narration(
                "Sumi lowered her head."
            ),

            Narration(
                "The thief looked at the papers."
            ),

            ThiefMonologue("Well."),

            Narration("A pause."),

            ThiefMonologue(
                "That was unfortunate."
            ),

            Narration(
                "He gathered the papers."
            ),

            ThiefMonologue(
                "I wonder what else I could have done."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-2);

            Debug.Log(
                "+1 Hour | -2 Energy | CASE LOST"
            );

            Debug.Log("+0 Gold");

            StartScene9();
        });
    }


    // SCENE 8
    // FINAL GOLD DECISION

    private void StartScene8()
    {
        Debug.Log(
            "LAWYER — Scene 8: Final Gold Decision"
        );

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief now carried the gold he had collected throughout the day."
            ),

            Narration(
                "He looked toward the tree."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "WHAT SHOULD I DO WITH THE CARRIED GOLD?",
                "DEPOSIT IT",
                "KEEP IT",
                OnFinalGoldChoice
            );
        });
    }

    private void OnFinalGoldChoice(int choice)
    {
        if (choice == 0)
        {
            FinalDeposit();
        }
        else
        {
            FinalKeep();
        }
    }

    private void FinalDeposit()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "He walked all the way back to his real body and secured the money there."
            ),

            Narration(
                "Then he returned."
            )
        };

        ShowDialogue(scene, () =>
        {
            int goldToDeposit = State.carryingGold;

            AdvanceTime(60);
            ChangeEnergy(-1);

            State.depositedGold += goldToDeposit;
            State.carryingGold = 0;

            Debug.Log("+1 Hour | -1 Energy");

            Debug.Log(
                "Deposited: +" + goldToDeposit
            );

            Debug.Log("Carrying: 0");

            StartScene9();
        });
    }

    private void FinalKeep()
    {
        DialogueLine[] scene = new DialogueLine[]
        {
            Narration(
                "The thief looked at the gold."
            ),

            Thief("I'll keep it with me."),

            Narration(
                "For now, that was good enough."
            )
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log("+0 Hour | +0 Energy");

            Debug.Log("Carrying Gold: " + State.carryingGold);

            StartScene9();
        });
    }


    // SCENE 9
    // END OF DAY

    private void StartScene9()
    {
        Debug.Log(
            "LAWYER — Scene 9: End of Day"
        );

        DialogueLine[] scene = new DialogueLine[]
        {
            Narration("The day had finally come to an end."),

            Narration("The thief returned toward the place where his real body waited."),

            ThiefMonologue("What a day."),

            Narration("He had spent hours pretending to be someone else."
),

            Narration("He had earned some money."),

            Narration("He had also learned something about the life of a lawyer."),

            ThiefMonologue("Being a lawyer is exhausting."),

            Narration("He closed his eyes."),

            Narration("Tomorrow would be another day.")
        };

        ShowDialogue(scene, EndLawyerDay);
    }

    private void EndLawyerDay()
    {
        Debug.Log("=== LAWYER STORY COMPLETE ===");

        if (dayManager != null)
        {
            dayManager.SleepUntilMorning();
        }
        else
        {
            Debug.LogError("DayManager reference is missing!");
        }

        Debug.Log("After Lawyer Day | Day: " + State.currentDay +" | Energy: " + State.energy +" | Deposited Gold: " + State.depositedGold + " | Carrying Gold: " + State.carryingGold);

    }


    // TESTING


    [ContextMenu("TEST - Start Lawyer Story")]
    private void TestStartLawyerStory()
    {
        StartStory();
    }
}
