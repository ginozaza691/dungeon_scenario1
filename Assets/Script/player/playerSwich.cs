using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerSwich : MonoBehaviour
{
    public EquipedSlot equipedSlotWeapon,equipedSlotArmor;
    public allplayer allplayer;
    [SerializeField] public CameraFollow cameraFollow;
    public PlayerMovement player;
    public PlayerMovement player1;
    public PlayerMovement player2;
    public PlayerMovement player3;
    public PlayerStatus playerStatus;
    public PlayerStatus playerStatus1;
    public PlayerStatus playerStatus2;
    public PlayerStatus playerStatus3;
    public Transform playerTranform,playerTranform1,playerTranform2,playerTranform3;
    public EnemyFollowPlayer enemyFollowPlayer;

    public bool playerActive = true;
    public bool player1Active = false;
    public bool player2Active = false;
    public bool player3Active = false;

    void Start()
    {
    player = GameObject.Find("player").GetComponent<PlayerMovement>();
    player1 = GameObject.Find("player1").GetComponent<PlayerMovement>();
    player2 = GameObject.Find("player2").GetComponent<PlayerMovement>();
    player3 = GameObject.Find("player3").GetComponent<PlayerMovement>();
    playerStatus = GameObject.Find("player").GetComponent<PlayerStatus>();
    playerStatus1 = GameObject.Find("player1").GetComponent<PlayerStatus>();
    playerStatus2 = GameObject.Find("player2").GetComponent<PlayerStatus>();
    playerStatus3 = GameObject.Find("player3").GetComponent<PlayerStatus>();
    playerTranform = GameObject.Find("player").GetComponent<Transform>();
    playerTranform1 = GameObject.Find("player1").GetComponent<Transform>();
    playerTranform2 = GameObject.Find("player2").GetComponent<Transform>();
    playerTranform3 = GameObject.Find("player3").GetComponent<Transform>();


            player.enabled = true;
            player1.enabled = false;
            player2.enabled = false;
            player3.enabled = false;

            enemyFollowPlayer.target = playerTranform;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playerSwicth();
            allplayer.UpdateEquipmentStatus();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            player1Swicth();
            allplayer.UpdateEquipmentStatus();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            player2Swicth();
            allplayer.UpdateEquipmentStatus();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            player3Swicth();
            allplayer.UpdateEquipmentStatus();
        }
    }
    public void playerSwicth()
    {
        string weaponname = playerStatus.weaponitemname;
        string armorname = playerStatus.armoritemname;
        if (playerActive == false)
        {
            player.enabled = true;
            player1.enabled = false;
            player2.enabled = false;
            player3.enabled = false;

            playerActive = true;
            player1Active = false;
            player2Active = false;
            player3Active = false;

            enemyFollowPlayer.target = playerTranform;

            equipedSlotArmor.clearEquipedSlot();
            equipedSlotWeapon.clearEquipedSlot();
            equipedSlotWeapon.equipGear(playerStatus.weaponitemSprite,playerStatus.weaponitemname,playerStatus.weaponitemDescription,playerStatus.weaponitemtype);
            equipedSlotArmor.equipGear(playerStatus.armoritemSprite,playerStatus.armoritemname,playerStatus.armoritemDescription,playerStatus.armoritemtype);
        }
    }
    public void player1Swicth()
    {
        if (player1Active == false)
        {
                    string weaponname = playerStatus.weaponitemname;
        string armorname = playerStatus.armoritemname;
            player.enabled = false;
            player1.enabled = true;
            player2.enabled = false;
            player3.enabled = false;

            playerActive = false;
            player1Active = true;
            player2Active = false;
            player3Active = false;

            enemyFollowPlayer.target = playerTranform1;

            equipedSlotArmor.clearEquipedSlot();
            equipedSlotWeapon.clearEquipedSlot();
            equipedSlotWeapon.equipGear(playerStatus1.weaponitemSprite,playerStatus1.weaponitemname,playerStatus1.weaponitemDescription,playerStatus1.weaponitemtype);
            equipedSlotArmor.equipGear(playerStatus1.armoritemSprite,playerStatus1.armoritemname,playerStatus1.armoritemDescription,playerStatus1.armoritemtype);
        }
    }
    public void player2Swicth()
    {
        if (player2Active == false)
        {
                    string weaponname = playerStatus.weaponitemname;
        string armorname = playerStatus.armoritemname;
            player.enabled = false;
            player1.enabled = false;
            player2.enabled = true;
            player3.enabled = false;

            playerActive = false;
            player1Active = false;
            player2Active = true;
            player3Active = false;

            enemyFollowPlayer.target = playerTranform2;

            equipedSlotArmor.clearEquipedSlot();
            equipedSlotWeapon.clearEquipedSlot();
            equipedSlotWeapon.equipGear(playerStatus2.weaponitemSprite,playerStatus2.weaponitemname,playerStatus2.weaponitemDescription,playerStatus2.weaponitemtype);
            equipedSlotArmor.equipGear(playerStatus2.armoritemSprite,playerStatus2.armoritemname,playerStatus2.armoritemDescription,playerStatus2.armoritemtype);
    }
    }
    public void player3Swicth()
    {
        if (player3Active == false)
        {
                    string weaponname = playerStatus.weaponitemname;
        string armorname = playerStatus.armoritemname;
            player.enabled = false;
            player1.enabled = false;
            player2.enabled = false;
            player3.enabled = true;

            playerActive = false;
            player1Active = false;
            player2Active = false;
            player3Active = true;

            enemyFollowPlayer.target = playerTranform3;

            equipedSlotArmor.clearEquipedSlot();
            equipedSlotWeapon.clearEquipedSlot();
           equipedSlotWeapon.equipGear(playerStatus3.weaponitemSprite,playerStatus3.weaponitemname,playerStatus3.weaponitemDescription,playerStatus3.weaponitemtype);
            equipedSlotArmor.equipGear(playerStatus3.armoritemSprite,playerStatus3.armoritemname,playerStatus3.armoritemDescription,playerStatus3.armoritemtype);
        }
    }
}
