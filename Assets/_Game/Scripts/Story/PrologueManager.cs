using UnityEngine;

public class PrologueManager : MonoBehaviour
{
    public DialogueManager dialogueManager;

    public CharacterSelectionUI characterSelectionUI;


    private int currentScene = 0;

    private void Start()
    {
        StartScene1();
    }

    public void StartScene1()
    {
        currentScene = 1;

        DialogueLine[] scene1 =
        {
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "By sunset, the thief had reached the road leading to Murai."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "His purse was nearly empty."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Not because someone had stolen from him."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He had simply spent it all."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.InternalMonologue,
                text = "Stealing is easy."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.InternalMonologue,
                text = "Keeping the money is the difficult part."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Ahead, a village rested quietly between the hills."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Murai."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A place where nobody knew his face."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Perfect."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He continued down the road."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then something caught his eye."
            }
        };

        dialogueManager.StartDialogue(scene1);
    }

    public void StartScene2()
    {
        currentScene = 2;

        DialogueLine[] scene2 =
        {
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A small wooden shrine stood beside the road, almost hidden among the bamboo."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Inside the shrine, a piece of golden bamboo rested upon a velvet cushion."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Its top had been cut open, revealing a tiny golden princess within."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief stopped."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He looked around."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Nobody."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Well... that's valuable."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He carefully lifted the golden bamboo from the cushion."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Thank you."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He turned to leave."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The wind stopped."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The bamboo around the shrine fell completely still."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief slowly turned back."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A pale light had appeared behind him."
            }
        };

        dialogueManager.StartDialogue(scene2);
    }

    public void StartScene3()
    {
        currentScene = 3;

        DialogueLine[] scene3 =
        {
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A woman stood beside the shrine."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Her robes moved gently, though the air itself was still."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "She looked at the empty shrine."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then at the golden bamboo in his hands."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then at him."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Before you say anything—"
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "I was going to bring it back."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Eventually."
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "You cling tightly to the things that pass."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Then I suppose I should collect enough of them that I never have to let go."
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Is that what you believe?"
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "It's worked so far."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He expected anger."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Instead, she simply watched him."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "So... are you going to curse me?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "No."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Then what?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "I will give you a boon."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "After I stole from you?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Yes."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Nervous,
                position = PortraitPosition.Left,
                type = DialogueType.InternalMonologue,
                text = "This is suspicious."
            }
        };

        dialogueManager.StartDialogue(scene3);
    }

    public void StartScene4()
    {
        currentScene = 4;

        DialogueLine[] scene4 =
        {
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Kaguya-hime raised her hand."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The golden bamboo began to glow."
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "When morning comes, you may leave your body behind."
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "You may inhabit one villager."
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "For one day."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "One day?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "From six in the morning until six the next."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "And then?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "You return to yourself."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "And I can choose who?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Yes."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Anyone?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Anyone."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "And I get their memories?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "No."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Their skills?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "No."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "So I get the person..."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "...just not the useful parts."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Kaguya-hime said nothing."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief looked toward the village."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Windows glowed in the distance."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "People were beginning to settle in for the night."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He had come looking for something valuable."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Now he had something far stranger."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "What's the catch?"
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Choose carefully."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The light around her began to fade."
            },
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Tomorrow."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "And she was gone."
            }
        };

        dialogueManager.StartDialogue(scene4);
    }

    public void StartScene5()
    {
        currentScene = 5;

        DialogueLine[] scene5 =
        {
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The wind returned."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The bamboo whispered once more."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief stood alone beside the shrine."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He looked at the golden bamboo."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then toward Murai."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He didn't understand what Kaguya-hime wanted."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "But he understood one thing."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "She had given him an opportunity."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "And opportunities were meant to be used."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "One person."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "One day."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Who should I become?"
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A few possibilities crossed his mind."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Maybe a lawyer."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Or the Village Chief."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Perhaps an actress."
            },
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "There's bound to be people like that in every village."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Tomorrow morning, the thief would wake in someone else's life."
            },
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He just had to choose who it would be."
            }
        };

        dialogueManager.StartDialogue(scene5);
    }

    public void NextScene()
    {
        switch (currentScene)
        {
            case 1:
                StartScene2();
                break;

            case 2:
                StartScene3();
                break;

            case 3:
                StartScene4();
                break;

            case 4:
                StartScene5();
                break;

            case 5:
                Debug.Log("Prologue complete.");

                if (characterSelectionUI != null)
                {
                    characterSelectionUI.ShowSelection();
                }

                break;

        }
    }
}
