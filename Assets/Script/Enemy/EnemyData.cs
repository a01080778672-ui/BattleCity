using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "SO/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int enemyID;
    public Sprite avatarImage;
    public Sprite avatarImageInBattle;
}
