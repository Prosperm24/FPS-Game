using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int currentLevel = 0;
    public int currentXP = 0;
    public int XPThreshold = 1000;

    public int SkillPoints = 0;
    private void Update()
    {
        LevelUp();
    }
    public void LevelUp()
    {
        if (currentXP >= XPThreshold)
        {
            SkillPoints++;
            currentLevel++;
            currentXP -= XPThreshold;
            XPThreshold += 500;

        }
    }
}
