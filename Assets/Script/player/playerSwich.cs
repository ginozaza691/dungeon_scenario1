using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerSwich : MonoBehaviour
{
    public allplayer allplayer;
    public List<Transform> partyMembers;
    public Transform CurrentLeader => partyMembers[leaderIndex];
    public int leaderIndex;
    public Transform Target;
    public Cinemachine.CinemachineVirtualCamera Target1;
    public GameObject player;
    public GameObject player1;
    public GameObject player2;
    public GameObject player3;
    public PlayerMovement playerMovement;
    public PlayerMovement playerMovement1;
    public PlayerMovement playerMovement2;
    public PlayerMovement playerMovement3;
    public PlayerStatus playerStatus;
    public PlayerStatus playerStatus1;
    public PlayerStatus playerStatus2;
    public PlayerStatus playerStatus3;
    public Transform playerTranform,playerTranform1,playerTranform2,playerTranform3;
    public EnemyFollowPlayer enemyFollowPlayer;
    BoxCollider2D playercollider;
    BoxCollider2D playercollider1;
    BoxCollider2D playercollider2;
    BoxCollider2D playercollider3;
    EnemyFollowPlayer playerBot;
    EnemyFollowPlayer playerBot1;
    EnemyFollowPlayer playerBot2;
    EnemyFollowPlayer playerBot3;

    public bool playerActive = true;
    public bool player1Active = false;
    public bool player2Active = false;
    public bool player3Active = false;

void Start() {
    
    player = GameObject.Find("player");
    player1 = GameObject.Find("player1");
    player2 = GameObject.Find("player2");
    player3 = GameObject.Find("player3");
    playerMovement = player.GetComponent<PlayerMovement>();
    playerMovement1 = player1.GetComponent<PlayerMovement>();
    playerMovement2 = player2.GetComponent<PlayerMovement>();
    playerMovement3 = player3.GetComponent<PlayerMovement>();
    playerStatus = player.GetComponent<PlayerStatus>();
    playerStatus1 = player1.GetComponent<PlayerStatus>();
    playerStatus2 = player2.GetComponent<PlayerStatus>();  
    playerStatus3 = player3.GetComponent<PlayerStatus>();
    playerTranform = player.GetComponent<Transform>();
    playerTranform1 = player1.GetComponent<Transform>();
    playerTranform2 = player2.GetComponent<Transform>();
    playerTranform3 = player3.GetComponent<Transform>();
    playercollider = player.GetComponent<BoxCollider2D>();
    playercollider1 = player1.GetComponent<BoxCollider2D>();
    playercollider2 = player2.GetComponent<BoxCollider2D>();
    playercollider3 = player3.GetComponent<BoxCollider2D>();
    playerBot = player.GetComponent<EnemyFollowPlayer>();
    playerBot1 = player1.GetComponent<EnemyFollowPlayer>();
    playerBot2 = player2.GetComponent<EnemyFollowPlayer>();
    playerBot3 = player3.GetComponent<EnemyFollowPlayer>();
            playerMovement.enabled = true;
            playerMovement1.enabled = false;
            playerMovement2.enabled = false;
            playerMovement3.enabled = false;
            player.tag = "Player";
            player1.tag = "notTarget";
            player2.tag = "notTarget";
            player3.tag = "notTarget";
            player.layer = 9;
            player1.layer = 8;
            player2.layer = 8;
            player3.layer = 8;
            Target = playerTranform.transform;
            Target1.Follow = Target;
            SetLeader(CurrentLeader); 
            
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playerSwicth();
            SwitchLeader(0);
            allplayer.UpdateEquipmentStatus();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            player1Swicth();
            SwitchLeader(1);
            allplayer.UpdateEquipmentStatus();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            player2Swicth();
            SwitchLeader(2);
            allplayer.UpdateEquipmentStatus();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            player3Swicth();
            SwitchLeader(3);
            allplayer.UpdateEquipmentStatus();
        }
    }
    public void playerSwicth()
    {

        if (playerActive == false)
        {
            playerMovement.enabled = true;
            playerMovement1.enabled = false;
            playerMovement2.enabled = false;
            playerMovement3.enabled = false;

            playerActive = true;
            player1Active = false;
            player2Active = false;
            player3Active = false;
            
            player.tag = "Player";
            player1.tag = "notTarget";
            player2.tag = "notTarget";
            player3.tag = "notTarget";
            
            player.layer = 9;
            player1.layer = 8;
            player2.layer = 8;
            player3.layer = 8;
            
            Target = playerTranform.transform;
            Target1.Follow = Target;
            
        }
    }
    public void player1Swicth()
    {
        if (player1Active == false)
        {

            playerMovement.enabled = false;
            playerMovement1.enabled = true;
            playerMovement2.enabled = false;
            playerMovement3.enabled = false;

            playerActive = false;
            player1Active = true;
            player2Active = false;
            player3Active = false;

            player1.tag = "Player";
            player.tag = "notTarget";
            player2.tag = "notTarget";
            player3.tag = "notTarget";

            player.layer = 8;
            player1.layer = 9;
            player2.layer = 8;
            player3.layer = 8;

Target = playerTranform1.transform;
            Target1.Follow = Target;
            
        }
    }
    public void player2Swicth()
    {
        if (player2Active == false)
        {
            
            playerMovement.enabled = false;
            playerMovement1.enabled = false;
            playerMovement2.enabled = true;
            playerMovement3.enabled = false;

            playerActive = false;
            player1Active = false;
            player2Active = true;
            player3Active = false;

            player2.tag = "Player";
            player.tag = "notTarget";
            player1.tag = "notTarget";
            player3.tag = "notTarget";

            player.layer = 8;
            player1.layer = 8;
            player2.layer = 9;
            player3.layer = 8;

            Target = playerTranform2.transform;
            Target1.Follow = Target;
            
    }
    }
    public void player3Swicth()
    {
        if (player3Active == false)
        {

            playerMovement.enabled = false;
            playerMovement1.enabled = false;
            playerMovement2.enabled = false;
            playerMovement3.enabled = true;

            playerActive = false;
            player1Active = false;
            player2Active = false;
            player3Active = true;

            player3.tag = "Player";
            player.tag = "notTarget";
            player2.tag = "notTarget";
            player1.tag = "notTarget";

            player.layer = 8;
            player1.layer = 8;
            player2.layer = 8;
            player3.layer = 9;

            Target = playerTranform3.transform;
            Target1.Follow = Target;
            
        }
    }    
 public void SwitchLeader(int newIndex)
    {
        if (newIndex < 0 || newIndex >= partyMembers.Count)
            return;

        leaderIndex = newIndex;
        SetLeader(CurrentLeader);
    }
        void SetLeader(Transform newLeader)
    {
        // delet all old history 
        foreach (var m in partyMembers)
        {
            var h = m.GetComponent<LeaderPositionHistory>();
            if (h != null)
                Destroy(h);

            // deactive autoplay
            var auto = m.GetComponent<playerAutoplay>();
            if (auto != null)
                auto.isLeader = false;
        }

        // add history to new leader 
        newLeader.gameObject.AddComponent<LeaderPositionHistory>();

        // active manual control 
        var leaderAuto = newLeader.GetComponent<playerAutoplay>();
        if (leaderAuto != null)
            leaderAuto.isLeader = true;
    }
}
