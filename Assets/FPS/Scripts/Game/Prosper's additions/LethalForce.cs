using UnityEngine;
using static SkillManager;


public class LethalForce : MonoBehaviour
{
    public SkillManager skillManager; 
    private void Update()
    {
        IncreaseDamage();
    }
    public void IncreaseDamage()
    {
        if (skillManager.IsSkillActive(SkillType.LethalForce))
        {
            Debug.Log("Lethal Force is active");
        }
    }

    
}
