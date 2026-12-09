using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public static class CardDataLoader
{
    private static Dictionary<String, CardData> cardDatabase;
    static string csv = Resources.Load<TextAsset>("CardData").text;
    static string cardArtPath = "CardArt";
    
    static List<Sprite> sprites = new List<Sprite>();

    static void Initialize()
    {
        Sprite[] loaded = Resources.LoadAll<Sprite>(cardArtPath);
        sprites = new List<Sprite>(loaded);
        
        string[] data = csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        
        cardDatabase = new Dictionary<string, CardData>();
        foreach (string line in data)
        {
            Debug.Log(line);
            String[] fields =  line.Split('\t');
            String name = fields[0];
            String keywords = fields[1];
            List<Keywords> keywordsList = new List<Keywords>();
            foreach (string keyword in keywords.Split(','))
            {
                switch (keyword)
                {
                    case "TUNNEL":
                        keywordsList.Add(Keywords.TUNNEL);
                        break;
                    case "QUICK":
                        keywordsList.Add(Keywords.QUICK);
                        break;
                    case "POWERTHROUGH":
                        keywordsList.Add(Keywords.POWERTHROUGH);
                        break;
                    case "FLASH":
                        keywordsList.Add(Keywords.FLASH);
                        break;
                    case "GOAGAIN":
                        keywordsList.Add(Keywords.GOAGAIN);
                        break;
                    case "VIGILANCE":
                        keywordsList.Add(Keywords.VIGILANCE);
                        break;
                    default:
                        Debug.Log(keyword + " failed to find keyword from csv");
                        break;
                }
            }
            int power = int.Parse(fields[2]);
            int toughness = int.Parse(fields[3]);
            String description = fields[4];
            String flavorText = fields[5];
            Sprite sprite;
            if (fields[6] == "random") sprite = sprites[Random.Range(0, sprites.Count)];
            else sprite = Resources.Load<Sprite>((cardArtPath+'/'+fields[6]));
            Debug.Log("path: "+ cardArtPath+'/'+fields[6]);
            Debug.Log(sprite);
            List<TriggerData> triggerData = null;
            if(Abilities.abilityDatabase.ContainsKey(name))
            {
                triggerData = Abilities.abilityDatabase[name];
            }
            else
            {
                description = "";
            }
            CardData newCardData = new CardData(name,description,flavorText, power, toughness,sprite,triggerData,keywordsList);
            cardDatabase.Add(name,newCardData);
        }
    }

    public static CardData GetCardData(String name)
    {
        if (cardDatabase == null)
        {
            Initialize();
        }

        if (!cardDatabase.ContainsKey(name))
        {
            if (name == "random")
            {
                return cardDatabase[cardDatabase.Keys.ToArray()[Random.Range(0, cardDatabase.Count)]];
            }
            Debug.Log(name + " not found");
            return null;
        }
        return cardDatabase[name];
    }
}
