using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class LoginTask : MonoBehaviour
{
    // Made by Juan Martinez
    public static string[] firstNames = new string[] // 30 first names
    {
        "Juan", "Jordoan", "Freddie", "Pringles", "Michael", "Jackson", "Stark", "Thomas", "Engine", "Flores",
        "Nelson", "Jason", "Aaron", "Fabian", "Julian", "Lebron", "Tony", "Jamie", "Peter", "Johnny",
        "Joseph", "David", "Will", "Jane", "Isabella", "Cloud", "Brisa", "Sofi", "Anthony", "Barret"
    };

    private string[] lastInitials = new string[] // 26 last name initials
    {
        "A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
        "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
        "U", "V", "W", "X", "Y", "Z"
    };

    Queue<string> loginQueue = new Queue<string>();

    private string GetRandomPlayerName() // function to generate random player name
    {
        string firstName = firstNames[Random.Range(0, firstNames.Length)];
        string lastInitial = lastInitials[Random.Range(0, lastInitials.Length)];
        return $"{firstName} {lastInitial}.";
    }

    IEnumerator addPlayerToQueue()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 3f)); // wait for a random time between 1 and 3 seconds before adding a new player to the queue
            string newPlayerName = GetRandomPlayerName();
            loginQueue.Enqueue(newPlayerName);
            Debug.Log($"New player added to the queue: {newPlayerName}. There are now {loginQueue.Count} players in the queue.");
        }
    }

    IEnumerator logPlayersInQueue()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 7f));
            
            if(loginQueue.Count <= 0)
            {
                Debug.Log("Login server is idle. No players are waiting.");
            }
            else
            {
                string player = loginQueue.Dequeue(); // simulate a player logging in by removing them from the queue
                Debug.Log($"{player} is now inside the game");
            }
            
            yield return new WaitForSeconds(5f); // wait for 5 seconds before logging the current queue
            
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int beginningCount = Random.Range(4,7); // generate a random number of players between 4 and 6 when starting the queue
        for (int i = 0; i < beginningCount; i++)
        {
            loginQueue.Enqueue(GetRandomPlayerName());
        }

        List<string> queueList = loginQueue.ToList();
        Debug.Log($"Initial login queue created. There are {loginQueue.Count} players in the queue: ");

        StartCoroutine(addPlayerToQueue());
        StartCoroutine(logPlayersInQueue());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
