using System.Collections.Generic;
using UnityEngine;

public enum NotificationTrigger
{
    GroupFOMO,          // Grupuri
    SocialValidation,   // Like-uri / Reacții
    NewsDrama,          // Stiri / Noutați
    NewContent,         // Clipuri noi
    ShoppingDeals,      // Reduceri / Oferte
    DirectMessages      // Mesaje private
}

[CreateAssetMenu(fileName = "UserProfileData", menuName = "AbyssVR/User Profile Data")]
public class UserProfileData : ScriptableObject
{
    [Header("Continut preferat (Feed)")]
    public List<string> likedTags = new List<string>();
    public List<string> humorStyles = new List<string>();

    [Header("Continut de evitat (Filtru negativ)")]
    public List<string> dislikedTags = new List<string>();

    [Header("Declansatori notificari")]
    public List<NotificationTrigger> notificationTriggers = new List<NotificationTrigger>();

    [Header("Timp zilnic pe telefon (1 = Sub 1h, 4 = Peste 5h)")]
    [Range(1, 4)]
    public int dailyUsageLevel = 2;

    [Header("Stare")]
    public bool isCompleted = false;

    public void ResetProfile()
    {
        likedTags.Clear();
        humorStyles.Clear();
        dislikedTags.Clear();
        notificationTriggers.Clear();
        dailyUsageLevel = 2;
        isCompleted = false;
    }

    public void AddLikedTag(string tag)
    {
        if (!string.IsNullOrEmpty(tag) && !likedTags.Contains(tag))
            likedTags.Add(tag);
    }

    public void AddHumorStyle(string style)
    {
        if (!string.IsNullOrEmpty(style) && !humorStyles.Contains(style))
            humorStyles.Add(style);
    }

    public void AddDislikedTag(string tag)
    {
        if (!string.IsNullOrEmpty(tag) && !dislikedTags.Contains(tag))
            dislikedTags.Add(tag);
    }

    public void AddTrigger(NotificationTrigger trigger)
    {
        if (!notificationTriggers.Contains(trigger))
            notificationTriggers.Add(trigger);
    }
}