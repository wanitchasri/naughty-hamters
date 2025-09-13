using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using TMPro;

namespace NaughtyHamster
{
    /// <summary>
    /// Networked player class implementing movement control and shooting.
    /// Contains both server and client logic in an authoritative approach.
    /// </summary> 
    public class Player : MonoBehaviourPunCallbacks, IPunObservable
    {
        /* ----------------------------------- */
        /* VALUE COMPONENTS */
        /* ----------------------------------- */

        /// <summary>
        /// Maximum calorie value at game start.
        /// </summary>
        public int maxCalorie = 50;

        /// <summary>
        /// Initial player's role (0=seeker, 1=guard)
        /// </summary>
        public int initialRole = 0;

        /// <summary>
        /// Current turret rotation
        /// </summary>
        [HideInInspector]
        public short turretRotation;

        ///// <summary>
        ///// Delay between shots.
        ///// </summary>
        //public float fireRate = 0.75f;

        ///// <summary>
        ///// Movement speed in all directions.
        ///// </summary>
        //public float moveSpeed = 8f;

        /* ----------------------------------- */
        /* UI COMPONENTS */
        /* ----------------------------------- */

        /// <summary>
        /// UI Text displaying the player name.
        /// </summary>
        public Text label;

        /// <summary>
        /// UI Slider visualizing calorie value.
        /// </summary>
        public Slider calorieSlider;

        /// <summary>
        /// UI Object indicating player's role
        /// </summary>
        public GameObject roleIndicator;

        /// <summary>
        /// UI Slider visualizing shield value.
        /// </summary>
        public Slider shieldSlider;

        /// <summary>
        /// Clip to play when a shot has been fired.
        /// </summary>
        public AudioClip shotClip;

        /// <summary>
        /// Clip to play on player death.
        /// </summary>
        public AudioClip explosionClip;

        /// <summary>
        /// Object to spawn on shooting.
        /// </summary>
        public GameObject shotFX;

        /// <summary>
        /// Object to spawn on player death.
        /// </summary>
        public GameObject explosionFX;

        /// <summary>
        /// Turret to rotate with look direction.
        /// </summary>
        public Transform turret;

        /// <summary>
        /// MeshRenderers that should be highlighted in team color.
        /// </summary>
        public SkinnedMeshRenderer[] renderers;

        /// <summary>
        /// Reference to the camera following component.
        /// </summary>
        [HideInInspector]
        public FollowTarget camFollow;

        //reference to this rigidbody
        #pragma warning disable 0649
        private Rigidbody rb;
#pragma warning restore 0649

        [HideInInspector] [SerializeField]
        Animator animator;

        ///// <summary>
        ///// Position to spawn new bullets at.
        ///// </summary>
        //public Transform shotPos;

        ///// <summary>
        ///// Array of available bullets for shooting.
        ///// </summary>
        //public GameObject[] bullets;

        ///// <summary>
        ///// Last player gameobject that killed this one.
        ///// </summary>
        //[HideInInspector]
        //public GameObject killedBy;

        ////timestamp when next shot should happen
        //private float nextFire;

        //initialize server values for this player
        void Awake()
        {
            //only let the master do initialization
            if(!PhotonNetwork.IsMasterClient)
                return;
            
            //set players current health value after joining
            GetView().SetCalorie(maxCalorie);
            GetView().SetRole(initialRole);
        }


        /// <summary>
        /// Initialize synced values on every client.
        /// Initialize camera and input for this local client.
        /// </summary>
        void Start()
        {           
			//get corresponding team and colorize renderers in team color
            Team team = GameManager.GetInstance().teams[GetView().GetTeam()];
            for(int i = 0; i < renderers.Length; i++)
                renderers[i].material = team.material;

            animator = this.gameObject.GetComponent<Animator>();
            animator.Play("Base Layer.Bye", 0);

            //set name in label
            label.text = GetView().GetName();

            //call hooks manually to update
            OnCalorieChange(GetView().GetCalorie());

            //called only for this client 
            if (!photonView.IsMine)
                return;

			//set a global reference to the local player
            GameManager.GetInstance().localPlayer = this;

			//get components and set camera target
            rb = GetComponent<Rigidbody>();
            camFollow = Camera.main.GetComponent<FollowTarget>();
            camFollow.target = turret;



			//initialize input controls for mobile devices
			//[0]=left joystick for movement, [1]=right joystick for shooting
            //#if !UNITY_STANDALONE && !UNITY_WEBGL
            //GameManager.GetInstance().ui.controls[0].onDrag += Move;
            //GameManager.GetInstance().ui.controls[0].onDragEnd += MoveEnd;

            //GameManager.GetInstance().ui.controls[1].onDragBegin += ShootBegin;
            //GameManager.GetInstance().ui.controls[1].onDrag += RotateTurret;
            //GameManager.GetInstance().ui.controls[1].onDrag += Shoot;
            //#endif
        }

        /// <summary>
        /// This method gets called whenever player properties have been changed on the network.
        /// </summary>
        public override void OnPlayerPropertiesUpdate(Photon.Realtime.Player player, ExitGames.Client.Photon.Hashtable playerAndUpdatedProps)
        {
            //only react on property changes for this player
            if(player != photonView.Owner)
                return;

            //update values that could change any time for visualization to stay up to date
            OnCalorieChange(player.GetCalorie());
            OnRoleChange(player.GetRole());
        }

        
        //this method gets called multiple times per second, at least 10 times or more
        void IPunObservable.OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {        
            if (stream.IsWriting)
            {             
                //here we send the turret rotation angle to other clients
                stream.SendNext(turretRotation);
            }
            else
            {   
                //here we receive the turret rotation angle from others and apply it
                this.turretRotation = (short)stream.ReceiveNext();
                OnTurretRotation();
            }
        }

        //continously check for input on desktop platforms
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        void FixedUpdate()
		{
			//skip further calls for remote clients    
            if (!photonView.IsMine)
            {
                //keep turret rotation updated for all clients
                OnTurretRotation();
                return;
            }

            //movement variables
            //Vector2 moveDir;
            Vector2 turnDir;

            ////reset moving input when no arrow keys are pressed down
            //if (Input.GetAxisRaw("Horizontal") == 0 && Input.GetAxisRaw("Vertical") == 0)
            //{
            //    moveDir.x = 0;
            //    moveDir.y = 0;
            //}
            //else
            //{
            //    //read out moving directions and calculate force
            //    moveDir.x = Input.GetAxis("Horizontal");
            //    moveDir.y = Input.GetAxis("Vertical");
            //    Move(moveDir);
            //}

            //cast a ray on a plane at the mouse position for detecting where to shoot 
            //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.up, Vector3.up);
            //float distance = 0f;
            Vector3 hitPos = Vector3.zero;
            //the hit position determines the mouse position in the scene
            //if (plane.Raycast(ray, out distance))
            //{
            //    hitPos = ray.GetPoint(distance) - transform.position;
            //}

            //we've converted the mouse position to a direction
            turnDir = new Vector2(hitPos.x, hitPos.z);

            //rotate turret to look at the mouse direction
            RotateTurret(new Vector2(hitPos.x, hitPos.z));

            //shoot bullet on left mouse click
            //if (Input.GetButton("Fire1"))
            //    Shoot();

            ////replicate input to mobile controls for illustration purposes
            //#if UNITY_EDITOR
            //	GameManager.GetInstance().ui.controls[0].position = moveDir;
            //	GameManager.GetInstance().ui.controls[1].position = turnDir;
            //#endif
        }
        #endif
            
      

        /// <summary>
        /// Helper method for getting the current object owner.
        /// </summary>
        public PhotonView GetView()
        {
            return this.photonView;
        }


        /* ----------------------------------- */
        /* MOUSE ROTATION */
        /* ----------------------------------- */

        //rotates turret to the direction passed in
        void RotateTurret(Vector2 direction = default(Vector2))
        {
            //don't rotate without values
            if (direction == Vector2.zero)
                return;

            //get rotation value as angle out of the direction we received
            turretRotation = (short)Quaternion.LookRotation(new Vector3(direction.x, 0, direction.y)).eulerAngles.y;
            OnTurretRotation();
        }


        //hook for updating turret rotation locally
        void OnTurretRotation()
        {
            //we don't need to check for local ownership when setting the turretRotation,
            //because OnPhotonSerializeView PhotonStream.isWriting == true only applies to the owner
            turret.rotation = Quaternion.Euler(0, turretRotation, 0);
        }

        /* ----------------------------------- */
        /* ON VALUE CHANGES */
        /* ----------------------------------- */

        //hook for updating calorie locally
        //(the actual value updates via player properties)
        protected void OnCalorieChange(int value)
        {
            calorieSlider.value = (float)value / maxCalorie;
        }

        //hook for updating role locally
        //(the actual value updates via player properties)
        protected void OnRoleChange(int value)
        {
            // seeker=0, guard=1
            if (value == 0)
            {
                roleIndicator.SetActive(false);
                this.gameObject.GetComponent<Animator>().Play("Base Layer.Walk", 0);
            } else if (value == 1)
            {
                roleIndicator.SetActive(true);
                this.gameObject.GetComponent<Animator>().Play("Base Layer.Idle_A", 0);
            }
        }

        //hook for updating shield locally
        //(the actual value updates via player properties)
        protected void OnShieldChange(int value)
        {
            shieldSlider.value = value;
        }

        /* ----------------------------------- */
        /* GAMEOVER */
        /* ----------------------------------- */

        //called on all clients on game end providing the winning team
        [PunRPC]
        protected void RpcGameOver(byte teamIndex)
        {
            //display game over window
            GameManager.GetInstance().DisplayGameOver(teamIndex);
        }

        public void ResetPosition()
        {
            //start following the local player again
            camFollow.target = turret;
            camFollow.HideMask(false);

            //get team area and reposition it there
            transform.position = GameManager.GetInstance().GetSpawnPosition(GetView().GetTeam());

            //reset forces modified by input
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.rotation = Quaternion.identity;

        }

    }
}