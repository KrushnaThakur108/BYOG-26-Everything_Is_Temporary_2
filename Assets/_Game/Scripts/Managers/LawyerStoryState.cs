using System;

[Serializable]
public class LawyerStoryState
{
    // Scene 3
    public bool investigatedSumi;

    // Scene 4
    public bool detailedQuestioning;

    // Scene 5 — Bank
    public bool wentToBank;
    public bool filledBankForm;
    public bool waitedForBank;
    public bool gotChiefSignature;
    public bool bankRouteComplete;

    // Scene 6 — Road Gold
    public bool foundRoadGold;
    public bool roadGoldDeposited;

    // Scene 7 — Court
    public bool caseWon;

    public void Reset()
    {
        investigatedSumi = false;
        detailedQuestioning = false;

        wentToBank = false;
        filledBankForm = false;
        waitedForBank = false;
        gotChiefSignature = false;
        bankRouteComplete = false;

        foundRoadGold = false;
        roadGoldDeposited = false;

        caseWon = false;
    }
}
