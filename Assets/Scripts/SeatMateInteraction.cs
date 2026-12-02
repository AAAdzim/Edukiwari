using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SeatMateInteraction : MonoBehaviour
{
    [Header("Data")]
    public ChatClass[] chats;

    [Header("Basic Settings")]
    public int interactionPoints = 20;

    [Header("Audio Settings")]
    public AudioSource happySound;
    public AudioSource disturbedSound;

    public void TriggerChat(int chatIndex)
    {
        if (chatIndex >= 0 && chatIndex < chats.Length)
        {
            SeatMateStatus.Instance.interactPanel.SetActive(false);
            SeatMateStatus.Instance.interactionButton.SetActive(true);
            if (chats[chatIndex].chatType == ChatClass.ChatType.Good)
            {
                InteractionChecker(true, interactionPoints);
            }
            else if (chats[chatIndex].chatType == ChatClass.ChatType.Bad)
            {
                InteractionChecker(false, interactionPoints);
            }
        }
    }

    public void InteractionChecker(bool isGood, int points)
    {
        if (PlayerStatus.Instance.isHolding == true)
        {
            int holdTalk = points + 30;
            ScoreManager.Instance.TriggerDont(4);
            SeatMateStatus.Instance.BadMood(holdTalk);
            disturbedSound.Play();
            
        }else if (SeatMateStatus.Instance.seatMateDo == SeatMateStatus.SeatMateDo.Eating || PlayerStatus.Instance.currentPhaseEnum == PlayerStatus.EatingPhase.Chewing)
        {
            int eatTalk = points + 30;
            ScoreManager.Instance.TriggerDont(2);
            SeatMateStatus.Instance.BadMood(eatTalk);
            disturbedSound.Play();

        }else if (SeatMateStatus.Instance.seatMateDo == SeatMateStatus.SeatMateDo.Idle)
        {
            if (isGood)
            {
                SeatMateStatus.Instance.GoodMood(points);
                happySound.Play();
            }
            else if (!isGood)
            {
                SeatMateStatus.Instance.BadMood(points);
                disturbedSound.Play();
            }
        }
    }

    
}
