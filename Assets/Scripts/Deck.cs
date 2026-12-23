using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Колода: 4 карти в руці + черга. Використана карта іде в кінець черги,
/// а на її місце в руці стає перша карта з черги.
/// </summary>
public class Deck
{
    public const int HandSize = 4;

    readonly List<CardData> hand = new List<CardData>();
    readonly Queue<CardData> queue = new Queue<CardData>();

    public IReadOnlyList<CardData> Hand => hand;
    public CardData Next => queue.Peek();

    public Deck(IList<CardData> cards)
    {
        var list = new List<CardData>(cards);

        // перемішування (Fisher-Yates)
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            CardData tmp = list[i];
            list[i] = list[j];
            list[j] = tmp;
        }

        for (int i = 0; i < list.Count; i++)
        {
            if (i < HandSize) hand.Add(list[i]);
            else queue.Enqueue(list[i]);
        }
    }

    public void Cycle(int handIndex)
    {
        CardData used = hand[handIndex];
        hand[handIndex] = queue.Dequeue();
        queue.Enqueue(used);
    }
}
