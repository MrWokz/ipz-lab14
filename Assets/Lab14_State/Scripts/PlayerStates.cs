using UnityEngine;

namespace Lab14
{
    public interface IState
    {
        string Name { get; }
        void Enter();
        void Update();
        void Exit();
    }

    public class IdleState : IState
    {
        public string Name => "Idle";
        public void Enter() => Debug.Log("Enter Idle");
        public void Update() { /* стоїть */ }
        public void Exit() => Debug.Log("Exit Idle");
    }

    public class RunState : IState
    {
        private readonly Transform body;
        public RunState(Transform body) { this.body = body; }

        public string Name => "Run";
        public void Enter() => Debug.Log("Start Running");
        public void Update() => body.Translate(Vector3.forward * 4f * Time.deltaTime);
        public void Exit() => Debug.Log("Stop Running");
    }

    public class JumpState : IState
    {
        private readonly Transform body;
        private float time;
        private readonly float duration = 0.6f;
        private float startY;

        public JumpState(Transform body) { this.body = body; }

        public string Name => "Jump";
        public bool Finished => time >= duration;

        public void Enter()
        {
            Debug.Log("Jump!");
            time = 0f;
            startY = body.position.y;
        }

        public void Update()
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);
            var p = body.position;
            p.y = startY + Mathf.Sin(t * Mathf.PI) * 1.5f;
            body.position = p;
        }

        public void Exit()
        {
            var p = body.position;
            p.y = startY;
            body.position = p;
            Debug.Log("Landed");
        }
    }

    /// <summary>Context: гравець змінює поведінку залежно від поточного стану.</summary>
    public class PlayerStateMachine : MonoBehaviour
    {
        private IState currentState;
        private IdleState idle;
        private RunState run;
        private JumpState jump;

        public string CurrentStateName => currentState != null ? currentState.Name : "—";

        void Start()
        {
            idle = new IdleState();
            run = new RunState(transform);
            jump = new JumpState(transform);
            SetState(idle);
        }

        public void SetState(IState newState)
        {
            currentState?.Exit();
            currentState = newState;
            currentState.Enter();
        }

        void Update()
        {
            // Користувацький ввід змінює стан.
            if (currentState != jump)
            {
                if (Input.GetKeyDown(KeyCode.Space)) SetState(jump);
                else if (Input.GetKey(KeyCode.W)) { if (currentState != run) SetState(run); }
                else if (currentState != idle) SetState(idle);
            }
            else if (jump.Finished)
            {
                SetState(Input.GetKey(KeyCode.W) ? (IState)run : idle);
            }

            currentState.Update();
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 360, 25), "Поточний стан: " + CurrentStateName);
            GUI.Label(new Rect(10, 35, 360, 25), "W — бігти, Space — стрибнути");
            if (GUI.Button(new Rect(10, 65, 100, 28), "Idle")) SetState(idle);
            if (GUI.Button(new Rect(115, 65, 100, 28), "Run")) SetState(run);
            if (GUI.Button(new Rect(220, 65, 100, 28), "Jump")) SetState(jump);
        }
    }
}
