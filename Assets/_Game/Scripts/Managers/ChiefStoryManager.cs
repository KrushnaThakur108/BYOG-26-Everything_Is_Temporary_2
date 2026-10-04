using UnityEngine;
using System;


public class ChiefStoryManager : MonoBehaviour
{
    public static ChiefStoryManager Instance { get; private set; }

    public GameState State => GameManager.Instance.State;


    [Header("Managers")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private ChoiceManager choiceManager;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private DayManager dayManager;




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
        Debug.Log("=== CHIEF STORY START ===");

        // A new possession starts with no carried gold.
        State.carryingGold = 0;

        if (choiceManager != null)
        {
            choiceManager.HideChoices();
        }

        StartScene1();
    }



    // RESOURCE HELPERS
  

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

        // Energy cannot go below zero.
        if (State.energy < 0)
        {
            State.energy = 0;
        }

        // Energy cannot exceed the maximum.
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
            speaker = "Thief [Chief]",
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
            speaker = "Thief [Chief]",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Left,
            type = DialogueType.InternalMonologue,
            text = text
        };
    }


    private DialogueLine Maid(string text)
    {
        return new DialogueLine
        {
            speaker = "Maid",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine BankEmployee(string text)
    {
        return new DialogueLine
        {
            speaker = "Bank Employee",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine Representative(string text)
    {
        return new DialogueLine
        {
            speaker = "Representative",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine Officer(string text)
    {
        return new DialogueLine
        {
            speaker = "Officer",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine SeniorOfficer(string text)
    {
        return new DialogueLine
        {
            speaker = "Senior Officer",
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
        Action onComplete)
    {
        dialogueManager.StartDialogue(lines, onComplete);
    }


    // CHOICE HELPERS
 

    private void ShowChoice(
        string question,
        string option1,
        string option2,
        Action<int> callback)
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
        Action<int> callback)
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



    // DEPOSIT CHECK

    // This is used after every gold opportunity.
    //
    // If carrying gold > 0:
    //      Deposit / Keep
    //
    // If carrying gold == 0:
    //      Continue immediately.
    //


    private void CheckForDeposit(Action onComplete)
    {
        if (State.carryingGold <= 0)
        {
            onComplete.Invoke();
            return;
        }

        ShowChoice(
            "WHAT SHOULD I DO WITH THE CARRIED GOLD?",
            "DEPOSIT IT",
            "KEEP IT",
            choice =>
            {
                if (choice == 0)
                {
                    DepositGold(onComplete);
                }
                else
                {
                    KeepGold(onComplete);
                }
            }
        );
    }


    private void DepositGold(Action onComplete)
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief returned to the tree where his real body was waiting."
            ),

            Narration(
                "He secured the carried gold beside his real body."
            ),

            Thief(
                "Much safer there."
            )
        };

        ShowDialogue(scene, () =>
        {
            int goldDeposited = State.carryingGold;

            AdvanceTime(60);
            ChangeEnergy(-1);

            DepositCarryingGold();

            Debug.Log(
                "+1 Hour | -1 Energy | Deposited: " +
                goldDeposited
            );

            Debug.Log(
                "Deposited Gold: " +
                State.depositedGold +
                " | Carrying Gold: " +
                State.carryingGold
            );

            onComplete.Invoke();
        });
    }


    private void KeepGold(Action onComplete)
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief put the gold away."
            ),

            Thief(
                "I'll hold onto it."
            )
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log(
                "+0 Hour | +0 Energy | Carrying Gold: " +
                State.carryingGold
            );

            onComplete.Invoke();
        });
    }



    // SCENE 1
    // A HOUSE OF INFLUENCE


    private void StartScene1()
    {
        Debug.Log(
            "CHIEF — Scene 1: A House of Influence"
        );

        DialogueLine[] scene =
        {
            Narration(
                "At exactly six in the morning, the thief opened his eyes."
            ),

            Narration(
                "For a moment, he remained still."
            ),

            Narration(
                "The ceiling above him was beautifully crafted."
            ),

            Narration(
                "Dark wooden beams crossed the room."
            ),

            Narration(
                "The walls were decorated with traditional paintings."
            ),

            Narration(
                "Soft morning light entered through the paper windows."
            ),

            Narration(
                "The room itself was spacious, elegant, and carefully furnished."
            ),

            Narration(
                "The thief slowly sat up."
            ),

            Narration(
                "A maid opened the door."
            ),

            Maid(
                "Good morning, Chief."
            ),

            Narration(
                "The thief looked at her."
            ),

            Narration(
                "Then around the room."
            ),

            ThiefMonologue(
                "Well."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "This house is rather nice."
            ),

            Narration(
                "He looked toward the doorway."
            ),

            ThiefMonologue(
                "I could get used to this."
            )
        };

        ShowDialogue(scene, StartBreakfastChoice);
    }


    // BREAKFAST
 

    private void StartBreakfastChoice()
    {
        DialogueLine[] scene =
        {
            Narration(
                "A maid soon informed him that breakfast was ready."
            ),

            Narration(
                "The thief entered the dining room."
            ),

            Narration(
                "He stopped."
            ),

            Narration(
                "The table had been prepared with remarkable care."
            ),

            Narration(
                "There were several plates of beautifully arranged sashimi — thinly sliced raw fish, prepared with extraordinary precision."
            ),

            Narration(
                "Beside them were several varieties of expensive sushi."
            ),

            Narration(
                "Another plate contained finely cut premium meats, arranged almost like pieces of artwork."
            ),

            Narration(
                "And at the center of the table was a carefully prepared dish of fugu."
            ),

            Thief(
                "Is that fugu?"
            ),

            Maid(
                "Yes, Chief."
            ),

            Narration(
                "The thief looked at the dish again."
            ),

            ThiefMonologue(
                "Pufferfish."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "Poisonous enough to kill someone if it isn't prepared properly."
            ),

            Narration(
                "He looked around the dining room."
            ),

            ThiefMonologue(
                "And apparently expensive enough to serve for breakfast."
            ),

            Narration(
                "He picked up his chopsticks."
            ),

            ThiefMonologue(
                "This man certainly knows how to spend money."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "BREAKFAST?",
                "EAT BREAKFAST",
                "SKIP BREAKFAST",
                OnBreakfastChoice
            );
        });
    }


    private void OnBreakfastChoice(int choice)
    {
        if (choice == 0)
        {
            EatBreakfast();
        }
        else
        {
            SkipBreakfast();
        }
    }


    private void EatBreakfast()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief sat down."
            ),

            Narration(
                "He tried the sashimi first."
            ),

            Narration(
                "Then the sushi."
            ),

            Narration(
                "The quality was exceptional."
            ),

            Narration(
                "He carefully tasted the fugu."
            ),

            Narration(
                "He paused."
            ),

            ThiefMonologue(
                "Not bad."
            ),

            Narration(
                "He looked at the enormous breakfast spread."
            ),

            ThiefMonologue(
                "Being the Chief has its advantages."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);
            ChangeEnergy(+4);

            Debug.Log(
                "+0.5 Hour | +4 Energy"
            );

            StartScene2();
        });
    }


    private void SkipBreakfast()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief looked over the extravagant breakfast."
            ),

            Narration(
                "Then toward the clock."
            ),

            Thief(
                "I have more important things to attend to."
            )
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log(
                "+0 Hour | +0 Energy"
            );

            StartScene2();
        });
    }


    // SCENE 2
    // SEARCHING THE CHIEF'S HOUSE
  

    private void StartScene2()
    {
        Debug.Log(
            "CHIEF — Scene 2: Searching the Chief's House"
        );

        DialogueLine[] scene =
        {
            Narration(
                "The thief began looking around the house."
            ),

            Narration(
                "There was expensive furniture."
            ),

            Narration(
                "Paintings."
            ),

            Narration(
                "Decorations."
            ),

            Narration(
                "Old ceremonial objects."
            ),

            Narration(
                "Everything suggested that the Chief had lived comfortably for a very long time."
            ),

            Narration(
                "But there was one thing missing."
            ),

            Narration(
                "Money."
            ),

            Narration(
                "There were no obvious bags of gold."
            ),

            Narration(
                "No unlocked chests."
            ),

            Narration(
                "No careless piles of coins."
            ),

            Narration(
                "The thief opened another cabinet."
            ),

            Narration(
                "Nothing."
            ),

            Narration(
                "Another drawer."
            ),

            Narration(
                "Nothing."
            ),

            Narration(
                "He searched the rooms carefully."
            ),

            Narration(
                "Still nothing."
            ),

            Narration(
                "He stopped."
            ),

            ThiefMonologue(
                "He's hiding it somewhere."
            ),

            Narration(
                "He looked around the room."
            ),

            ThiefMonologue(
                "And he's very good at it."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-2);

            Debug.Log(
                "+1 Hour | -2 Energy | +0 Gold"
            );

            Debug.Log(
                "House Search Complete"
            );

            StartScene3();
        });
    }



    // SCENE 3
    // THE BROTHER'S LETTER


    private void StartScene3()
    {
        Debug.Log(
            "CHIEF — Scene 3: The Brother's Letter"
        );

        DialogueLine[] scene =
        {
            Narration(
                "The thief eventually reached the Chief's office."
            ),

            Narration(
                "A sealed envelope sat on the desk."
            ),

            Narration(
                "His name was written on it."
            ),

            Narration(
                "He picked it up."
            ),

            Narration(
                "There was no sender's name."
            ),

            Narration(
                "The thief opened it."
            ),

            Narration(
                "Inside was a letter."
            ),

            Narration(
                "He unfolded it and began reading."
            ),

            Narration(
                "The letter was from the Chief's brother."
            ),

            Narration(
                "His town had recently been struck by a typhoon."
            ),

            Narration(
                "His house had been damaged."
            ),

            Narration(
                "He needed money for emergency supplies."
            ),

            Narration(
                "The final lines were simple."
            ),

            Narration(
                "He was asking his brother for help."
            ),

            Narration(
                "The thief looked down at the envelope."
            ),

            Narration(
                "Something else was inside."
            ),

            Narration(
                "He reached in."
            ),

            Narration(
                "Gold."
            ),

            Narration(
                "He counted it."
            ),

            Narration(
                "One hundred gold."
            ),

            ThiefMonologue(
                "His brother needs help..."
            ),

            Narration(
                "He looked at the gold."
            ),

            ThiefMonologue(
                "And he's also providing me with the money to help him."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "Interesting."
            ),

            Narration(
                "He looked at the letter again."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "HELP THE CHIEF'S BROTHER?",
                "SEND THE MONEY",
                "IGNORE THE REQUEST",
                OnBrotherChoice
            );
        });
    }


    private void OnBrotherChoice(int choice)
    {
        if (choice == 0)
        {
            HelpBrother();
        }
        else
        {
            IgnoreBrother();
        }
    }


    private void HelpBrother()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief placed the letter back on the desk."
            ),

            Narration(
                "He prepared the envelope to be sent to his brother."
            ),

            Narration(
                "The full amount was already there."
            ),

            Narration(
                "Nothing more was required."
            ),

            ThiefMonologue(
                "One hundred gold to help family."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "Not exactly a difficult decision."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(90);
            ChangeEnergy(-1);
            AddCarryingGold(100);

            Debug.Log(
                "+1.5 Hours | -1 Energy | +100 Gold"
            );

            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            CheckForDeposit(StartScene4);
        });
    }


    private void IgnoreBrother()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief looked at the letter again."
            ),

            Narration(
                "Then placed it back inside the envelope."
            ),

            Thief(
                "I'm afraid I have other matters to deal with."
            ),

            Narration(
                "He put the envelope aside."
            )
        };

        ShowDialogue(scene, () =>
        {
            Debug.Log(
                "+0 Hour | +0 Energy | +0 Gold"
            );

            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            CheckForDeposit(StartScene4);
        });
    }


    // SCENE 4
    // THE BANK EMPLOYEE


    private void StartScene4()
    {
        Debug.Log(
            "CHIEF — Scene 4: The Bank Employee"
        );

        DialogueLine[] scene =
        {
            Narration(
                "Later, a bank employee was brought into the Chief's office."
            ),

            Narration(
                "The man stood several steps away from the desk."
            ),

            Narration(
                "He looked nervous."
            ),

            Narration(
                "Very nervous."
            ),

            BankEmployee(
                "Good afternoon, Chief."
            ),

            BankEmployee(
                "I... I was just here to inquire about my grandfather's death certificate."
            ),

            Narration(
                "A pause."
            ),

            BankEmployee(
                "And... I'll vote for you in the upcoming Village Chief elections, Chief."
            ),

            BankEmployee(
                "I'll even vote under my grandfather's name, as you instructed."
            ),

            Narration(
                "The thief stared at him."
            ),

            Narration(
                "He hadn't even asked the man for anything."
            ),

            Narration(
                "Yet the man was already trying to prove his loyalty."
            ),

            ThiefMonologue(
                "Interesting."
            ),

            Narration(
                "The employee waited."
            ),

            ThiefMonologue(
                "People really are afraid of this man."
            ),

            Narration(
                "The thief leaned back."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ASK FOR 50 GOLD?",
                "LET HIM GO",
                "THREATEN HIM FOR 50 GOLD",
                OnBankEmployeeChoice
            );
        });
    }


    private void OnBankEmployeeChoice(int choice)
    {
        if (choice == 0)
        {
            LetBankEmployeeGo();
        }
        else
        {
            ThreatenBankEmployee();
        }
    }


    private void LetBankEmployeeGo()
    {
        DialogueLine[] scene =
        {
            Thief(
                "I'll take care of the certificate. Don't worry."
            ),

            BankEmployee(
                "Yes, Chief."
            ),

            Narration(
                "He turned and left."
            ),

            Narration(
                "The thief watched him disappear."
            ),

            ThiefMonologue(
                "He didn't even question me."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            Debug.Log(
                "+1 Hour | -1 Energy | +0 Gold"
            );

            StartScene5();
        });
    }


    private void ThreatenBankEmployee()
    {
        DialogueLine[] scene =
        {
            Thief(
                "You seem rather concerned about that certificate."
            ),

            BankEmployee(
                "Chief..."
            ),

            Thief(
                "It would be unfortunate if something delayed it."
            ),

            Narration(
                "The employee understood immediately."
            ),

            Narration(
                "He quietly took out fifty gold."
            ),

            BankEmployee(
                "Please, Chief."
            ),

            Narration(
                "The thief accepted the money."
            ),

            Thief(
                "I'm sure we understand each other."
            ),

            Narration(
                "The employee nodded."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);
            AddCarryingGold(50);

            Debug.Log(
                "+1 Hour | -1 Energy | +50 Gold"
            );

            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            CheckForDeposit(StartScene5);
        });
    }


    // SCENE 5
    // INDUSTRIAL WASTE DISPOSAL


    private void StartScene5()
    {
        Debug.Log(
            "CHIEF — Scene 5: Industrial Waste Disposal"
        );

        DialogueLine[] scene =
        {
            Narration(
                "The next visitor entered the Chief's office."
            ),

            Narration(
                "He represented an industrial company operating near the village."
            ),

            Narration(
                "He placed a sealed envelope on the desk."
            ),

            Representative(
                "Chief, we have a small matter we'd like your assistance with."
            ),

            Narration(
                "The thief opened the envelope."
            ),

            Narration(
                "Inside were one hundred and fifty gold."
            ),

            Thief(
                "What exactly am I approving?"
            ),

            Representative(
                "We need permission to dispose of industrial waste in a particular area."
            ),

            Thief(
                "Is that area approved for it?"
            ),

            Representative(
                "Not officially."
            ),

            Narration(
                "The thief looked at the one hundred and fifty gold."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE 150 GOLD & APPROVE THE DISPOSAL?",
                "ACCEPT",
                "REFUSE",
                OnWasteChoice
            );
        });
    }


    private void OnWasteChoice(int choice)
    {
        if (choice == 0)
        {
            AcceptWasteDeal();
        }
        else
        {
            RefuseWasteDeal();
        }
    }


    private void AcceptWasteDeal()
    {
        DialogueLine[] scene =
        {
            Thief(
                "Very well."
            ),

            Narration(
                "The thief signed the necessary documents."
            ),

            Narration(
                "The representative collected them."
            ),

            Representative(
                "Thank you, Chief."
            ),

            Narration(
                "He left."
            ),

            Narration(
                "Later, after the arrangement had been completed, the representative returned to the office."
            ),

            Narration(
                "He placed another envelope on the desk."
            ),

            Narration(
                "Another one hundred and fifty gold."
            ),

            Narration(
                "The thief opened it."
            ),

            Narration(
                "He looked at the two envelopes."
            ),

            ThiefMonologue(
                "One hundred and fifty..."
            ),

            Narration(
                "He looked at the second envelope."
            ),

            ThiefMonologue(
                "And another one hundred and fifty."
            ),

            Narration(
                "A faint smile."
            ),

            ThiefMonologue(
                "Three hundred."
            ),

            Narration(
                "He leaned back."
            ),

            ThiefMonologue(
                "I rather like this position."
            ),

            Representative(
                "Thank you again, Chief."
            ),

            Narration(
                "He collected the documents and left."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(90);
            ChangeEnergy(-2);
            AddCarryingGold(300);

            Debug.Log(
                "+1.5 Hours | -2 Energy | +300 Gold"
            );

            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            CheckForDeposit(StartScene6);
        });
    }


    private void RefuseWasteDeal()
    {
        DialogueLine[] scene =
        {
            Thief(
                "No."
            ),

            Representative(
                "Chief?"
            ),

            Thief(
                "I can't sell my town's well-being for a small profit."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "The environment belongs to the people who live here."
            ),

            Narration(
                "The representative's smile disappeared."
            ),

            Narration(
                "He clearly hadn't expected that answer."
            ),

            Representative(
                "Of course, Chief."
            ),

            Representative(
                "As you wish."
            ),

            Narration(
                "He gathered the documents and left."
            )
        };

        ShowDialogue(scene, StartScene6);
    }


    // SCENE 6
    // THE NUCLEAR FACILITY


    private void StartScene6()
    {
        Debug.Log(
            "CHIEF — Scene 6: The Nuclear Facility"
        );

        DialogueLine[] scene =
        {
            Narration(
                "The next representative entered the Chief's office."
            ),

            Narration(
                "He was from a much larger company."
            ),

            Narration(
                "He placed several documents on the desk."
            ),

            Narration(
                "Then an envelope."
            ),

            Narration(
                "The thief opened it."
            ),

            Narration(
                "Two hundred and fifty gold."
            ),

            Narration(
                "He raised his eyebrows slightly."
            ),

            Representative(
                "We are interested in constructing a nuclear facility near the village."
            ),

            Representative(
                "We would require the necessary approvals to begin the process."
            ),

            Narration(
                "The thief looked at the envelope again."
            ),

            ThiefMonologue(
                "Two hundred and fifty."
            ),

            Narration(
                "He closed the envelope."
            ),

            ThiefMonologue(
                "This village is becoming increasingly interesting."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "NUCLEAR FACILITY",
                "ACCEPT THE 250 GOLD & APPROVE",
                "REFUSE",
                OnNuclearChoice
            );
        });
    }


    private void OnNuclearChoice(int choice)
    {
        if (choice == 0)
        {
            AcceptNuclearDeal();
        }
        else
        {
            RefuseNuclearDeal();
        }
    }


    private void AcceptNuclearDeal()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief reviewed the documents."
            ),

            Narration(
                "Then signed the necessary approvals."
            ),

            Representative(
                "Thank you, Chief."
            ),

            Narration(
                "He left."
            ),

            Narration(
                "Later, he returned with another envelope."
            ),

            Narration(
                "Two hundred and fifty gold."
            ),

            Narration(
                "The thief opened it."
            ),

            Narration(
                "He looked at the first envelope."
            ),

            Narration(
                "Then the second."
            ),

            ThiefMonologue(
                "Two hundred and fifty..."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "And another two hundred and fifty."
            ),

            Narration(
                "He looked at the money."
            ),

            ThiefMonologue(
                "Five hundred."
            ),

            ThiefMonologue(
                "I suppose this position has its rewards."
            ),

            Representative(
                "Thank you again, Chief."
            ),

            Narration(
                "He collected the documents and left."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(150);
            ChangeEnergy(-2);
            AddCarryingGold(500);

            Debug.Log(
                "+2.5 Hours | -2 Energy | +500 Gold"
            );

            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            CheckForDeposit(StartScene7);
        });
    }


    private void RefuseNuclearDeal()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief closed the documents."
            ),

            Thief(
                "No."
            ),

            Representative(
                "Chief?"
            ),

            Thief(
                "That facility is too significant to approve casually."
            ),

            Narration(
                "He returned the documents."
            ),

            Thief(
                "Find another location."
            ),

            Narration(
                "The representative's expression fell."
            ),

            Representative(
                "Of course, Chief."
            ),

            Narration(
                "He collected the documents and left."
            )
        };

        ShowDialogue(scene, StartScene7);
    }


    // SCENE 7
    // THE MATSURI FESTIVAL


    private void StartScene7()
    {
        Debug.Log(
            "CHIEF — Scene 7: The Matsuri Festival"
        );

        DialogueLine[] scene =
        {
            Narration(
                "The next group entered the Chief's office."
            ),

            Narration(
                "They were responsible for organizing the village's Matsuri festival."
            ),

            Narration(
                "One of them placed several documents on the desk."
            ),

            Narration(
                "Another placed an envelope beside them."
            ),

            Narration(
                "The thief opened it."
            ),

            Narration(
                "Four hundred gold."
            ),

            Narration(
                "He stared at the money."
            ),

            Narration(
                "For a moment, he said nothing."
            ),

            ThiefMonologue(
                "Four hundred."
            ),

            Narration(
                "He slowly closed the envelope."
            ),

            ThiefMonologue(
                "That is a considerable amount of money."
            ),

            Representative(
                "Chief, there is a small matter regarding the festival expenses."
            ),

            Representative(
                "We could increase some of the expenses on paper."
            ),

            Narration(
                "A pause."
            ),

            Representative(
                "The additional amount would then be divided among those involved."
            ),

            Narration(
                "The thief looked at the four hundred gold."
            )
        };

        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "MATSURI FESTIVAL",
                "ACCEPT THE ARRANGEMENT",
                "REFUSE",
                OnMatsuriChoice
            );
        });
    }


    private void OnMatsuriChoice(int choice)
    {
        if (choice == 0)
        {
            AcceptMatsuriDeal();
        }
        else
        {
            RefuseMatsuriDeal();
        }
    }


    private void AcceptMatsuriDeal()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief approved the arrangements."
            ),

            Narration(
                "The necessary documents were completed."
            ),

            Narration(
                "The representatives collected the documents and left."
            ),

            Narration(
                "Later, after the arrangements had been completed, they returned to the office."
            ),

            Narration(
                "Another envelope was placed on the desk."
            ),

            Narration(
                "The thief opened it."
            ),

            Narration(
                "Four hundred gold."
            ),

            Narration(
                "He stared at it."
            ),

            Narration(
                "Then he looked at the first envelope."
            ),

            Narration(
                "He slowly counted the money."
            ),

            ThiefMonologue(
                "Four hundred..."
            ),

            Narration(
                "He counted again."
            ),

            ThiefMonologue(
                "Another four hundred."
            ),

            Narration(
                "He looked at the total."
            ),

            ThiefMonologue(
                "Eight hundred."
            ),

            Narration(
                "For the first time that day, he looked genuinely shocked."
            ),

            Narration(
                "He stared at the money."
            ),

            ThiefMonologue(
                "Eight hundred gold?"
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "Eight hundred!"
            ),

            Narration(
                "He quickly composed himself."
            ),

            Narration(
                "After all, he was still the Village Chief."
            ),

            Narration(
                "But the smile on his face was difficult to hide."
            ),

            ThiefMonologue(
                "Now that is a proper day's work."
            ),

            Representative(
                "Thank you, Chief."
            ),

            Narration(
                "They gathered the remaining documents."
            ),

            Representative(
                "We'll take our leave."
            ),

            Narration(
                "The representatives left the office."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(150);
            ChangeEnergy(-2);
            AddCarryingGold(800);

            Debug.Log(
                "+2.5 Hours | -2 Energy | +800 Gold"
            );

            Debug.Log(
                "Carrying Gold: " + State.carryingGold
            );

            CheckForDeposit(StartScene8);
        });
    }


    private void RefuseMatsuriDeal()
    {
        DialogueLine[] scene =
        {
            Thief(
                "No."
            ),

            Narration(
                "The representatives looked at him."
            ),

            Thief(
                "I can't play with the sentiments of my people."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "The Matsuri festival belongs to the village."
            ),

            Thief(
                "I won't turn it into an opportunity for a few people to enrich themselves."
            ),

            Narration(
                "The representatives became silent."
            ),

            Narration(
                "Their disappointment was obvious for a moment."
            ),

            Narration(
                "Then they quickly hid it."
            ),

            Representative(
                "Of course, Chief."
            ),

            Representative(
                "As you wish."
            ),

            Representative(
                "We'll think of a better way to arrange the expenses."
            ),

            Narration(
                "The thief watched them leave."
            ),

            ThiefMonologue(
                "Interesting."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "They didn't seem very happy."
            ),

            Narration(
                "He smiled slightly."
            ),

            ThiefMonologue(
                "But they certainly knew better than to say so."
            )
        };

        ShowDialogue(scene, StartScene8);
    }



    // SCENE 8
    // THE POLICE ARRIVE


    private void StartScene8()
    {
        Debug.Log(
            "CHIEF — Scene 8: The Police Arrive"
        );

        DialogueLine[] scene =
        {
            Narration(
                "The office became quiet."
            ),

            Narration(
                "The thief sat back in the Chief's chair."
            ),

            Narration(
                "He thought about everything he had collected."
            ),

            Narration(
                "Money."
            ),

            Narration(
                "Approvals."
            ),

            Narration(
                "Influence."
            ),

            Narration(
                "People who obeyed him without question."
            ),

            ThiefMonologue(
                "Money."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "Power."
            ),

            Narration(
                "Another pause."
            ),

            ThiefMonologue(
                "And people who are too frightened to refuse me."
            ),

            Narration(
                "He looked around the room."
            ),

            ThiefMonologue(
                "I could get used to this."
            ),

            Narration(
                "Then several police officers entered the house."
            ),

            Narration(
                "The thief looked up."
            ),

            Narration(
                "They stopped a short distance away."
            ),

            Narration(
                "None of them spoke immediately."
            ),

            Narration(
                "The thief noticed something."
            ),

            Narration(
                "They looked nervous."
            ),

            ThiefMonologue(
                "They're afraid."
            ),

            Narration(
                "His expression changed."
            ),

            Thief(
                "What's the matter?"
            ),

            Narration(
                "No answer."
            ),

            Thief(
                "Something you want to discuss?"
            ),

            Narration(
                "One of the officers finally stepped forward."
            ),

            Officer(
                "Chief..."
            ),

            Narration(
                "He hesitated."
            ),

            Officer(
                "You're under arrest."
            ),

            Narration(
                "The thief stared at him."
            ),

            Narration(
                "Then at the other officers."
            ),

            Narration(
                "They were still hesitant."
            ),

            Thief(
                "Are you certain?"
            ),

            Narration(
                "Silence."
            ),

            Thief(
                "You should think carefully before doing something like this."
            ),

            Narration(
                "The officers exchanged glances."
            ),

            ThiefMonologue(
                "They're not confident."
            ),

            Thief(
                "You know who you're dealing with."
            ),

            Narration(
                "One officer lowered his eyes."
            ),

            Narration(
                "The thief took a step toward them."
            ),

            Thief(
                "Perhaps we should discuss this privately."
            ),

            Narration(
                "Before anyone could answer, a senior police officer entered the Chief's home."
            ),

            Narration(
                "He walked calmly toward them."
            ),

            Narration(
                "He looked at the thief."
            ),

            SeniorOfficer(
                "Don't try your tricks here."
            ),

            Narration(
                "The thief turned toward him."
            ),

            SeniorOfficer(
                "They won't work this time."
            ),

            Narration(
                "The thief's expression hardened."
            ),

            Thief(
                "And who exactly are you?"
            ),

            SeniorOfficer(
                "Someone who's been waiting for this moment."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            Debug.Log(
                "+1 Hour | -1 Energy"
            );

            StartScene9();
        });
    }


   
    // SCENE 9
    // THE TRUTH BEHIND THE ARREST


    private void StartScene9()
    {
        Debug.Log(
            "CHIEF — Scene 9: The Truth Behind the Arrest"
        );

        DialogueLine[] scene =
        {
            Narration(
                "The thief was taken away."
            ),

            Narration(
                "For the first time that day, he had no maids."
            ),

            Narration(
                "No office."
            ),

            Narration(
                "No authority."
            ),

            Narration(
                "No one waiting for his orders."
            ),

            Narration(
                "He was taken into custody."
            ),

            Narration(
                "Documents were placed before him."
            ),

            Narration(
                "The senior officer sat across from him."
            ),

            Thief(
                "What is this?"
            ),

            Narration(
                "The officer placed a small video recording device on the table."
            ),

            Thief(
                "What is that?"
            ),

            Narration(
                "The officer pressed a button."
            ),

            Narration(
                "The screen came to life."
            ),

            Narration(
                "A video began playing."
            ),

            Narration(
                "It showed the Chief's office."
            ),

            Narration(
                "The bank employee was standing in front of the desk."
            ),

            Narration(
                "The thief watched himself threatening the employee."
            ),

            Narration(
                "The entire exchange had been recorded."
            ),

            Thief(
                "It was the bank employee, huh?"
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "He secretly recorded a video of me threatening him."
            ),

            SeniorOfficer(
                "Yes."
            ),

            Narration(
                "The thief looked at the device."
            ),

            Thief(
                "So that's the evidence?"
            ),

            Narration(
                "The senior officer shook his head."
            ),

            SeniorOfficer(
                "Not all of it."
            ),

            Narration(
                "He placed another document on the table."
            ),

            SeniorOfficer(
                "It wasn't just the bank employee."
            ),

            Narration(
                "The thief looked at the document."
            ),

            SeniorOfficer(
                "It was also the lawyer who helped him file a pretty good case against you."
            ),

            Narration(
                "The thief looked at him."
            ),

            Thief(
                "The lawyer?"
            ),

            SeniorOfficer(
                "Yes."
            ),

            Thief(
                "I don't even know a lawyer."
            ),

            SeniorOfficer(
                "You didn't need to."
            ),

            Narration(
                "More documents were placed on the table."
            ),

            Narration(
                "The video recording."
            ),

            Narration(
                "Payment records."
            ),

            Narration(
                "Witness statements."
            ),

            Narration(
                "Official documents."
            ),

            Narration(
                "And the lawyer's case."
            ),

            Narration(
                "The thief stared at everything in silence."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);
            ChangeEnergy(-1);

            Debug.Log(
                "+0.5 Hour | -1 Energy"
            );

            StartScene9Questioning();
        });
    }


    // QUESTIONING
   

    private void StartScene9Questioning()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The questioning began."
            ),

            SeniorOfficer(
                "Tell us everything you did today."
            ),

            Narration(
                "The thief remained silent for a moment."
            ),

            Thief(
                "I was simply doing what the Chief normally does."
            ),

            Narration(
                "The senior officer looked at him."
            ),

            SeniorOfficer(
                "You were accepting money."
            ),

            SeniorOfficer(
                "Threatening people."
            ),

            SeniorOfficer(
                "Approving illegal arrangements."
            ),

            SeniorOfficer(
                "And using your position for personal gain."
            ),

            Thief(
                "That's one way to describe it."
            ),

            Narration(
                "The questioning continued."
            ),

            Narration(
                "Every decision from the day was examined."
            ),

            Narration(
                "Every payment."
            ),

            Narration(
                "Every document."
            ),

            Narration(
                "Every conversation."
            )
        };

        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-2);

            Debug.Log(
                "+2 Hours | -2 Energy"
            );

            StartScene10();
        });
    }


    // SCENE 10
    // WHAT WAS THE POWER WORTH?

    private void StartScene10()
    {
        Debug.Log(
            "CHIEF — Scene 10: What Was the Power Worth?"
        );

        DialogueLine[] scene =
        {
            Narration(
                "After the questioning was finished, the thief sat alone in his cell."
            ),

            Narration(
                "There was no luxurious room."
            ),

            Narration(
                "No maids."
            ),

            Narration(
                "No expensive food."
            ),

            Narration(
                "No one waiting for his instructions."
            ),

            Narration(
                "He looked down at his hands."
            ),

            Narration(
                "The same hands that had signed documents."
            ),

            Narration(
                "Approved payments."
            ),

            Narration(
                "Threatened people."
            ),

            Narration(
                "Controlled the village."
            ),

            Narration(
                "For a while, he said nothing."
            ),

            Narration(
                "Then he thought about the day."
            ),

            Narration(
                "The money."
            ),

            Narration(
                "The house."
            ),

            Narration(
                "The influence."
            ),

            Narration(
                "The people who had lowered their voices when they spoke to him."
            ),

            Narration(
                "All of it had felt so solid."
            ),

            Narration(
                "So permanent."
            ),

            Narration(
                "And yet—"
            ),

            Narration(
                "He was sitting in a jail cell."
            ),

            ThiefMonologue(
                "So that was power."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "For a while, everyone listened."
            ),

            Narration(
                "He looked toward the bars."
            ),

            ThiefMonologue(
                "And then it disappeared."
            ),

            Narration(
                "Silence."
            ),

            ThiefMonologue(
                "The money disappeared."
            ),

            Narration(
                "Another pause."
            ),

            ThiefMonologue(
                "The influence disappeared."
            ),

            Narration(
                "He looked down again."
            ),

            ThiefMonologue(
                "Even the fear disappeared."
            ),

            Narration(
                "He thought about the police officers who had stood before him."
            ),

            Narration(
                "They had been afraid."
            ),

            Narration(
                "But that had not saved him."
            ),

            ThiefMonologue(
                "Maybe that's the strange thing about power."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "You can have it one moment..."
            ),

            Narration(
                "He looked toward the ceiling."
            ),

            ThiefMonologue(
                "...and lose it the next."
            ),

            Narration(
                "He was quiet for a while."
            ),

            Narration(
                "Then another thought occurred to him."
            ),

            ThiefMonologue(
                "Perhaps tomorrow..."
            ),

            Narration(
                "A faint smile appeared."
            ),

            ThiefMonologue(
                "I should try someone else."
            ),

            Narration(
                "He leaned back against the wall."
            ),

            ThiefMonologue(
                "Maybe another life will be more interesting."
            ),

            Narration(
                "The thief closed his eyes."
            ),

            Narration(
                "And eventually, he fell asleep."
            ),

            Narration(
                "For today, the thief lived the life of the Village Chief."
            ),

            Narration(
                "But tomorrow, he would be someone else."
            ),

            Narration(
                "DAY 2 COMPLETE."
            )
        };

        ShowDialogue(scene, EndChiefDay);
    }



    // END OF DAY


    private void EndChiefDay()
    {
        Debug.Log(
            "=== CHIEF STORY COMPLETE ==="
        );

        if (dayManager != null)
        {
            dayManager.SleepUntilMorning();
        }
        else
        {
            Debug.LogError(
                "DayManager reference is missing!"
            );
        }

        Debug.Log("After Chief Day | Day: " +State.currentDay +" | Energy: " +State.energy +" | Deposited Gold: " +State.depositedGold +" | Carrying Gold: " +State.carryingGold);

    }

    // TESTING


    [ContextMenu("TEST - Start Chief Story")]
    private void TestStartChiefStory()
    {
        StartStory();
    }
}
