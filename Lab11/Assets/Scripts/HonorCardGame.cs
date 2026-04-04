using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class HonorCardGame : MonoBehaviour
{
    public bool Win = false;
    public bool Play = true;
    public string Rank;
    public string Suit;
    string[] Ranks = { "J", "Q", "K", "A"};
    string[] Suits = { "♠", "♥", "♦", "♣"};

    

    public void HonorGame()
    {
        // create a 16 card deck
        List<string> deck = new List<string>();
        foreach (string r in Ranks)
        {
            foreach (string s in Suits)
            {
                deck.Add(r + s);
            }
        }

        // Shuffle
        System.Random rng = new System.Random(); // Creates RNG
        deck = deck.OrderBy(a => rng.Next()).ToList(); // Shuffles the deck
        Debug.Log("Shuffled The Deck."); // lets the user know the deck is shuffled

        // Deal cards
        List<string> hand = deck.GetRange(0, 4); // Get the first 4 cards from the deck
        deck.RemoveRange(0, 4); // Remove the dealt cards from the deck
        Debug.Log("Your hand: " + string.Join(", ", hand)); // Logs the hand

        // Draw Loop
        while (Play)
        {
            Win = hand.GroupBy(c => c.Last()).Any(g => g.Count() >= 3); // Check if the hand has 3 cards of the same suit

            if (Win)
            {
                Debug.Log("Congratulations! You win!"); // Logs the win message
                Play = false;
                break;
            }
            else if (deck.Count == 0)
            {
                Debug.Log("Sorry, you lose. The deck is empty."); // Logs the lose message
                Play = false;
                break;
            }

            // Discard and Draw a random card
            string discardedCard = hand[Random.Range(0, hand.Count)]; // Grabs random card in hand
            hand.Remove(discardedCard); // Removes the card from hand

            string drawnCard = deck[0]; // Draw the top card from the deck
            deck.RemoveAt(0); // Remove the drawn card from the deck
            hand.Add(drawnCard); // Add the drawn card to the hand

            Debug.Log($"I discarded {discardedCard} and drew {drawnCard}. My hand is: {string.Join(", ", hand)}."); // Logs the hand
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HonorGame();
    }
}
