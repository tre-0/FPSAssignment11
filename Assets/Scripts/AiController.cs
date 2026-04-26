using UnityEngine;

using UnityEngine.AI;



public class AiController : MonoBehaviour

{

    public enum State { Wander, Pursue, Attack, Recovery }
    //Enum states create a custom list of modes for the AI to switch between.
    //Tells unity that an enemy can only be any of these modes.

    public State currentState = State.Wander;
    
    public float wanderRange = 10f;

    public float playerSightRange = 15f;

    public float playerAttackRange = 3f;

    public float recoveryTime = 2f;
    public float lungeForce = 10f;

    //ALL YOUR VARIABLES NEEDED TO CONFIGURE EVERYTHING

    private NavMeshAgent agent;
    //THe GPS component, handles walking and pathfinding.

    private Rigidbody rb;
    //Physics component, Used for the lunge because our NavMeshAgent is not good
    //at jumping whatsoever.

    private Transform player;
    //A reference to the player's position so the AI knows where to look.

    private Vector3 startingLocation;
    //Saves XYZ coordinates of where the enemy spawned, so it does not wander far

    private float currentStateElapsed;
    //Stopwatch that resets to 0 every time the AI switches states.



    void Start()

    {

        agent = GetComponent<NavMeshAgent>();
        //Checking if NavMesh is even there

        rb = GetComponent<Rigidbody>();
        //Checks if GetComponent is Even there

        player = GameObject.FindGameObjectWithTag("Player").transform;
        //Scans the entire game world for any object tagged "player"
        //Keeps cosntant eye on its position (AKA Transform)
        //This is why we need the transform variable to equal the player.

        startingLocation = transform.position;
        //Saves the exact X,Y, And Z Coordinates where Jeff is located.
        //Vital for the Wander state, because AI remembers the point.
        //Without the point, the AI wanders too far off (Not an extreme exmaple, as our navmesh is limited here)

        EnterState(State.Wander);
        //Tells which mode to enter at the start.
        //Kicks the AI into Wander automatically so it actually wanders at the startup.

    }



    void Update()

    {
        currentStateElapsed += Time.deltaTime; 
        //Adds time between frames to the currentStateElapsed.
        //Without this, AI would be in Recovery mode forever.


        switch (currentState)
        //The ACTUAL SWITCH to allow the code to change between Enum States.
        

        {

            case State.Wander: 
            UpdateWander(); 
            break;

            case State.Pursue: 
            UpdatePursue();
            break;

            case State.Attack: 
            UpdateAttack(); 
            break;

            case State.Recovery: 
            UpdateRecovery(); 
            break;

        }
        //The switch case is very important in this aspect.
        //If one case is created, ignore all other codes that do not relate with the specific case
        //Important to make sure only specific code runs depending on which state.
    }

    void UpdateWander()

    {

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)

        {

            // Pick a new random point

            Vector3 randomPoint = startingLocation + Random.insideUnitSphere * wanderRange;
            //Picks random point within bubble of the original origin

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
            {

                agent.ResetPath();

                agent.SetDestination(hit.position);
                

            }
            //Safety check to prevent AI from walkig through objects


        }



        if (CanSeePlayer())
        {
            SwitchState(State.Pursue);

        }
        //For every fram it is wandering, it checks to see if the distance between itself and the player.

    }



    void UpdatePursue()

    {

        agent.SetDestination(player.position);
        //For every frame, it updates the NavMesh to the player's moving feet



        float dist = Vector3.Distance(transform.position, player.position);

        

        if (dist <= playerAttackRange)
        {
            SwitchState(State.Attack);
        }
        //IF the AI gets close enough to lunge, switch to this state

        else if (dist > playerSightRange)
        {
            SwitchState(State.Wander);
        }
        //If AI is too far away, switch back to wander.

    }



    void UpdateAttack()
    
    {

        if (currentStateElapsed > 1f)
        //Checking if the enemy has been attacking for more than a second

        {

            SwitchState(State.Recovery);
            //Tells the AI the lunge is over, forcing it into its recovery state

        }

    }



    void UpdateRecovery()

    {

        if (currentStateElapsed >= recoveryTime)
        //Compares time against the recovery time set to the inspector

        {

            SwitchState(State.Pursue);
            //Changes back to the pursue state if the enemy can still see the player

        }

    }

    void SwitchState(State newState)

    {

        currentState = newState;
        //Updates official mode between the 4 available modes

        currentStateElapsed = 0f;
        //Resets the internal timers needed to match the number of other timers

        EnterState(newState);
        //Calls the next function to perform actual physical setup

    }



    void EnterState(State state)

    {

        switch (state)
        //Actually executres the one time actions.

        {

            case State.Attack:

                agent.isStopped = true;
                //Makes sure the NavMeshAgent is stopped and not operating.

                agent.enabled = false;
                //Turns off navmeshAgent to allow the lunge to happen.
                //Not having this on prevents the lunge fighting against the NavMeshAgent movement, because it is disabled now.

                rb.isKinematic = false;
                //Tells physics engine that the lunge should move Jeff (AKA our own force)

                

                Vector3 lungeDir = (player.position - transform.position).normalized;
                //The vector that actually causes the lunge in the first place. It goes to the player
                //And tries to reach the destination by quickly moving towards the player
                rb.AddForce(lungeDir * lungeForce, ForceMode.Impulse);
                //The multiplier by which the force is operating on. A strong multiplier = a strong lunge, and vice versa.
                //ForceMode.Impulse rubberbands the enemy onto the player, making the motion quicker in a sense that adds all the forces in a single frame.


                break;
                //Breaks operation



            case State.Recovery:

                rb.velocity = Vector3.zero;
                //The AI is now stopping, waiting for about how many seconds until switching modes

                break;



            default:

                if (!agent.enabled) 
                {
                    agent.enabled = true;
                }
                //If the agent is still disabled, renable it to walk normally again.

                agent.isStopped = false;
                //Makes sure that the agent is not stopped.

                break;

        }

}



    bool CanSeePlayer()
    // AI sensor

    {

        return Vector3.Distance(transform.position, player.position) <= playerSightRange;
        //Calculates the distance between the enemy and player (from a straight line)
    }



    private void OnCollisionEnter(Collision collision)
    //Tactile sense of the AI

    {
        if (currentState == State.Attack && collision.gameObject.CompareTag("Player"))
        //IF the enemy touches the player after the lunge, then these aspects happen

        {

            Debug.Log("You've been hit!!!");
            //Debug log to show that the player was touched.

            SwitchState(State.Recovery);
            //Ends the attack immediately.

        }

    }

}