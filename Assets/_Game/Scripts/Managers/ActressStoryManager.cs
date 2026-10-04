using UnityEngine;
using System;

public class ActressStoryManager : MonoBehaviour
{
    public static ActressStoryManager Instance { get; private set; }

    public GameState State => GameManager.Instance.State;


    [Header("Managers")]

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private ChoiceManager choiceManager;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private DayManager dayManager;


    // ACTRESS STORY STATE


    // There are eight phone opportunities.
    // true = the message has been completely processed/rejected.

    private bool[] messageProcessed = new bool[8];


    // Used by the Special Theater opportunity.

    private bool specialTheaterAuditioned = false;
    private bool specialTheaterCallbackDone = false;


    // The gold popup appears only once during the Actress day.

    private bool firstMoneyDepositPopupShown = false;


    // Used when moving through the phone message pages.

    private int phonePage = 0;



    // AWAKE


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
        Debug.Log("=== ACTRESS STORY START ===");


        // A new possession starts with no carried gold.
        State.carryingGold = 0;


        // Reset Actress-specific state.

        for (int i = 0; i < messageProcessed.Length; i++)
        {
            messageProcessed[i] = false;
        }


        specialTheaterAuditioned = false;
        specialTheaterCallbackDone = false;
        firstMoneyDepositPopupShown = false;
        phonePage = 0;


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
            speaker = "Thief [Actress]",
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
            speaker = "Thief [Actress]",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Left,
            type = DialogueType.InternalMonologue,
            text = text
        };
    }


    private DialogueLine Director(string text)
    {
        return new DialogueLine
        {
            speaker = "Director",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine Producer(string text)
    {
        return new DialogueLine
        {
            speaker = "Producer",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine CastingDirector(string text)
    {
        return new DialogueLine
        {
            speaker = "Casting Director",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine TheatreOrganizer(string text)
    {
        return new DialogueLine
        {
            speaker = "Theatre Organizer",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }


    private DialogueLine OldFriend(string text)
    {
        return new DialogueLine
        {
            speaker = "Old Friend",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }



    // DIALOGUE START HELPERS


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


    private void PrepareChoiceUI()
    {
        if (dialogueManager != null &&
            dialogueManager.dialogueUI != null &&
            dialogueManager.dialogueUI.dialogueBox != null)
        {
            dialogueManager.dialogueUI.dialogueBox.SetActive(false);
        }
    }


    private void ShowChoice(
        string question,
        string option1,
        string option2,
        Action<int> callback)
    {
        PrepareChoiceUI();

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
        PrepareChoiceUI();

        choiceManager.ShowChoice(
            question,
            option1,
            option2,
            option3,
            callback
        );
    }


    private void ShowChoice(
        string question,
        string option1,
        string option2,
        string option3,
        string option4,
        Action<int> callback)
    {
        PrepareChoiceUI();

        choiceManager.ShowChoice(
            question,
            option1,
            option2,
            option3,
            option4,
            callback
        );
    }


    private void ShowSingleChoice(
        string question,
        string option1,
        Action<int> callback)
    {
        PrepareChoiceUI();

        choiceManager.ShowChoice(
            question,
            option1,
            callback
        );
    }



    // SCENE 1
    // THE ACTRESS


    private void StartScene1()
    {
        Debug.Log(
            "ACTRESS — Scene 1: The Actress"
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
                "The room was small."
            ),

            Narration(
                "Very small."
            ),

            Narration(
                "A single bed stood against one wall."
            ),

            Narration(
                "A modest table sat near the window."
            ),

            Narration(
                "There were a few old photographs."
            ),

            Narration(
                "Several framed awards."
            ),

            Narration(
                "Some magazines with familiar faces on their covers."
            ),

            Narration(
                "The thief slowly sat up."
            ),

            Narration(
                "He looked around."
            ),

            Narration(
                "Then toward a mirror."
            ),

            Narration(
                "He stood."
            ),

            Narration(
                "He stared at his reflection."
            ),

            ThiefMonologue(
                "Who have I transformed into?"
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "I wonder which actress this is."
            ),

            Narration(
                "He looked at the reflection again."
            ),

            Thief(
                "No."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "No... it can't be."
            ),

            Narration(
                "He stepped closer to the mirror."
            ),

            Thief(
                "Nyameru Shoujo."
            ),

            Narration(
                "He stared at himself."
            ),

            Narration(
                "For several seconds, he said nothing."
            ),

            ThiefMonologue(
                "The biggest star in the country."
            ),

            Narration(
                "He looked around the modest apartment."
            ),

            Narration(
                "There were old awards covered in dust."
            ),

            Narration(
                "Photographs from another time."
            ),

            Narration(
                "Magazine covers celebrating a career that had once seemed unstoppable."
            ),

            Narration(
                "Then he noticed something else."
            ),

            Narration(
                "Bills."
            ),

            Narration(
                "Rent notices."
            ),

            Narration(
                "A nearly empty refrigerator."
            ),

            ThiefMonologue(
                "The biggest star in the country... worrying about ordinary bills."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "The highest of highs... and now this."
            ),

            Narration(
                "He looked at the old photographs again."
            ),

            ThiefMonologue(
                "Fame really is an unreliable currency."
            ),

            Narration(
                "He turned away from the mirror."
            ),

            ThiefMonologue(
                "She needs work."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "Then I'll find her work."
            ),

            ThiefMonologue(
                "I won't let Nyameru Shoujo's memory fade away like this."
            ),

            ThiefMonologue(
                "Nyameru Shoujo is a star."
            ),

            Narration(
                "He smiled faintly."
            ),

            ThiefMonologue(
                "And I'll make her a star again."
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
                "A little later, the thief prepared a simple breakfast."
            ),

            Narration(
                "There was rice."
            ),

            Narration(
                "Miso soup."
            ),

            Narration(
                "Nothing extravagant."
            ),

            Narration(
                "He sat quietly at the small table."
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
                "The thief ate slowly."
            ),

            Narration(
                "The meal was simple."
            ),

            Narration(
                "But warm."
            ),

            Narration(
                "And filling."
            ),

            ThiefMonologue(
                "Simple is fine."
            ),

            Narration(
                "He finished his meal."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);
            ChangeEnergy(+4);

            Debug.Log(
                "+0.5 Hour | +4 Energy"
            );

            ShowPhoneIntroduction();
        });
    }


    private void SkipBreakfast()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief looked at the breakfast."
            ),

            Narration(
                "Then toward the phone."
            ),

            Thief(
                "I have work to find."
            ),

            Narration(
                "He stood up."
            )
        };


        ShowDialogue(scene, () =>
        {
            Debug.Log(
                "+0 Hour | +0 Energy"
            );

            ShowPhoneIntroduction();
        });
    }


    // PHONE INTRODUCTION


    private void ShowPhoneIntroduction()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief picked up the phone."
            ),

            Narration(
                "Eight messages were waiting."
            ),

            Narration(
                "Each message could be opened in any order."
            ),

            Narration(
                "Once a message was rejected, it could not be opened again."
            ),

            Narration(
                "If he accepted a message, he would travel to the location and deal with the actual opportunity there."
            ),

            Narration(
                "Accepting an invitation did not necessarily mean accepting the job."
            ),

            Narration(
                "The thief looked at the eight messages."
            )
        };


        ShowDialogue(scene, ShowPhoneMenu);
    }



    // PHONE MENU


    private void ShowPhoneMenu()
    {
        if (AllMessagesProcessed())
        {
            OfferSleepOnly();
            return;
        }


        // Always start from the first available page.

        phonePage = 0;


        ShowPhonePage();
    }


    private void ShowPhonePage()
    {
        int firstMessage = phonePage * 2;


        int firstAvailable = FindAvailableMessage(firstMessage);


        if (firstAvailable == -1)
        {
            firstAvailable = FindAvailableMessage(0);
        }


        if (firstAvailable == -1)
        {
            OfferSleepOnly();
            return;
        }


        int secondAvailable =
            FindAvailableMessage(firstAvailable + 1);


        bool hasMorePages =
            FindAvailableMessage(firstAvailable + 2) != -1;


        string option1 = GetMessageTitle(firstAvailable);


        if (secondAvailable == -1)
        {
            ShowSingleChoice(
                "PHONE — SELECT A MESSAGE",
                option1,
                choice =>
                {
                    ProcessPhoneMessage(firstAvailable);
                }
            );

            return;
        }


        string option2 = GetMessageTitle(secondAvailable);


        if (hasMorePages)
        {
            ShowChoice(
                "PHONE — SELECT A MESSAGE",
                option1,
                option2,
                "NEXT PAGE",
                choice =>
                {
                    if (choice == 0)
                    {
                        ProcessPhoneMessage(firstAvailable);
                    }
                    else if (choice == 1)
                    {
                        ProcessPhoneMessage(secondAvailable);
                    }
                    else
                    {
                        phonePage++;
                        ShowPhonePage();
                    }
                }
            );
        }
        else
        {
            ShowChoice(
                "PHONE — SELECT A MESSAGE",
                option1,
                option2,
                choice =>
                {
                    if (choice == 0)
                    {
                        ProcessPhoneMessage(firstAvailable);
                    }
                    else
                    {
                        ProcessPhoneMessage(secondAvailable);
                    }
                }
            );
        }
    }


    private int FindAvailableMessage(int startIndex)
    {
        for (int i = startIndex; i < messageProcessed.Length; i++)
        {
            if (!messageProcessed[i])
            {
                return i;
            }
        }

        return -1;
    }


    private bool AllMessagesProcessed()
    {
        for (int i = 0; i < messageProcessed.Length; i++)
        {
            if (!messageProcessed[i])
            {
                return false;
            }
        }

        return true;
    }


    private string GetMessageTitle(int message)
    {
        switch (message)
        {
            case 0:
                return "1. PASSIONATE INDIE FILM";

            case 1:
                return "2. MAAZA STUDIO";

            case 2:
                return "3. THE THIEF WHO BECAME SOMEONE ELSE";

            case 3:
                return "4. MAJOR BLOCKBUSTER";

            case 4:
                return "5. MYSTERY THRILLER";

            case 5:
                return "6. MIND-BENDING SCI-FI";

            case 6:
                return "7. SPECIAL THEATER";

            case 7:
                return "8. OLD FRIEND";

            default:
                return "MESSAGE";
        }
    }


    private void ProcessPhoneMessage(int message)
    {
        switch (message)
        {
            case 0:
                StartMessage1();
                break;

            case 1:
                StartMessage2();
                break;

            case 2:
                StartMessage3();
                break;

            case 3:
                StartMessage4();
                break;

            case 4:
                StartMessage5();
                break;

            case 5:
                StartMessage6();
                break;

            case 6:
                StartMessage7();
                break;

            case 7:
                StartMessage8();
                break;
        }
    }



    // MESSAGE 1
    // PASSIONATE INDIE FILM


    private void StartMessage1()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — FILM PROJECT — NYAMERU SHOUJO"
            ),

            Narration(
                "A small independent film team is looking for a lead actress."
            ),

            Narration(
                "The film follows a Japanese actress who travels to India."
            ),

            Narration(
                "She struggles with the differences between the life she knew and the life she discovers there."
            ),

            Narration(
                "Along the way, she becomes fascinated by the culture, encounters new experiences, meets different people, and discovers new perspectives on life."
            ),

            Narration(
                "The team knows their budget is limited."
            ),

            Narration(
                "But they genuinely believe in the story."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT INVITATION",
                "REJECT INVITATION",
                OnMessage1Choice
            );
        });
    }


    private void OnMessage1Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage1Invitation();
        }
        else
        {
            RejectMessage1();
        }
    }


    private void RejectMessage1()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "They clearly care about the film."
            ),

            ThiefMonologue(
                "But Nyameru Shoujo needs more than admiration."
            ),

            ThiefMonologue(
                "She needs something that can actually help her move forward."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[0] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage1Invitation()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief travelled to meet the filmmakers."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            StartMessage1Location();
        });
    }


    private void StartMessage1Location()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The filmmakers explained the project in detail."
            ),

            Narration(
                "It was clearly a small production."
            ),

            Narration(
                "The resources were limited."
            ),

            Narration(
                "The budget was limited."
            ),

            Narration(
                "But the people sitting across from him were enthusiastic."
            ),

            Narration(
                "They spoke about the story with genuine excitement."
            ),

            Narration(
                "They weren't interested in using Nyameru Shoujo's name simply to attract attention."
            ),

            Narration(
                "They wanted her to act."
            ),

            Narration(
                "Really act."
            ),

            Narration(
                "They wanted to give her a character that would require her entire range."
            ),

            ThiefMonologue(
                "They aren't trying to use her name."
            ),

            ThiefMonologue(
                "They want her to act."
            ),

            ThiefMonologue(
                "They want to see what Nyameru Shoujo can actually do."
            ),

            ThiefMonologue(
                "Their budget is small."
            ),

            ThiefMonologue(
                "Their resources are smaller."
            ),

            ThiefMonologue(
                "But their respect for her craft is obvious."
            ),

            Director(
                "I'm afraid this isn't much."
            ),

            Narration(
                "The payment offered was thirty gold."
            ),

            ThiefMonologue(
                "Thirty gold isn't much."
            ),

            ThiefMonologue(
                "But Nyameru Shoujo would probably enjoy this."
            ),

            ThiefMonologue(
                "Perhaps that matters too."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE FILM?",
                "ACCEPT",
                "REJECT",
                OnMessage1ProjectChoice
            );
        });
    }


    private void OnMessage1ProjectChoice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage1Project();
        }
        else
        {
            RejectMessage1Project();
        }
    }


    private void AcceptMessage1Project()
    {
        DialogueLine[] scene =
        {
            Director(
                "We'd be honoured to have you."
            ),

            Narration(
                "The thief accepted the project."
            ),

            ThiefMonologue(
                "Let's see what Nyameru Shoujo can do with this."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);
            AddCarryingGold(30);

            messageProcessed[0] = true;

            Debug.Log(
                "+1 Hour | -1 Energy | +30 Gold"
            );

            AfterGoldEarned(CompleteOpportunity);
        });
    }


    private void RejectMessage1Project()
    {
        DialogueLine[] scene =
        {
            Thief(
                "I appreciate the offer."
            ),

            Thief(
                "But I don't think this is the right project for Nyameru Shoujo."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[0] = true;

            CompleteOpportunity();
        });
    }




    // MESSAGE 2
    // MAAZA STUDIO


    private void StartMessage2()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — MAAZA STUDIO"
            ),

            Narration(
                "A major studio has invited Nyameru Shoujo to participate in a new film."
            ),

            Narration(
                "The project appears to have a large budget."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT",
                "REJECT",
                OnMessage2Choice
            );
        });
    }


    private void OnMessage2Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage2Invitation();
        }
        else
        {
            RejectMessage2();
        }
    }


    private void RejectMessage2()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "A major studio."
            ),

            ThiefMonologue(
                "But I don't think Nyameru Shoujo needs every opportunity simply because it comes from a major studio."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[1] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage2Invitation()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief travelled to Maaza Studio."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            StartMessage2Location();
        });
    }


    private void StartMessage2Location()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The producer explained the project."
            ),

            Producer(
                "We're mainly looking to complete the project efficiently."
            ),

            Narration(
                "The thief looked at him."
            ),

            Producer(
                "There are certain financial advantages to producing it this year."
            ),

            Narration(
                "The thief understood."
            ),

            Narration(
                "A tax write-off."
            ),

            ThiefMonologue(
                "A major studio."
            ),

            ThiefMonologue(
                "And this is what they intend to do with her."
            ),

            Narration(
                "He looked at the payment."
            ),

            Narration(
                "Two hundred and fifty gold."
            ),

            ThiefMonologue(
                "Two hundred and fifty."
            ),

            ThiefMonologue(
                "Nyameru Shoujo does need money."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE MAAZA STUDIO PROJECT?",
                "ACCEPT",
                "REJECT",
                OnMessage2ProjectChoice
            );
        });
    }


    private void OnMessage2ProjectChoice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage2Project();
        }
        else
        {
            RejectMessage2Project();
        }
    }


    private void AcceptMessage2Project()
    {
        DialogueLine[] scene =
        {
            Producer(
                "Good."
            ),

            Producer(
                "This is the advance payment."
            ),

            Producer(
                "Two hundred and fifty gold."
            ),

            ThiefMonologue(
                "It isn't a good project."
            ),

            ThiefMonologue(
                "There is no passion here."
            ),

            ThiefMonologue(
                "But there is money."
            ),

            ThiefMonologue(
                "Perhaps Nyameru Shoujo would appreciate that more right now."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-3);
            AddCarryingGold(250);

            messageProcessed[1] = true;

            Debug.Log(
                "+1 Hour | -3 Energy | +250 Gold"
            );

            AfterGoldEarned(CompleteOpportunity);
        });
    }


    private void RejectMessage2Project()
    {
        DialogueLine[] scene =
        {
            Thief(
                "I appreciate the offer."
            ),

            Thief(
                "But I don't think this is the right project for Nyameru Shoujo."
            ),

            Thief(
                "She deserves a film that actually wants her."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[1] = true;

            CompleteOpportunity();
        });
    }



    // MESSAGE 3
    // THE THIEF WHO BECAME SOMEONE ELSE


    private void StartMessage3()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — THE THIEF WHO BECAME SOMEONE ELSE"
            ),

            Narration(
                "A theatrical production is preparing a performance of The Thief Who Became Someone Else."
            ),

            Narration(
                "They would like Nyameru Shoujo to reprise her role as the female lead."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT",
                "REJECT",
                OnMessage3Choice
            );
        });
    }


    private void OnMessage3Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage3();
        }
        else
        {
            RejectMessage3();
        }
    }


    private void RejectMessage3()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "I know this play."
            ),

            ThiefMonologue(
                "But I shouldn't box Nyameru Shoujo into the roles she has already played."
            ),

            ThiefMonologue(
                "She should have the chance to try something new."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[2] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage3()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief travelled to the theatre."
            ),

            Narration(
                "He looked at the stage."
            ),

            Narration(
                "Then at the script."
            ),

            Narration(
                "He smiled."
            ),

            Narration(
                "He knew this story."
            ),

            Narration(
                "He had seen it years ago."
            ),

            Narration(
                "He remembered the lines."
            ),

            ThiefMonologue(
                "I've watched this countless times."
            ),

            ThiefMonologue(
                "I know these lines."
            ),

            ThiefMonologue(
                "I know this role almost line by line."
            ),

            ThiefMonologue(
                "I know what Nyameru Shoujo would do."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-1);

            StartMessage3Performance();
        });
    }


    private void StartMessage3Performance()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The performance began."
            ),

            Narration(
                "And something unexpected happened."
            ),

            Narration(
                "The thief performed."
            ),

            Narration(
                "He did not simply imitate Nyameru Shoujo."
            ),

            Narration(
                "He became her."
            ),

            Narration(
                "He found the emotions."
            ),

            Narration(
                "The timing."
            ),

            Narration(
                "The movement."
            ),

            Narration(
                "The voice."
            ),

            Narration(
                "The audience watched in silence."
            ),

            Narration(
                "Then the final scene ended."
            ),

            Narration(
                "For a moment, the theatre was completely quiet."
            ),

            Narration(
                "Then the audience stood."
            ),

            Narration(
                "Applause filled the theatre."
            ),

            Narration(
                "Hundreds of people were on their feet."
            ),

            Narration(
                "The thief stood frozen."
            ),

            Narration(
                "He looked out at them."
            ),

            Narration(
                "A standing ovation."
            ),

            ThiefMonologue(
                "I... did that."
            ),

            Narration(
                "The applause continued."
            ),

            Narration(
                "The thief smiled."
            ),

            Narration(
                "After the performance, the organizer approached him."
            ),

            TheatreOrganizer(
                "That was extraordinary."
            ),

            TheatreOrganizer(
                "That may have been your best performance in years."
            ),

            ThiefMonologue(
                "Nyameru Shoujo really is extraordinary."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);
            ChangeEnergy(-2);
            AddCarryingGold(120);

            messageProcessed[2] = true;

            Debug.Log(
                "+0.5 Hour | -2 Energy | +120 Gold"
            );

            AfterGoldEarned(CompleteOpportunity);
        });
    }



    // MESSAGE 4
    // MAJOR BLOCKBUSTER


    private void StartMessage4()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — MAJOR BLOCKBUSTER AUDITION"
            ),

            Narration(
                "Casting is currently underway for a major film."
            ),

            Narration(
                "They are looking for an actress who can guarantee audience attention and strong box-office interest."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT",
                "REJECT",
                OnMessage4Choice
            );
        });
    }


    private void OnMessage4Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage4();
        }
        else
        {
            RejectMessage4();
        }
    }


    private void RejectMessage4()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "A major blockbuster."
            ),

            ThiefMonologue(
                "And they are already talking about attention and box office."
            ),

            ThiefMonologue(
                "Perhaps Nyameru Shoujo needs something more than a desperate attempt to prove that her name still sells."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[3] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage4()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief travelled to the audition."
            ),

            CastingDirector(
                "We need someone who can guarantee attention."
            ),

            CastingDirector(
                "Someone whose name can bring an audience."
            ),

            CastingDirector(
                "I'm sorry, Miss Shoujo."
            ),

            CastingDirector(
                "We don't think your current popularity is enough for this role."
            ),

            Thief(
                "You..."
            ),

            Thief(
                "You don't want to cast Nyameru Shoujo?"
            ),

            Thief(
                "How could you do that?"
            ),

            Thief(
                "Nyameru Shoujo is one of the most talented actresses in the country."
            ),

            ThiefMonologue(
                "Oh."
            ),

            ThiefMonologue(
                "I am Nyameru Shoujo."
            ),

            CastingDirector(
                "I'm sorry, but I don't think you're the right person for this film."
            ),

            CastingDirector(
                "We're looking for someone else."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            messageProcessed[3] = true;

            CompleteOpportunity();
        });
    }



    // MESSAGE 5
    // MYSTERY THRILLER


    private void StartMessage5()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — MYSTERY THRILLER AUDITION"
            ),

            Narration(
                "The character has been trapped inside a room for thirty days."
            ),

            Narration(
                "At the end of the thirty days, the door finally opens."
            ),

            Narration(
                "The filmmakers want to see how the character reacts."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT",
                "REJECT",
                OnMessage5Choice
            );
        });
    }


    private void OnMessage5Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage5();
        }
        else
        {
            RejectMessage5();
        }
    }


    private void RejectMessage5()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "Thirty days in one room."
            ),

            ThiefMonologue(
                "That sounds rather unpleasant."
            ),

            ThiefMonologue(
                "I think I'll look for something that can help Nyameru Shoujo without making her suffer for it."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[4] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage5()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief travelled to the audition."
            ),

            Director(
                "The character has been locked inside a room for thirty days."
            ),

            Director(
                "After thirty days, the door opens."
            ),

            Director(
                "What does she do?"
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            ShowMysteryChoice();
        });
    }


    private void ShowMysteryChoice()
    {
        ShowChoice(
            "HOW DOES SHE REACT?",
            "SHE CAN'T BELIEVE THE DOOR IS REALLY OPEN",
            "SHE IS WEAK, DESPERATE, AND CRAWLS OUT IMMEDIATELY",
            OnMysteryChoice
        );
    }


    private void OnMysteryChoice(int choice)
    {
        if (choice == 0)
        {
            MysteryWrongAnswer();
        }
        else
        {
            MysteryCorrectAnswer();
        }
    }


    private void MysteryWrongAnswer()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "Thirty days without sunlight."
            ),

            ThiefMonologue(
                "Perhaps after that long, even freedom would feel unreal."
            ),

            Director(
                "I'm sorry."
            ),

            Director(
                "I don't think you're the right person for the role."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-3);

            messageProcessed[4] = true;

            CompleteOpportunity();
        });
    }


    private void MysteryCorrectAnswer()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "Thirty days."
            ),

            ThiefMonologue(
                "After thirty days, she wouldn't stop to wonder whether freedom was real."
            ),

            ThiefMonologue(
                "The door is open."
            ),

            ThiefMonologue(
                "Get out."
            ),

            Director(
                "This is exactly what I was looking for."
            ),

            Director(
                "This is the exact approach I want for the character."
            ),

            Director(
                "I'd like to hire you for the film."
            ),

            Director(
                "This is the advance payment."
            ),

            Director(
                "One hundred and eighty gold."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-3);
            AddCarryingGold(180);

            messageProcessed[4] = true;

            Debug.Log(
                "+2 Hours | -3 Energy | +180 Gold"
            );

            AfterGoldEarned(CompleteOpportunity);
        });
    }


    // MESSAGE 6
    // MIND-BENDING SCI-FI


    private void StartMessage6()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — SCIENCE-FICTION FILM AUDITION"
            ),

            Narration(
                "The film involves space travel, wormholes, relativity, and time dilation."
            ),

            Narration(
                "Nyameru Shoujo has been recommended for the role."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT",
                "REJECT",
                OnMessage6Choice
            );
        });
    }


    private void OnMessage6Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage6();
        }
        else
        {
            RejectMessage6();
        }
    }


    private void RejectMessage6()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "Wormholes."
            ),

            ThiefMonologue(
                "Relativity."
            ),

            ThiefMonologue(
                "I think Nyameru Shoujo deserves a project where I have at least some idea what everyone is talking about."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[5] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage6()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief travelled to the audition."
            ),

            Director(
                "Let's begin with something simple."
            ),

            Director(
                "Imagine there are twin brothers."
            ),

            Director(
                "One remains on Earth."
            ),

            Director(
                "The other travels through space at an extremely high speed and eventually returns."
            ),

            Director(
                "What would the age gap between them be?"
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            ShowSciFiChoice();
        });
    }


    private void ShowSciFiChoice()
    {
        ShowChoice(
            "WHAT WOULD THE AGE GAP BE?",
            "20 YEARS",
            "40 YEARS",
            "90 YEARS",
            "I DON'T KNOW THE EXACT AGE GAP",
            OnSciFiChoice);
    }


    private void SciFiWrongAnswer()
    {
        DialogueLine[] scene =
        {
        ThiefMonologue(
            "That's my answer."
        ),

        Director(
            "I'm sorry."
        ),

        Director(
            "I don't think you're the right person for this role."
        )
    };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-2);

            messageProcessed[5] = true;

            CompleteOpportunity();
        });
    }





    // Kept separate so the three incorrect options share the same result.

    private void OnSciFiChoice(int choice)
    {
        if (choice == 3)
        {
            SciFiCorrectAnswer();
        }
        else
        {
            SciFiWrongAnswer();
        }
    }


    private void SciFiCorrectAnswer()
    {
        DialogueLine[] scene =
        {
            Thief(
                "I don't know the exact age gap between them."
            ),

            Thief(
                "But one thing I do know about time dilation."
            ),

            Thief(
                "If the person in the spacecraft is moving at an extremely high, near-light speed, he experiences time much more slowly compared with the person on Earth."
            ),

            Thief(
                "So when he returns, the brother who stayed on Earth would be much older."
            ),

            Director(
                "That's exactly right."
            ),

            Director(
                "This is exactly the understanding I was looking for."
            ),

            Director(
                "I'd like to hire you."
            ),

            Director(
                "This is the advance payment."
            ),

            Director(
                "One hundred and sixty gold."
            ),

            ThiefMonologue(
                "Perhaps remembering old television shows is useful after all."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(120);
            ChangeEnergy(-2);
            AddCarryingGold(160);

            messageProcessed[5] = true;

            Debug.Log(
                "+2 Hours | -2 Energy | +160 Gold"
            );

            AfterGoldEarned(CompleteOpportunity);
        });
    }



    // MESSAGE 7
    // SPECIAL THEATER


    private void StartMessage7()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — AUDITION TODAY — THEATRE PERFORMANCE"
            ),

            Narration(
                "Please show up for your audition today."
            ),

            Narration(
                "The production is currently casting the female lead."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT",
                "REJECT",
                OnMessage7Choice
            );
        });
    }


    private void OnMessage7Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage7();
        }
        else
        {
            RejectMessage7();
        }
    }


    private void RejectMessage7()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "They've asked her to come today."
            ),

            ThiefMonologue(
                "But if they are already this rushed, I doubt the situation is ideal."
            ),

            ThiefMonologue(
                "Perhaps there will be another opportunity where Nyameru Shoujo can prove herself properly."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[6] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage7()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief hurried to the theatre."
            ),

            TheatreOrganizer(
                "Miss Shoujo?"
            ),

            TheatreOrganizer(
                "I'm afraid there has been a misunderstanding."
            ),

            TheatreOrganizer(
                "The audition has already happened."
            ),

            TheatreOrganizer(
                "We've already selected the female lead."
            ),

            TheatreOrganizer(
                "She is a very good actress."
            ),

            TheatreOrganizer(
                "But if you still want to give an audition, you may."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(60);
            ChangeEnergy(-1);

            ShowChoice(
                "GIVE THE AUDITION?",
                "YES, GIVE THE AUDITION",
                "NO, LEAVE",
                OnTheaterAuditionChoice
            );
        });
    }


    private void OnTheaterAuditionChoice(int choice)
    {
        if (choice == 0)
        {
            GiveTheaterAudition();
        }
        else
        {
            LeaveTheater();
        }
    }


    private void LeaveTheater()
    {
        DialogueLine[] scene =
        {
            Thief(
                "You've already selected someone."
            ),

            Thief(
                "I appreciate the opportunity, but I don't see much reason to audition for a role that has already been filled."
            ),

            Thief(
                "I'll keep looking."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[6] = true;

            CompleteOpportunity();
        });
    }


    private void GiveTheaterAudition()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "They've already chosen someone."
            ),

            ThiefMonologue(
                "But I'll still prove myself."
            ),

            Narration(
                "He stepped onto the stage."
            ),

            Narration(
                "The audition began."
            ),

            TheatreOrganizer(
                "That was wonderful."
            ),

            TheatreOrganizer(
                "We'll let you know."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(30);
            ChangeEnergy(-1);

            specialTheaterAuditioned = true;
            messageProcessed[6] = true;

            Debug.Log(
                "+0.5 Hour | -1 Energy | SpecialTheaterAuditioned = TRUE"
            );

            CompleteOpportunity();
        });
    }

    // MESSAGE 8
    // OLD FRIEND


    private void StartMessage8()
    {
        DialogueLine[] scene =
        {
            Narration(
                "PHONE MESSAGE — DINNER TONIGHT"
            ),

            Narration(
                "Nyameru,"
            ),

            Narration(
                "Are you free tonight?"
            ),

            Narration(
                "It's been a while."
            ),

            Narration(
                "Dinner, drinks, and perhaps karaoke?"
            ),

            Narration(
                "I'd like to see you."
            ),

            Narration(
                "— Your old friend"
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE INVITATION?",
                "ACCEPT",
                "REJECT",
                OnMessage8Choice
            );
        });
    }


    private void OnMessage8Choice(int choice)
    {
        if (choice == 0)
        {
            AcceptMessage8();
        }
        else
        {
            RejectMessage8();
        }
    }


    private void RejectMessage8()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "An old friend."
            ),

            ThiefMonologue(
                "What would I even say?"
            ),

            ThiefMonologue(
                "It would probably become awkward."
            ),

            ThiefMonologue(
                "I think I'll let Nyameru Shoujo keep her evening to herself."
            )
        };


        ShowDialogue(scene, () =>
        {
            messageProcessed[7] = true;

            CompleteOpportunity();
        });
    }


    private void AcceptMessage8()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief met Nyameru Shoujo's old friend."
            ),

            Narration(
                "The evening was warm."
            ),

            Narration(
                "They had dinner."
            ),

            Narration(
                "They talked."
            ),

            Narration(
                "They drank."
            ),

            Narration(
                "Eventually, they sang karaoke."
            ),

            Narration(
                "For a while, everything felt remarkably ordinary."
            ),

            OldFriend(
                "Nyameru."
            ),

            OldFriend(
                "I know things haven't been easy."
            ),

            OldFriend(
                "If you need money, I can help."
            ),

            Narration(
                "The friend placed an envelope on the table."
            ),

            OldFriend(
                "Please."
            ),

            OldFriend(
                "Take it."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowChoice(
                "ACCEPT THE MONEY?",
                "ACCEPT",
                "REFUSE",
                OnOldFriendMoneyChoice
            );
        });
    }


    private void OnOldFriendMoneyChoice(int choice)
    {
        if (choice == 0)
        {
            AcceptOldFriendMoney();
        }
        else
        {
            RefuseOldFriendMoney();
        }
    }


    private void AcceptOldFriendMoney()
    {
        DialogueLine[] scene =
        {
            ThiefMonologue(
                "Eighty gold."
            ),

            ThiefMonologue(
                "Perhaps accepting help isn't always weakness."
            ),

            OldFriend(
                "Take care of yourself, Nyameru."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(180);
            ChangeEnergy(-2);
            AddCarryingGold(80);

            messageProcessed[7] = true;

            Debug.Log(
                "+3 Hours | -2 Energy | +80 Gold"
            );

            AfterGoldEarned(CompleteOpportunity);
        });
    }


    private void RefuseOldFriendMoney()
    {
        DialogueLine[] scene =
        {
            Thief(
                "No."
            ),

            Thief(
                "I want to stand on my own two feet."
            ),

            OldFriend(
                "I understand."
            )
        };


        ShowDialogue(scene, () =>
        {
            AdvanceTime(180);
            ChangeEnergy(-2);

            messageProcessed[7] = true;

            CompleteOpportunity();
        });
    }




    // AFTER GOLD IS EARNED


    private void AfterGoldEarned(Action onComplete)
    {
        if (firstMoneyDepositPopupShown)
        {
            onComplete.Invoke();
            return;
        }


        ShowChoice(
            "DEPOSIT THE GOLD?",
            "YES",
            "NO",
            choice =>
            {
                DialogueLine[] scene =
                {
                    ThiefMonologue(
                        "No..."
                    ),

                    ThiefMonologue(
                        "I'm not stealing from Nyameru Shoujo."
                    ),

                    ThiefMonologue(
                        "Not in this lifetime."
                    )
                };


                ShowDialogue(scene, () =>
                {
                    firstMoneyDepositPopupShown = true;

                    Debug.Log(
                        "FirstMoneyDepositPopupShown = TRUE"
                    );

                    onComplete.Invoke();
                });
            }
        );
    }



    // OPPORTUNITY COMPLETE

    private void CompleteOpportunity()
    {
        Debug.Log(
            "Actress opportunity processed."
        );


        if (AllMessagesProcessed())
        {
            OfferSleepOnly();
            return;
        }


        OfferContinueOrSleep();
    }



    // CONTINUE / SLEEP


    private void OfferContinueOrSleep()
    {
        ShowChoice(
            "WHAT SHOULD I DO?",
            "CONTINUE LOOKING FOR WORK",
            "REST FOR THE NIGHT",
            choice =>
            {
                if (choice == 0)
                {
                    ShowPhoneMenu();
                }
                else
                {
                    RestForNight();
                }
            }
        );
    }


    private void OfferSleepOnly()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The thief looked at the phone."
            ),

            Narration(
                "There were no more messages."
            ),

            Narration(
                "He had nothing left to pursue tonight."
            )
        };


        ShowDialogue(scene, () =>
        {
            ShowSingleChoice(
                "THE DAY IS OVER.",
                "REST FOR THE NIGHT",
                choice =>
                {
                    RestForNight();
                }
            );
        });
    }



    // REST FOR NIGHT


    private void RestForNight()
    {
        if (specialTheaterAuditioned &&
            !specialTheaterCallbackDone)
        {
            StartSpecialTheaterCallback();
            return;
        }


        StartNightScene();
    }



    // SPECIAL THEATER CALLBACK


    private void StartSpecialTheaterCallback()
    {
        specialTheaterCallbackDone = true;


        DialogueLine[] scene =
        {
            Narration(
                "The phone suddenly rang."
            ),

            Narration(
                "It was the theatre."
            ),

            TheatreOrganizer(
                "Miss Shoujo?"
            ),

            Thief(
                "Yes?"
            ),

            TheatreOrganizer(
                "The actress we selected has cancelled."
            ),

            Narration(
                "The thief sat up."
            ),

            TheatreOrganizer(
                "We reviewed your audition again."
            ),

            TheatreOrganizer(
                "We think you'd be the next best choice."
            ),

            TheatreOrganizer(
                "We would love for you to be a part of this prestigious play."
            ),

            TheatreOrganizer(
                "The money will be transferred to your bank account."
            ),

            Thief(
                "Thank you."
            ),

            Narration(
                "He ended the call."
            ),

            ThiefMonologue(
                "They had chosen someone else..."
            ),

            ThiefMonologue(
                "And yet, they called."
            ),

            ThiefMonologue(
                "Two hundred gold."
            ),

            ThiefMonologue(
                "Maybe tomorrow won't be quite as difficult for her."
            )
        };


        ShowDialogue(scene, () =>
        {
            AddCarryingGold(200);

            Debug.Log(
                "+200 Gold | Carrying: +200 Gold"
            );


            // The same one-time gold check applies
            // after this earning as well.

            if (!firstMoneyDepositPopupShown)
            {
                AfterGoldEarned(StartNightScene);
            }
            else
            {
                StartNightScene();
            }
        });
    }




    // NIGHT


    private void StartNightScene()
    {
        DialogueLine[] scene =
        {
            Narration(
                "The night grew quiet."
            ),

            Narration(
                "The thief sat alone."
            ),

            Narration(
                "He thought about the day."
            ),

            Narration(
                "There had been strange opportunities."
            ),

            Narration(
                "Unexpected conversations."
            ),

            Narration(
                "Moments of success."
            ),

            Narration(
                "Moments of rejection."
            ),

            Narration(
                "Some things had gone exactly as he hoped."
            ),

            Narration(
                "Others had not."
            ),

            ThiefMonologue(
                "She really was something."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "And perhaps she still is."
            ),

            Narration(
                "He looked down at the money he had managed to earn."
            ),

            ThiefMonologue(
                "It isn't enough to restore the life she once had."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "But it's something."
            ),

            ThiefMonologue(
                "For one day, at least, I managed to do something for Nyameru Shoujo."
            ),

            ThiefMonologue(
                "I hope I made her life a little easier."
            ),

            Narration(
                "He looked toward the photographs again."
            ),

            ThiefMonologue(
                "And perhaps..."
            ),

            ThiefMonologue(
                "Perhaps I can do a little more tomorrow."
            ),

            Narration(
                "He slowly closed his eyes."
            ),

            Narration(
                "The thief was grateful."
            ),

            Narration(
                "Not for the money."
            ),

            Narration(
                "Not for the opportunities."
            ),

            Narration(
                "But for the strange privilege of living, for one day, the life of someone he had admired for years."
            ),

            Narration(
                "He had tried to bring a little happiness into Nyameru Shoujo's life."
            ),

            Narration(
                "DAY 3 COMPLETE."
            )
        };


        ShowDialogue(scene, EndActressDay);
    }



    // END OF DAY

    private void EndActressDay()
    {
        Debug.Log(
            "=== ACTRESS STORY COMPLETE ==="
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


        Debug.Log(
            "After Actress Day | Day: " +
            State.currentDay +
            " | Energy: " +
            State.energy +
            " | Deposited Gold: " +
            State.depositedGold +
            " | Carrying Gold: " +
            State.carryingGold
        );
    }




    // TESTING


    [ContextMenu("TEST - Start Actress Story")]
    private void TestStartActressStory()
    {
        StartStory();
    }



}
