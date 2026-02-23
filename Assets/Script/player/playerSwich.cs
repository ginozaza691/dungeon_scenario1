using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Stateplayer
{
    Idle,
    moving,
    attacking
}

public class playerSwich : MonoBehaviour
{
    public allplayer allplayer;
    public List<GameObject> partyMembers;
    public Transform CurrentLeader => partyMembers[leaderIndex].transform;
    public int leaderIndex;
    public Transform cameraTarget;
    public Cinemachine.CinemachineVirtualCamera Target1;
    public GameObject player;
    public GameObject player1;
    public GameObject player2;
    public GameObject player3;
    public PlayerMovement playerMovement;
    public PlayerMovement playerMovement1;
    public PlayerMovement playerMovement2;
    public PlayerMovement playerMovement3;
    public playerAttack playerAttack, playerAttack1, playerAttack2, playerAttack3;
    public Transform playerTranform,playerTranform1,playerTranform2,playerTranform3;
    public playerAutoplay autoplay,autoplay1,autoplay2,autoplay3;
    public EnemyFollowPlayer enemyFollowPlayer;
    private Stateplayer state;

    public bool playerActive = true;
    public bool player1Active = false;
    public bool player2Active = false;
    public bool player3Active = false;

void Start() {
    player = partyMembers[0];
    player1 = partyMembers[1];
    player2 = partyMembers[2];
    player3 = partyMembers[3];
    playerMovement = player.GetComponent<PlayerMovement>();
    playerMovement1 = player1.GetComponent<PlayerMovement>();
    playerMovement2 = player2.GetComponent<PlayerMovement>();
    playerMovement3 = player3.GetComponent<PlayerMovement>();
    playerAttack = player.GetComponent<playerAttack>();
    playerAttack1 = player1.GetComponent<playerAttack>();
    playerAttack2 = player2.GetComponent<playerAttack>();
    playerAttack3 = player3.GetComponent<playerAttack>();
    playerTranform = player.GetComponent<Transform>();
    playerTranform1 = player1.GetComponent<Transform>();
    playerTranform2 = player2.GetComponent<Transform>();
    playerTranform3 = player3.GetComponent<Transform>();
    autoplay = player.GetComponent<playerAutoplay>();
    autoplay1 = player1.GetComponent<playerAutoplay>();
    autoplay2 = player2.GetComponent<playerAutoplay>();
    autoplay3 = player3.GetComponent<playerAutoplay>();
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
            cameraTarget = playerTranform.transform;
            Target1.Follow = cameraTarget;
            SetLeader(CurrentLeader); 
            
    }
    void Update()
    {switch (state)
    {   default:
        case (Stateplayer.Idle):

        break;
        
    }
keboradcheck();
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

            autoplay.enabled = false;
            autoplay1.enabled = true;
            autoplay2.enabled = true;
            autoplay3.enabled = true;
            
            cameraTarget = playerTranform.transform;
            Target1.Follow = cameraTarget;
            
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

            autoplay.enabled = true;
            autoplay1.enabled = false;
            autoplay2.enabled = true;
            autoplay3.enabled = true;

cameraTarget = playerTranform1.transform;
            Target1.Follow = cameraTarget;
            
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

            autoplay.enabled = true;
            autoplay1.enabled = true;
            autoplay2.enabled = false;
            autoplay3.enabled = true;

            cameraTarget = playerTranform2.transform;
            Target1.Follow = cameraTarget;
            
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

            autoplay.enabled = true;
            autoplay1.enabled = true;
            autoplay2.enabled = true;
            autoplay3.enabled = false;

            cameraTarget = playerTranform3.transform;
            Target1.Follow = cameraTarget;
            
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
    private void keboradcheck()
    {
               if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playerSwicth();
            SwitchLeader(0);
        
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            player1Swicth();
            SwitchLeader(1);
            
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            player2Swicth();
            SwitchLeader(2);
            
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            player3Swicth();
            SwitchLeader(3);
            
        }
    }
}
