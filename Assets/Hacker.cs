using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Hacker : MonoBehaviour
{
    public abstract class GameState
    {
        public event EventHandler<GameStateEvent> OnComplete;
        public abstract void Activate();
        public abstract void OnUserInput(string input);
        public void Complete(GameStateEvent e) {
            OnComplete(this, e);
        }
    }

    public enum GameStateEventType {
        START,
        LEVEL_SELECTED,
        PASSWORD_GUESSED
    }

    public class GameStateEvent : EventArgs
    {
        public GameStateEventType Type;
    }

    public class LevelSelectedEvent : GameStateEvent
    {
        public int Level;
    }
    public class PasswordGuessedEvent : GameStateEvent
    {
    }

    public class StartEvent : GameStateEvent
    {
    }

    public class GameStateMenu : GameState
    {
        public override void Activate()
        {
            Terminal.WriteLine("Hello!");
            Terminal.WriteLine("1 - Hack Gym");
            Terminal.WriteLine("2 - Hack Police");
            Terminal.WriteLine("3 - Hack Russian Government");
            Terminal.WriteLine("Type your choice: ");
        }

        public override void OnUserInput(string input)
        {
            int level;
            try
            {
                level = int.Parse(input);
            }
            catch (FormatException)
            {
                level = -1;
            }

            if (level < 1 || level > 3)
            {
                Terminal.WriteLine("Bad option!");
                Activate();
                return;
            }

            Complete(new LevelSelectedEvent
            {
                Type = GameStateEventType.LEVEL_SELECTED,
                Level = level
            }); ;
        }
    }

    public class GameStatePassword : GameState
    {
        List<string>[] passwords =
        {
            new List<string>(new string[]{ "dumbell", "rack" }),
            new List<string>(new string[]{ "uniform", "arrest" }),
            new List<string>(new string[]{ "vodka", "adidas" })
        };

        public string password;

        public GameStatePassword(int level)
        {
            password = passwords[level - 1][Random.Range(0, this.passwords[level - 1].Count)];
        }

        public override void Activate()
        {
            Terminal.WriteLine("Enter password: (hint: " + password.Anagram() + ")");
        }

        public override void OnUserInput(string input)
        {
            if (input != password)
            {
                Terminal.WriteLine("Wrong password!");
                Activate();
                return;
            }

            Complete(new LevelSelectedEvent
            {
                Type = GameStateEventType.PASSWORD_GUESSED
            });
        }
    }

    public class GameStateWon : GameState
    {
        public override void Activate()
        {
            Terminal.WriteLine("You're in!");
        }

        public override void OnUserInput(string input)
        {
            Complete(new StartEvent
            {
                Type = GameStateEventType.START
            });
        }
    }

    GameState currentState;
    GameState TransitionState(GameStateEvent e)
    {
        switch (e.Type) {
            case GameStateEventType.LEVEL_SELECTED:
                return new GameStatePassword(((LevelSelectedEvent) e).Level);

            case GameStateEventType.PASSWORD_GUESSED:
                return new GameStateWon();

            default:
                return new GameStateMenu();
        }
    }

    void OnStateComplete(object source, GameStateEvent e)
    {
        InitState(TransitionState(e));
    }

    void InitState(GameState state)
    {
        currentState = state;
        currentState.OnComplete += OnStateComplete;
        currentState.Activate();
    }

    // Start is called before the first frame update
    void Start()
    {
        InitState(new GameStateMenu());
        Terminal.RegisterCommandListener(OnUserInput);
    }

    void OnUserInput(string input)
    {
        currentState.OnUserInput(input);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
