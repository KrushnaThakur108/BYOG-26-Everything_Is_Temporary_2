using UnityEngine;
using System;

public class FinalStoryManager : MonoBehaviour
{
    public static FinalStoryManager Instance { get; private set; }

    public GameState State => GameManager.Instance.State;


    [Header("Managers")]

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private ChoiceManager choiceManager;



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



    // START FINAL STORY

    public void StartStory()
    {
        Debug.Log(
            "=== FINAL STORY START ==="
        );


        if (choiceManager != null)
        {
            choiceManager.HideChoices();
        }


        StartScene1();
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
            speaker = "Thief",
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
            speaker = "Thief",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Left,
            type = DialogueType.InternalMonologue,
            text = text
        };
    }


    private DialogueLine KaguyaHime(string text)
    {
        return new DialogueLine
        {
            speaker = "Kaguya-hime",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Right,
            type = DialogueType.Dialogue,
            text = text
        };
    }




    // DIALOGUE START

    private void ShowDialogue(DialogueLine[] lines)
    {
        dialogueManager.StartDialogue(lines);
    }


    private void ShowDialogue(
        DialogueLine[] lines,
        Action onComplete)
    {
        dialogueManager.StartDialogue(
            lines,
            onComplete
        );
    }



    // CHOICE HELPER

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




    // SCENE 1
    // THE THIEF AWAKENS

    private void StartScene1()
    {
        Debug.Log(
            "FINAL — Scene 1: The Thief Awakens"
        );


        DialogueLine[] scene =
        {
            Narration(
                "The thief opened his eyes."
            ),

            Narration(
                "For a moment, he did not move."
            ),

            Narration(
                "He looked at his hands."
            ),

            Narration(
                "His arms."
            ),

            Narration(
                "His clothes."
            ),

            Narration(
                "Then he slowly sat up."
            ),

            Narration(
                "He looked toward the village."
            ),

            Narration(
                "The houses."
            ),

            Narration(
                "The roads."
            ),

            Narration(
                "The people."
            ),

            Narration(
                "And then he understood."
            ),

            ThiefMonologue(
                "I've possessed everyone."
            ),

            Narration(
                "A pause."
            ),

            ThiefMonologue(
                "I've finally run out of people to possess."
            ),

            Narration(
                "He looked around the village."
            ),

            Narration(
                "For the first time in several days, there was no unfamiliar face waiting for him."
            ),

            Narration(
                "No new life."
            ),

            Narration(
                "No new identity."
            ),

            Narration(
                "No one left."
            ),

            Narration(
                "A voice came from behind him."
            ),

            Narration(
                "The thief froze."
            ),

            Narration(
                "He slowly turned around."
            ),

            Narration(
                "A woman stood behind him."
            ),

            Narration(
                "Her robes were impossibly long, flowing around her as though they were floating in the air."
            ),

            Narration(
                "There was something otherworldly about her presence."
            ),

            Narration(
                "The thief recognized her."
            ),

            Narration(
                "The same woman who had appeared before him."
            ),

            Narration(
                "The same woman who had begun this strange journey."
            ),

            KaguyaHime(
                "You have experienced many lives."
            ),

            Narration(
                "A pause."
            ),

            KaguyaHime(
                "You have seen many things."
            ),

            Narration(
                "She stepped closer."
            ),

            KaguyaHime(
                "I wish to know what you have experienced."
            ),

            Narration(
                "A pause."
            ),

            KaguyaHime(
                "Tell me about the lives you have lived."
            )
        };


        ShowDialogue(
            scene,
            StartScene2
        );
    }




    // SCENE 2
    // WHAT HE EXPERIENCED

    private void StartScene2()
    {
        Debug.Log(
            "FINAL — Scene 2: What He Experienced"
        );


        DialogueLine[] scene =
        {
            Narration(
                "The thief remained silent for a while."
            ),

            Narration(
                "There were many things he could have said."
            ),

            Narration(
                "Many things he had seen."
            ),

            Narration(
                "Many things he had felt."
            ),

            Narration(
                "Eventually, he began to speak."
            ),

            Thief(
                "I experienced things I never thought I would."
            ),

            Narration(
                "He looked toward the village."
            ),

            Thief(
                "I lived at the highest of highs."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I lived a life where people were ready to do almost anything at my one word."
            ),

            Narration(
                "For a moment, the thief thought of the Village Chief."
            ),

            Narration(
                "He remembered what it had been like to hold that position."
            ),

            Narration(
                "To have people listen to him."
            ),

            Narration(
                "To have people respect him."
            ),

            Narration(
                "To have people fear him."
            ),

            Thief(
                "People listened to me."
            ),

            Thief(
                "People respected me."
            ),

            Thief(
                "People were afraid of me."
            ),

            Narration(
                "A faint smile crossed his face."
            ),

            Thief(
                "I had money."
            ),

            Thief(
                "Power."
            ),

            Thief(
                "Influence."
            ),

            Thief(
                "And people who wanted to remain on my good side."
            ),

            Narration(
                "He paused."
            ),

            Narration(
                "For a moment, he remembered how much control he had once felt he possessed."
            ),

            Thief(
                "For a while, it felt as though nothing could happen without me knowing about it."
            ),

            Narration(
                "Silence."
            ),

            Narration(
                "The faint smile disappeared from his face."
            ),

            Thief(
                "And yet..."
            ),

            Thief(
                "All of it could disappear."
            ),

            Narration(
                "His expression changed."
            ),

            Thief(
                "Money."
            ),

            Thief(
                "Power."
            ),

            Thief(
                "Influence."
            ),

            Thief(
                "Even the respect and fear of other people."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "They were never really mine."
            ),

            Narration(
                "The thief was silent for a moment."
            ),

            Narration(
                "His thoughts moved to another life."
            ),

            Narration(
                "Another position."
            ),

            Narration(
                "Another kind of power."
            ),

            Thief(
                "As a lawyer, I saw something else."
            ),

            Thief(
                "I saw people who were powerless."
            ),

            Thief(
                "People who didn't know how to stand up for themselves."
            ),

            Thief(
                "People who weren't confident enough to fight for what they believed was right."
            ),

            Narration(
                "He thought about the people he had encountered during that life."
            ),

            Narration(
                "People who needed someone to speak for them."
            ),

            Narration(
                "People who struggled to make their voices heard."
            ),

            Narration(
                "Then he remembered Sumi."
            ),

            Thief(
                "The athlete was like that too."
            ),

            Narration(
                "A pause."
            ),

            Narration(
                "He remembered Sumi's ability."
            ),

            Narration(
                "Her speed."
            ),

            Narration(
                "Her determination."
            ),

            Narration(
                "The future she could have had."
            ),

            Thief(
                "She had the ability to run."
            ),

            Thief(
                "The ability to compete."
            ),

            Thief(
                "The ability to win medals for her country."
            ),

            Thief(
                "That was something she could count on."
            ),

            Narration(
                "The thief lowered his eyes."
            ),

            Narration(
                "For a moment, he remembered how certain she had once been that her ability would be enough."
            ),

            Thief(
                "Or at least, she thought she could."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "But even that was temporary."
            ),

            Narration(
                "He took a small breath."
            ),

            Thief(
                "And what was worse..."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "She wasn't even confident enough to stand up for herself."
            ),

            Narration(
                "He looked toward the village."
            ),

            Thief(
                "She needed someone to represent her."
            ),

            Thief(
                "Someone to speak when she couldn't."
            ),

            Narration(
                "He paused."
            ),

            Narration(
                "Something about that experience had stayed with him."
            ),

            Narration(
                "It had made him think about the difference between having power and being able to use it."
            ),

            Thief(
                "And that made me realize something."
            ),

            Thief(
                "Some people have so much power that everyone listens when they speak."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "And some people have so little confidence that no one hears them at all."
            ),

            Thief(
                "Some people believe someone will always protect them."
            ),

            Thief(
                "And some people have no one."
            ),

            Narration(
                "The thief looked at Kaguya-hime."
            ),

            Thief(
                "I suppose that is another thing I experienced."
            )
        };


        ShowDialogue(
            scene,
            StartScene3
        );
    }



 
    // SCENE 3
    // THE OTHER SIDE OF THE WORLD

    private void StartScene3()
    {
        Debug.Log(
            "FINAL — Scene 3: The Other Side of the World"
        );


        DialogueLine[] scene =
        {
            Narration(
                "The thief was quiet for a moment."
            ),

            Thief(
                "And then there was Nayameru Shoujo."
            ),

            Thief(
                "She was different."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I had seen her at the very top."
            ),

            Thief(
                "She was one of the biggest stars in the country."
            ),

            Thief(
                "Everyone knew her."
            ),

            Thief(
                "Everyone wanted her."
            ),

            Thief(
                "People wanted her name on their films."
            ),

            Narration(
                "He shook his head slightly."
            ),

            Thief(
                "And then I saw the other side of it."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "No one cared."
            ),

            Thief(
                "No one cared enough to give her an opportunity."
            ),

            Thief(
                "People looked at her as though she was finished."
            ),

            Thief(
                "They didn't care what she was capable of anymore."
            ),

            Thief(
                "They didn't care about the talent she still had."
            ),

            Thief(
                "They didn't even want to give her the chance to prove that she could still act."
            ),

            Narration(
                "He looked down."
            ),

            Thief(
                "Once, her name could have filled a room."
            ),

            Thief(
                "And now people couldn't even be bothered to listen."
            ),

            Narration(
                "Silence."
            ),

            Thief(
                "That was strange."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "To watch someone go from being wanted by everyone..."
            ),

            Thief(
                "To being ignored by almost everyone."
            ),

            Narration(
                "He smiled faintly."
            ),

            Thief(
                "Even fame disappears."
            )
        };


        ShowDialogue(
            scene,
            StartScene4
        );
    }



    // SCENE 4
    // WHAT TEMPORARY REALLY MEANS

    private void StartScene4()
    {
        Debug.Log(
            "FINAL — Scene 4: What Temporary Really Means"
        );


        DialogueLine[] scene =
        {
            Narration(
                "The thief looked toward the village."
            ),

            Narration(
                "He had spent his life believing that the answer was simple."
            ),

            Narration(
                "More money."
            ),

            Narration(
                "More possessions."
            ),

            Narration(
                "More influence."
            ),

            Narration(
                "More power."
            ),

            Narration(
                "More of everything."
            ),

            Narration(
                "But now he wasn't so certain."
            ),

            Thief(
                "I thought money was everything."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I thought that if I collected enough of it, I'd never have to worry again."
            ),

            Narration(
                "He looked at the gold he had accumulated."
            ),

            Thief(
                "I thought the more I had, the happier I'd be."
            ),

            Narration(
                "A faint smile appeared."
            ),

            Thief(
                "But I was wrong about something."
            ),

            Narration(
                "He looked at Kaguya-hime."
            ),

            Thief(
                "Everything is temporary."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "Money is temporary."
            ),

            Thief(
                "Power is temporary."
            ),

            Thief(
                "Influence is temporary."
            ),

            Thief(
                "Strength is temporary."
            ),

            Thief(
                "Fame is temporary."
            ),

            Thief(
                "Even the circumstances we live in are temporary."
            ),

            Narration(
                "He took a breath."
            ),

            Thief(
                "But maybe that doesn't mean they have no value."
            ),

            KaguyaHime(
                "..."
            ),

            Thief(
                "Maybe that's the point."
            ),

            Narration(
                "He looked around."
            ),

            Thief(
                "If everything is temporary, then perhaps the mistake is thinking that I have to hold on to everything forever."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "Maybe happiness isn't about collecting as much as possible."
            ),

            Thief(
                "Maybe it isn't about making sure that nothing ever leaves your hands."
            ),

            Narration(
                "He looked down at the gold."
            ),

            Thief(
                "Maybe it's about appreciating what you have while you have it."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "In the temporary nature of this world..."
            ),

            Narration(
                "He looked toward the village."
            ),

            Thief(
                "...only appreciation for the things that you have can bring happiness."
            ),

            Narration(
                "Another pause."
            ),

            Thief(
                "Only appreciation can give value to even the most temporary of things."
            ),

            Narration(
                "Kaguya-hime watched him carefully."
            ),

            Narration(
                "The thief looked at the gold again."
            ),

            Narration(
                "He had managed to collect enough to sustain himself for some time."
            ),

            Narration(
                "Perhaps more than he had ever had before."
            ),

            Narration(
                "He smiled."
            ),

            ThiefMonologue(
                "At least I didn't leave empty-handed."
            ),

            KaguyaHime(
                "And what will you do with it?"
            ),

            Narration(
                "The thief looked up."
            ),

            KaguyaHime(
                "All that gold."
            ),

            Narration(
                "A pause."
            ),

            KaguyaHime(
                "What do you plan to do with it?"
            ),

            Narration(
                "The thief looked at the gold."
            ),

            Narration(
                "Then toward the village."
            ),

            Narration(
                "Then back at Kaguya-hime."
            )
        };


        ShowDialogue(
            scene,
            ShowFinalChoice
        );
    }



    
    // FINAL CHOICE

    private void ShowFinalChoice()
    {
        ShowChoice(
            "WHAT WILL YOU DO?",
            "TAKE THE GOLD AND LEAVE",
            "RETURN THE GOLD AND TURN OVER A NEW LEAF",
            OnFinalChoice
        );
    }


    private void OnFinalChoice(int choice)
    {
        if (choice == 0)
        {
            TakeGoldEnding();
        }
        else
        {
            ReturnGoldEnding();
        }
    }



    // ENDING 1
    // TAKE THE GOLD AND LEAVE

    private void TakeGoldEnding()
    {
        Debug.Log(
            "FINAL ENDING — TAKE THE GOLD AND LEAVE"
        );


        DialogueLine[] scene =
        {
            Thief(
                "I'll take it."
            ),

            Narration(
                "He looked at the gold."
            ),

            Thief(
                "And I'll leave."
            ),

            KaguyaHime(
                "..."
            ),

            Narration(
                "The thief looked toward the road leading away from Murai."
            ),

            Thief(
                "I understand what you're trying to tell me."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I understand that money disappears."
            ),

            Thief(
                "Power disappears."
            ),

            Thief(
                "Influence disappears."
            ),

            Thief(
                "Fame disappears."
            ),

            Narration(
                "He looked toward the village."
            ),

            Thief(
                "I've seen all of it."
            ),

            Narration(
                "A faint smile appeared."
            ),

            Thief(
                "But that doesn't mean I have to make the same mistakes they did."
            ),

            KaguyaHime(
                "..."
            ),

            Thief(
                "Maybe I can be smarter."
            ),

            Thief(
                "Maybe I can find a way to hold on to what they couldn't."
            ),

            Narration(
                "He looked at the gold."
            ),

            Thief(
                "I know now that power doesn't last."
            ),

            Thief(
                "So perhaps I should learn how to keep it."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I know fame can disappear."
            ),

            Thief(
                "Perhaps I can find a way to make mine last."
            ),

            Thief(
                "I've experienced their lives."
            ),

            Thief(
                "I've seen where they failed."
            ),

            Thief(
                "Maybe I can do better."
            ),

            Narration(
                "He lifted the bag of gold."
            ),

            Thief(
                "If I become rich enough..."
            ),

            Thief(
                "If I become powerful enough..."
            ),

            Thief(
                "If I build enough influence..."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "Maybe I can make sure none of it slips away."
            ),

            Narration(
                "He looked down the road."
            ),

            Thief(
                "There's no reason I can't become better at this."
            ),

            Thief(
                "I've spent my life stealing."
            ),

            Thief(
                "Now I've spent these days living as other people."
            ),

            Thief(
                "I've learned from them."
            ),

            Narration(
                "He smiled."
            ),

            Thief(
                "So why shouldn't I use what I've learned?"
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I'll find another village."
            ),

            Thief(
                "I'll find more money."
            ),

            Thief(
                "I'll become richer."
            ),

            Thief(
                "More powerful."
            ),

            Thief(
                "More influential."
            ),

            Narration(
                "His expression hardened with determination."
            ),

            Thief(
                "And perhaps this time..."
            ),

            Thief(
                "I'll make it last."
            ),

            Narration(
                "Kaguya-hime looked at him for a long moment."
            ),

            Narration(
                "There was no anger in her expression."
            ),

            Narration(
                "Only disappointment."
            ),

            KaguyaHime(
                "Very well."
            ),

            Narration(
                "A pause."
            ),

            KaguyaHime(
                "I suppose you are not one to be moved from your path."
            ),

            Narration(
                "The thief looked at her."
            ),

            KaguyaHime(
                "You have seen what happens when people cling to things that cannot last."
            ),

            KaguyaHime(
                "You have experienced their lives."
            ),

            KaguyaHime(
                "You have seen their victories."
            ),

            KaguyaHime(
                "You have seen their losses."
            ),

            Narration(
                "A pause."
            ),

            KaguyaHime(
                "And yet you choose the same path as before."
            ),

            Narration(
                "The thief said nothing."
            ),

            KaguyaHime(
                "I gave you the opportunity to see the lives of others."
            ),

            KaguyaHime(
                "To experience what you believed you wanted."
            ),

            KaguyaHime(
                "And yet, you have chosen the same path."
            ),

            Narration(
                "The thief's expression hardened slightly."
            ),

            Thief(
                "I know what I want."
            ),

            Narration(
                "Kaguya-hime looked at him for a long moment."
            ),

            KaguyaHime(
                "Then I have no choice."
            ),

            Narration(
                "The air around them changed."
            ),

            Narration(
                "The thief suddenly felt himself becoming lighter."
            ),

            Narration(
                "His feet slowly left the ground."
            ),

            Thief(
                "What—?"
            ),

            Narration(
                "He struggled."
            ),

            Narration(
                "He reached toward the ground."
            ),

            Thief(
                "Wait."
            ),

            Narration(
                "His body continued rising."
            ),

            Thief(
                "Put me down!"
            ),

            Narration(
                "Kaguya-hime remained completely still."
            ),

            Narration(
                "The thief tried to move away."
            ),

            Narration(
                "But an unseen force carried him higher."
            ),

            Narration(
                "Higher."
            ),

            Narration(
                "The village became smaller beneath him."
            ),

            Narration(
                "The trees."
            ),

            Narration(
                "The houses."
            ),

            Narration(
                "The roads."
            ),

            Narration(
                "Everything he had known became distant."
            ),

            Narration(
                "The thief looked toward Kaguya-hime."
            ),

            Narration(
                "For the first time, there was genuine fear in his eyes."
            ),

            Thief(
                "Wait!"
            ),

            Narration(
                "But she did not answer."
            ),

            Narration(
                "He was carried farther into the sky."
            ),

            Narration(
                "Toward the moon."
            ),

            Narration(
                "And then—"
            ),

            Narration(
                "He was gone."
            ),

            Narration(
                "The thief was never seen again."
            )
        };


        ShowDialogue(
            scene,
            EndBadEnding
        );
    }




    // ENDING 2
    // RETURN THE GOLD

    private void ReturnGoldEnding()
    {
        Debug.Log(
            "FINAL ENDING — RETURN THE GOLD"
        );


        DialogueLine[] scene =
        {
            Thief(
                "I don't think I want to keep it."
            ),

            KaguyaHime(
                "..."
            ),

            Thief(
                "I've spent my life taking things from other people."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I thought having more would finally be enough."
            ),

            Narration(
                "He looked at the gold."
            ),

            Thief(
                "But I don't think it ever would have been."
            ),

            Narration(
                "He picked up the bag."
            ),

            Narration(
                "Then held it tightly."
            ),

            Thief(
                "I'll return it."
            ),

            Narration(
                "Kaguya-hime looked at him."
            ),

            Thief(
                "I'll return everything I can."
            ),

            Thief(
                "And I'll turn myself in."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I'll accept whatever punishment comes."
            ),

            Narration(
                "He looked toward the village."
            ),

            Thief(
                "I don't expect to escape the consequences of what I've done."
            ),

            Narration(
                "He took a breath."
            ),

            Thief(
                "But after that..."
            ),

            Thief(
                "I want to start again."
            ),

            Thief(
                "I want to build something for myself."
            ),

            Thief(
                "Something I didn't steal."
            ),

            Narration(
                "A pause."
            ),

            Thief(
                "I want to stand on my own two feet just like Nayameru Shojo."
            ),

            Narration(
                "A moment passed."
            ),

            Thief(
                "Like Nayameru Shoujo."
            ),

            Narration(
                "Kaguya-hime looked at him quietly."
            ),

            Narration(
                "Then she smiled."
            ),

            KaguyaHime(
                "Perhaps you have finally understood."
            ),

            Narration(
                "The thief looked at her."
            ),

            KaguyaHime(
                "You have seen that everything passes."
            ),

            Narration(
                "A pause."
            ),

            KaguyaHime(
                "But you have also understood that this does not make life meaningless."
            ),

            KaguyaHime(
                "You can cherish something without possessing it forever."
            ),

            KaguyaHime(
                "You can value something without trying to make it permanent."
            ),

            Narration(
                "The thief listened."
            ),

            KaguyaHime(
                "And you can begin again."
            ),

            Narration(
                "A pause."
            ),

            KaguyaHime(
                "Perhaps, this time, you will find your footing without taking it from someone else."
            ),

            Narration(
                "She raised her hand."
            ),

            Narration(
                "A soft golden light surrounded the thief."
            ),

            KaguyaHime(
                "This is my blessing."
            ),

            Narration(
                "The light grew brighter."
            ),

            KaguyaHime(
                "May you find your way."
            ),

            Narration(
                "The thief looked at her."
            ),

            Thief(
                "Thank you."
            ),

            Narration(
                "Kaguya-hime slowly disappeared."
            ),

            Narration(
                "The golden light faded."
            ),

            Narration(
                "The thief stood alone at the edge of the village."
            ),

            Narration(
                "He looked down at the gold in his hands."
            ),

            Narration(
                "Then toward Murai."
            ),

            Narration(
                "He took a breath."
            ),

            Narration(
                "And began walking toward the village."
            ),

            Narration(
                "This time, not to steal."
            ),

            Narration(
                "But to return what he had taken."
            ),

            Narration(
                "And to begin again."
            ),

            Narration(
                "The road ahead would not be easy."
            ),

            Narration(
                "But for the first time—"
            ),

            Narration(
                "It was his own."
            ),

            Narration(
                "THE END."
            )
        };


        ShowDialogue(
            scene,
            EndGoodEnding
        );
    }



    // ENDINGS

    private void EndBadEnding()
    {
        Debug.Log(
            "=== FINAL STORY COMPLETE — BAD ENDING ==="
        );

        Debug.Log(
            "The thief was never seen again."
        );

        Debug.Log(
            "FINAL GAME END."
        );


        DisableChoices();
    }


    private void EndGoodEnding()
    {
        Debug.Log(
            "=== FINAL STORY COMPLETE — GOOD ENDING ==="
        );

        Debug.Log(
            "The thief returned to Murai."
        );

        Debug.Log(
            "FINAL GAME END."
        );


        DisableChoices();
    }


    private void DisableChoices()
    {
        if (choiceManager != null)
        {
            choiceManager.HideChoices();
        }
    }



    // TESTING


    [ContextMenu("TEST - Start Final Story")]
    private void TestStartFinalStory()
    {
        StartStory();
    }

}
