using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    LevelManager levelManager;

    int UnlockedSkillCount = 0;
    int ActiveSkillIndex = -1;

  
    public enum SkillType
    {
        LethalForce,
        RapidTrigger,
        AlwaysReady,
        Rush,
        Aegis,
        VitalitySurge,
        LiftOff,
        PulseScan
    }

    public bool UnlockNextSkill()
    {
        if (levelManager.SkillPoints <= 0)
        {
            return false;
        }

        int MaxSkills = System.Enum.GetValues(typeof(SkillType)).Length;

        if (UnlockedSkillCount >= MaxSkills)
        {
            return false;
        }

        levelManager.SkillPoints--;
        UnlockedSkillCount++;

        return true;
    }

    public bool ActiveSkill(SkillType skill)
    {
        int index = (int)skill;

        if (index >= UnlockedSkillCount)
        {
            return false;
        }

        ActiveSkillIndex = index;

        return true;
    }

    public bool IsSkillActive(SkillType skill)
    {
        return ActiveSkillIndex == (int)skill;
    }

    public void UnlockSkill()
    {
        UnlockNextSkill();
    }
}
