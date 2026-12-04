using UnityEngine;

public static class ProgressTracker{
    public static bool[] levelCheck = new bool[2];
    public static bool hasFlashlight;
    public static bool hasWeaponUpgrade;

    public static void ResetAll(){
        levelCheck = new bool[2];
        hasFlashlight = false;
        hasWeaponUpgrade = false;
    }
}