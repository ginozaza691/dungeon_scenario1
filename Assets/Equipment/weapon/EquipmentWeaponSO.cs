using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu]
public class EquipmentWeaponSO : ScriptableObject
{
    
     public string itemname;
    public int damge,defence;
    public Itemtype itemtype;
            string weaponname1;
        string weaponname2;
        string weaponname3;
        string weaponname4;

public void EquipItem()
    {
        playerSwich playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
        allplayer allplayer = GameObject.Find("statusManager").GetComponent<allplayer>();
        PlayerStatus player1Stat = GameObject.Find("player").GetComponent<PlayerStatus>();
        PlayerStatus player2Stat = GameObject.Find("player1").GetComponent<PlayerStatus>();
        PlayerStatus player3Stat = GameObject.Find("player2").GetComponent<PlayerStatus>();
        PlayerStatus player4Stat = GameObject.Find("player3").GetComponent<PlayerStatus>();



        if (playerSwich.playerActive == true)
        {
            if(player1Stat.weaponitemname != weaponname1)
            {
                player1Stat.damge += this.damge;
                player1Stat.defence += this.defence;  
                allplayer.UpdateEquipmentStatus();
                weaponname1 = player1Stat.weaponitemname;
            }
        }
        else if (playerSwich.player1Active == true && player1Stat.weaponslotInUse != true)
        {
            if(player2Stat.weaponitemname != weaponname2)
            {
                player2Stat.damge += this.damge;
                player2Stat.defence += this.defence;
                allplayer.UpdateEquipmentStatus(); 
                weaponname2 = player2Stat.weaponitemname;
            } 
        }
        else if (playerSwich.player2Active == true && player1Stat.weaponslotInUse != true)
        {
            if(player3Stat.weaponitemname != weaponname3)
            {
                player3Stat.damge += this.damge;
                player3Stat.defence += this.defence;
                allplayer.UpdateEquipmentStatus(); 
                weaponname3 = player3Stat.weaponitemname; 
            }
        }
        else if (playerSwich.player3Active == true && player1Stat.weaponslotInUse != true)
        {
            if(player4Stat.weaponitemname != weaponname4)
            {
                player4Stat.damge += this.damge;
                player4Stat.defence += this.defence;
                allplayer.UpdateEquipmentStatus();  
                weaponname4 = player4Stat.weaponitemname;
            }
        }
    }
public void unEquipItem()
    {
                playerSwich playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
        allplayer allplayer = GameObject.Find("statusManager").GetComponent<allplayer>();
        PlayerStatus player1Stat = GameObject.Find("player").GetComponent<PlayerStatus>();
        PlayerStatus player2Stat = GameObject.Find("player1").GetComponent<PlayerStatus>();
        PlayerStatus player3Stat = GameObject.Find("player2").GetComponent<PlayerStatus>();
        PlayerStatus player4Stat = GameObject.Find("player3").GetComponent<PlayerStatus>();
        if (playerSwich.playerActive == true)
        {
            player1Stat.damge -= this.damge;
            player1Stat.defence -= this.defence;  
            allplayer.UpdateEquipmentStatus();
        }
        else if (playerSwich.player1Active == true)
        {
            player2Stat.damge -= this.damge;
            player2Stat.defence -= this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
        else if (playerSwich.player2Active == true)
        {
            player3Stat.damge -= this.damge;
            player3Stat.defence -= this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
        else if (playerSwich.player3Active == true)
        {
            player4Stat.damge -= this.damge;
            player4Stat.defence -= this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
    }    
}

